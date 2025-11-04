using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UserManagement.Business.Helpers;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.Business.Services
{
    /// <summary>
    /// Service d'authentification et d'autorisation
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly string _jwtSecret;
        private readonly int _jwtExpirationMinutes;
        private readonly int _refreshTokenExpirationDays;

        public AuthService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;

            // Configuration JWT - Exiger la configuration
            _jwtSecret = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Secret must be configured in appsettings.json");

            // Vérifier la longueur minimale du secret
            if (_jwtSecret.Length < 32)
                throw new InvalidOperationException("JWT Secret must be at least 32 characters long");

            _jwtExpirationMinutes = Convert.ToInt32(_configuration["Jwt:ExpirationMinutes"] ?? "60");
            _refreshTokenExpirationDays = Convert.ToInt32(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
        }

        /// <summary>
        /// Authentifie un utilisateur
        /// </summary>
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto, string? ipAddress)
        {
            try
            {
                // Validation des entrées
                if (string.IsNullOrWhiteSpace(dto.Username))
                    return ApiResponse<LoginResponseDto>.ErrorResponse("Username is required", 400);

                if (string.IsNullOrWhiteSpace(dto.Password))
                    return ApiResponse<LoginResponseDto>.ErrorResponse("Password is required", 400);

                // Rechercher l'utilisateur
                var user = await _unitOfWork.Users.GetByUsernameOrEmailAsync(dto.Username);

                if (user == null)
                {
                    // Log tentative échouée sans révéler si l'utilisateur existe
                    await LogFailedLoginAttempt(dto.Username, ipAddress);
                    return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid username or password", 401);
                }

                // Vérifier si le compte est verrouillé
                if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    var remainingTime = (user.LockoutEnd.Value - DateTime.UtcNow).TotalMinutes;
                    return ApiResponse<LoginResponseDto>.ErrorResponse(
                        $"Account is locked. Try again in {Math.Ceiling(remainingTime)} minutes.", 423);
                }

                // Vérifier le mot de passe
                if (!PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
                {
                    // Incrémenter les tentatives échouées
                    user.FailedLoginAttempts = (user.FailedLoginAttempts ?? 0) + 1;

                    // Verrouiller après 5 tentatives
                    if (user.FailedLoginAttempts >= 5)
                    {
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(30);
                        user.IsActive = false;
                    }

                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.SaveChangesAsync();

                    await _unitOfWork.AuditLogs.LogActionAsync(
                        "LOGIN_FAILED",
                        "User",
                        user.Id,
                        user.Id,
                        null,
                        $"Failed attempts: {user.FailedLoginAttempts}",
                        ipAddress
                    );

                    return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid username or password", 401);
                }

                // Vérifier si le compte est actif
                if (!user.IsActive)
                {
                    return ApiResponse<LoginResponseDto>.ErrorResponse("Account is inactive", 403);
                }

                // Réinitialiser les tentatives échouées
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;

                // Générer les tokens
                var accessToken = GenerateJwtToken(user);
                var refreshToken = GenerateRefreshToken();

                // Sauvegarder le refresh token
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
                user.LastLoginAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // Log connexion réussie
                await _unitOfWork.AuditLogs.LogActionAsync(
                    "LOGIN_SUCCESS",
                    "User",
                    user.Id,
                    user.Id,
                    null,
                    null,
                    ipAddress
                );

                // Créer la réponse
                var loginResponse = new LoginResponseDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    RoleName = user.Role?.Name ?? "User",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresIn = _jwtExpirationMinutes * 60
                };

                return ApiResponse<LoginResponseDto>.SuccessResponse(
                    loginResponse,
                    "Login successful");
            }
            catch (Exception ex)
            {
                // Logger l'exception (à implémenter)
                return ApiResponse<LoginResponseDto>.ErrorResponse(
                    "An error occurred during login", 500);
            }
        }

        /// <summary>
        /// Inscrit un nouvel utilisateur
        /// </summary>
        public async Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto dto)
        {
            try
            {
                // Validation des entrées
                if (!IsValidEmail(dto.Email))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Invalid email format", 400);
                }

                if (!IsValidUsername(dto.Username))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Username must be 3-50 characters and contain only letters, numbers, and underscores", 400);
                }

                // Vérifier la force du mot de passe
                if (!PasswordHelper.IsPasswordStrong(dto.Password))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Password must contain at least 8 characters, including uppercase, lowercase, number and special character",
                        400);
                }

                // Vérifier l'unicité du username
                if (!await _unitOfWork.Users.IsUsernameUniqueAsync(dto.Username))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Username already exists", 400);
                }

                // Vérifier l'unicité de l'email
                if (!await _unitOfWork.Users.IsEmailUniqueAsync(dto.Email))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Email already registered", 400);
                }

                try
                {
                    var user = _mapper.Map<User>(dto);
                    user.PasswordHash = PasswordHelper.HashPassword(dto.Password);
                    user.IsActive = true;
                    user.EmailConfirmed = false;
                    user.RoleId = 2; // Role "User" par défaut (ID=2 selon le seed)
                    user.CreatedAt = DateTime.UtcNow;
                    user.FailedLoginAttempts = 0;
                    await _unitOfWork.Users.AddAsync(user);
                    await _unitOfWork.SaveChangesAsync();
                    var createdUser = await _unitOfWork.Users.GetUserWithRoleAsync(user.Id);
                    var userDto = _mapper.Map<UserResponseDto>(createdUser);
                    return ApiResponse<UserResponseDto>.CreatedResponse(
                        userDto,
                        "Registration successful. Please check your email to confirm your account.");

                    // Log inscription
                    await _unitOfWork.AuditLogs.LogActionAsync(
                        "USER_REGISTERED",
                        "User",
                        user.Id,
                        user.Id,
                        null,
                        "Self registration",
                        null
                    );

                }
                catch (AutoMapper.AutoMapperMappingException ex)
                {
                    // Mets un breakpoint ici et regarde ex.InnerException.Message
                    Console.WriteLine("=== AUTOMAPPER ERROR ===");
                    Console.WriteLine($"Message: {ex.Message}");
                    Console.WriteLine($"Inner: {ex.InnerException?.Message}");

                    // Retourne l'erreur pour qu'on la voie
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        $"Mapping error: {ex.Message} | Inner: {ex.InnerException?.Message}", 500);
                }
                // Créer le nouvel utilisateur
            
               

          

                // Recharger avec le rôle
               
                // TODO: Envoyer email de confirmation

               
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    "An error occurred during registration", 500);
            }
        }

        /// <summary>
        /// Rafraîchit le token d'accès
        /// </summary>
        public async Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(string refreshToken, string? ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return ApiResponse<LoginResponseDto>.ErrorResponse(
                        "Refresh token is required", 400);
                }

                // Rechercher l'utilisateur avec ce refresh token
                var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                    u => u.RefreshToken == refreshToken &&
                         u.RefreshTokenExpiry > DateTime.UtcNow &&
                         u.IsActive);

                if (user == null)
                {
                    await _unitOfWork.AuditLogs.LogActionAsync(
                        "REFRESH_TOKEN_INVALID",
                        "System",
                        0,
                        null,
                        null,
                        "Invalid or expired refresh token attempt",
                        ipAddress
                    );

                    return ApiResponse<LoginResponseDto>.ErrorResponse(
                        "Invalid or expired refresh token", 401);
                }

                // Générer de nouveaux tokens
                var newAccessToken = GenerateJwtToken(user);
                var newRefreshToken = GenerateRefreshToken();

                // Mettre à jour le refresh token
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                var loginResponse = new LoginResponseDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    RoleName = user.Role?.Name ?? "User",
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresIn = _jwtExpirationMinutes * 60
                };

                return ApiResponse<LoginResponseDto>.SuccessResponse(
                    loginResponse,
                    "Token refreshed successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse(
                    "An error occurred while refreshing token", 500);
            }
        }

        /// <summary>
        /// Déconnecte un utilisateur
        /// </summary>
        public async Task<ApiResponse<bool>> LogoutAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user != null)
                {
                    user.RefreshToken = null;
                    user.RefreshTokenExpiry = null;

                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.SaveChangesAsync();

                    await _unitOfWork.AuditLogs.LogActionAsync(
                        "LOGOUT",
                        "User",
                        userId,
                        userId,
                        null,
                        null,
                        null
                    );
                }

                return ApiResponse<bool>.SuccessResponse(true, "Logged out successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error during logout", 500);
            }
        }

        /// <summary>
        /// Valide un token JWT
        /// </summary>
        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSecret);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        /// <summary>
        /// Réinitialise le mot de passe (envoie un token par email)
        /// </summary>
        public async Task<ApiResponse<bool>> ResetPasswordAsync(string email)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByEmailAsync(email);
                if (user == null)
                {
                    // Ne pas révéler si l'email existe
                    return ApiResponse<bool>.SuccessResponse(
                        true,
                        "If the email exists, a reset link has been sent");
                }

                // Générer un token de réinitialisation
                var resetToken = GeneratePasswordResetToken();
                user.PasswordResetToken = resetToken;
                user.PasswordResetExpiry = DateTime.UtcNow.AddHours(1);

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // TODO: Implémenter l'envoi d'email
                // await _emailService.SendPasswordResetEmail(email, resetToken);

                await _unitOfWork.AuditLogs.LogActionAsync(
                    "PASSWORD_RESET_REQUESTED",
                    "User",
                    user.Id,
                    user.Id,
                    null,
                    null,
                    null
                );

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "If the email exists, a reset link has been sent");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error processing password reset", 500);
            }
        }

        /// <summary>
        /// Confirme la réinitialisation du mot de passe
        /// </summary>
        public async Task<ApiResponse<bool>> ConfirmPasswordResetAsync(string token, string newPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
                {
                    return ApiResponse<bool>.ErrorResponse("Invalid request", 400);
                }

                var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                    u => u.PasswordResetToken == token &&
                         u.PasswordResetExpiry > DateTime.UtcNow);

                if (user == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid or expired reset token", 400);
                }

                // Vérifier la force du nouveau mot de passe
                if (!PasswordHelper.IsPasswordStrong(newPassword))
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Password must contain at least 8 characters, including uppercase, lowercase, number and special character",
                        400);
                }

                // Mettre à jour le mot de passe
                user.PasswordHash = PasswordHelper.HashPassword(newPassword);
                user.PasswordResetToken = null;
                user.PasswordResetExpiry = null;
                user.UpdatedAt = DateTime.UtcNow;
                user.LastPasswordChangeAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.AuditLogs.LogActionAsync(
                    "PASSWORD_RESET_CONFIRMED",
                    "User",
                    user.Id,
                    user.Id,
                    null,
                    null,
                    null
                );

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "Password has been reset successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error resetting password", 500);
            }
        }

        #region Private Methods

        /// <summary>
        /// Génère un token JWT
        /// </summary>
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "User"),
                new Claim("FirstName", user.FirstName ?? ""),
                new Claim("LastName", user.LastName ?? ""),
                new Claim("jti", Guid.NewGuid().ToString()),
                new Claim("iat", new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Génère un refresh token
        /// </summary>
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        /// <summary>
        /// Génère un token de réinitialisation de mot de passe
        /// </summary>
        private string GeneratePasswordResetToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        /// <summary>
        /// Valide le format d'un email
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valide le format d'un username
        /// </summary>
        private bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (username.Length < 3 || username.Length > 50)
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }

        /// <summary>
        /// Log une tentative de connexion échouée
        /// </summary>
        private async Task LogFailedLoginAttempt(string username, string? ipAddress)
        {
            await _unitOfWork.AuditLogs.LogActionAsync(
                "LOGIN_FAILED",
                "System",
                0,
                null,
                null,
                $"Failed login attempt for: {username}",
                ipAddress
            );
        }

        #endregion
    }
}