using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using UserManagement.Business.Helpers;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.Business.Services
{
    /// <summary>
    /// Service pour gérer les utilisateurs
    /// Implémente les opérations CRUD et les fonctionnalités essentielles
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        #region Méthodes CRUD Implémentées

        /// <summary>
        /// Récupère un utilisateur par son ID
        /// </summary>
        public async Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Invalid user ID", 400);
                }

                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                {
                    return ApiResponse<UserResponseDto>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                var userDto = _mapper.Map<UserResponseDto>(user);
                return ApiResponse<UserResponseDto>.SuccessResponse(
                    userDto,
                    "User retrieved successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    "An error occurred while retrieving the user", 500);
            }
        }

        /// <summary>
        /// Récupère tous les utilisateurs actifs
        /// </summary>
        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _unitOfWork.Users.GetActiveUsersAsync();
                var userDtos = _mapper.Map<IEnumerable<UserResponseDto>>(users);

                return ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(
                    userDtos,
                    $"Retrieved {userDtos.Count()} active users");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                    "An error occurred while retrieving users", 500);
            }
        }

        /// <summary>
        /// Crée un nouvel utilisateur
        /// </summary>
        public async Task<ApiResponse<UserResponseDto>> CreateUserAsync(RegisterRequestDto dto)
        {
            try
            {
                // Validation
                if (dto == null)
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Invalid user data", 400);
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
                        "Email already exists", 400);
                }

                // Vérifier la force du mot de passe
                if (!PasswordHelper.IsPasswordStrong(dto.Password))
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Password does not meet security requirements", 400);
                }

                // Créer l'utilisateur
                var user = _mapper.Map<User>(dto);
                user.PasswordHash = PasswordHelper.HashPassword(dto.Password);
                user.IsActive = true;
                user.EmailConfirmed = false;
                user.RoleId = dto.RoleId ?? 2; // Role "User" par défaut
                user.CreatedAt = DateTime.UtcNow;
                user.FailedLoginAttempts = 0;

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // Recharger avec le rôle
                var createdUser = await _unitOfWork.Users.GetUserWithRoleAsync(user.Id);

                // Log la création
                await _unitOfWork.AuditLogs.LogActionAsync(
                    "USER_CREATED",
                    "User",
                    createdUser.Id,
                    null,
                    null,
                    "Created via UserService",
                    null
                );

                var userDto = _mapper.Map<UserResponseDto>(createdUser);
                return ApiResponse<UserResponseDto>.CreatedResponse(
                    userDto,
                    "User created successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    "An error occurred while creating the user", 500);
            }
        }

        /// <summary>
        /// Met à jour un utilisateur existant
        /// </summary>
        public async Task<ApiResponse<UserResponseDto>> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            try
            {
                if (id <= 0 || dto == null)
                {
                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "Invalid request data", 400);
                }

                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                {
                    return ApiResponse<UserResponseDto>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                var oldValues = new
                {
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber
                };

                // Mettre à jour seulement les champs fournis
                if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
                {
                    if (!await _unitOfWork.Users.IsEmailUniqueAsync(dto.Email, id))
                    {
                        return ApiResponse<UserResponseDto>.ErrorResponse(
                            "Email already exists", 400);
                    }
                    user.Email = dto.Email;
                }

                if (!string.IsNullOrWhiteSpace(dto.FirstName))
                    user.FirstName = dto.FirstName;

                if (!string.IsNullOrWhiteSpace(dto.LastName))
                    user.LastName = dto.LastName;

                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                    user.PhoneNumber = dto.PhoneNumber;

                user.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // Log la mise à jour
                await _unitOfWork.AuditLogs.LogActionAsync(
                    "USER_UPDATED",
                    "User",
                    id,
                    null,
                    System.Text.Json.JsonSerializer.Serialize(oldValues),
                    System.Text.Json.JsonSerializer.Serialize(dto),
                    null
                );

                // Recharger avec le rôle
                var updatedUser = await _unitOfWork.Users.GetUserWithRoleAsync(id);
                var userDto = _mapper.Map<UserResponseDto>(updatedUser);

                return ApiResponse<UserResponseDto>.SuccessResponse(
                    userDto,
                    "User updated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    "An error occurred while updating the user", 500);
            }
        }

        /// <summary>
        /// Supprime un utilisateur (soft delete)
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid user ID", 400);
                }

                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                {
                    return ApiResponse<bool>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                // Empêcher la suppression du compte admin par défaut
                if (user.Username == "admin")
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Cannot delete the default admin account", 403);
                }

                // Soft delete
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // Log la suppression
                await _unitOfWork.AuditLogs.LogActionAsync(
                    "USER_DELETED",
                    "User",
                    id,
                    null,
                    null,
                    "Soft delete performed",
                    null
                );

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "User deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while deleting the user", 500);
            }
        }

        /// <summary>
        /// Change le mot de passe d'un utilisateur
        /// </summary>
        public async Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            try
            {
                if (userId <= 0 || dto == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid request data", 400);
                }

                var user = await _unitOfWork.Users.GetByIdAsync(userId);

                if (user == null)
                {
                    return ApiResponse<bool>.NotFoundResponse(
                        $"User with ID {userId} not found");
                }

                // Vérifier l'ancien mot de passe
                if (!PasswordHelper.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Current password is incorrect", 400);
                }

                // Vérifier que le nouveau mot de passe est différent
                if (dto.CurrentPassword == dto.NewPassword)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "New password must be different from current password", 400);
                }

                // Vérifier la force du nouveau mot de passe
                if (!PasswordHelper.IsPasswordStrong(dto.NewPassword))
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "New password does not meet security requirements", 400);
                }

                // Mettre à jour le mot de passe
                user.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);
                user.UpdatedAt = DateTime.UtcNow;
                user.LastPasswordChangeAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // Log le changement
                await _unitOfWork.AuditLogs.LogActionAsync(
                    "PASSWORD_CHANGED",
                    "User",
                    userId,
                    userId,
                    null,
                    "Password changed successfully",
                    null
                );

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "Password changed successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while changing the password", 500);
            }
        }

        /// <summary>
        /// Recherche des utilisateurs
        /// </summary>
        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> SearchUsersAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                        "Search term is required", 400);
                }

                var users = await _unitOfWork.Users.SearchUsersAsync(searchTerm);
                var userDtos = _mapper.Map<IEnumerable<UserResponseDto>>(users);

                return ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(
                    userDtos,
                    $"Found {userDtos.Count()} users matching '{searchTerm}'");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                    "An error occurred while searching users", 500);
            }
        }

        /// <summary>
        /// Récupère les utilisateurs d'un rôle spécifique
        /// </summary>
        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetUsersByRoleAsync(int roleId)
        {
            try
            {
                if (roleId <= 0)
                {
                    return ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                        "Invalid role ID", 400);
                }

                var users = await _unitOfWork.Users.GetUsersByRoleAsync(roleId);
                var userDtos = _mapper.Map<IEnumerable<UserResponseDto>>(users);

                return ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(
                    userDtos,
                    $"Retrieved {userDtos.Count()} users with role ID {roleId}");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                    "An error occurred while retrieving users by role", 500);
            }
        }

        /// <summary>
        /// Active un utilisateur
        /// </summary>
        public async Task<ApiResponse<bool>> ActivateUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                {
                    return ApiResponse<bool>.NotFoundResponse($"User with ID {id} not found");
                }

                if (user.IsActive)
                {
                    return ApiResponse<bool>.SuccessResponse(true, "User is already active");
                }

                user.IsActive = true;
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
                user.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.AuditLogs.LogActionAsync(
                    "USER_ACTIVATED",
                    "User",
                    id,
                    null,
                    null,
                    null,
                    null
                );

                return ApiResponse<bool>.SuccessResponse(true, "User activated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error activating user", 500);
            }
        }

        /// <summary>
        /// Désactive un utilisateur
        /// </summary>
        public async Task<ApiResponse<bool>> DeactivateUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                {
                    return ApiResponse<bool>.NotFoundResponse($"User with ID {id} not found");
                }

                if (!user.IsActive)
                {
                    return ApiResponse<bool>.SuccessResponse(true, "User is already inactive");
                }

                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.AuditLogs.LogActionAsync(
                    "USER_DEACTIVATED",
                    "User",
                    id,
                    null,
                    null,
                    null,
                    null
                );

                return ApiResponse<bool>.SuccessResponse(true, "User deactivated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error deactivating user", 500);
            }
        }

        /// <summary>
        /// Vérifie si un username est disponible
        /// </summary>
        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return await _unitOfWork.Users.IsUsernameUniqueAsync(username);
        }

        /// <summary>
        /// Vérifie si un email est disponible
        /// </summary>
        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return await _unitOfWork.Users.IsEmailUniqueAsync(email);
        }

        #endregion

        #region Méthodes non implémentées (pour implémentation future)

        /// <summary>
        /// Récupère les utilisateurs avec pagination
        /// </summary>
        public Task<ApiResponse<PagedResponse<UserResponseDto>>> GetUsersPagedAsync(
            int pageNumber, int pageSize, string? searchTerm, int? roleId, bool? isActive)
        {
            // TODO: Implémenter la pagination complète
            throw new NotImplementedException("Paged users retrieval not yet implemented");
        }

        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur (admin)
        /// </summary>
        public Task<ApiResponse<string>> ResetPasswordAsync(int userId)
        {
            // TODO: Implémenter la réinitialisation admin
            throw new NotImplementedException("Admin password reset not yet implemented");
        }

        /// <summary>
        /// Vérifie la force d'un mot de passe
        /// </summary>
        public Task<ApiResponse<PasswordStrengthDto>> CheckPasswordStrengthAsync(string password)
        {
            // TODO: Implémenter l'analyse détaillée de la force
            throw new NotImplementedException("Password strength check not yet implemented");
        }

        /// <summary>
        /// Verrouille un compte utilisateur
        /// </summary>
        public Task<ApiResponse<bool>> LockUserAccountAsync(int id, int minutes)
        {
            // TODO: Implémenter le verrouillage temporaire
            throw new NotImplementedException("Account locking not yet implemented");
        }

        /// <summary>
        /// Déverrouille un compte utilisateur
        /// </summary>
        public Task<ApiResponse<bool>> UnlockUserAccountAsync(int id)
        {
            // TODO: Implémenter le déverrouillage
            throw new NotImplementedException("Account unlocking not yet implemented");
        }

        /// <summary>
        /// Récupère le profil de l'utilisateur courant
        /// </summary>
        public Task<ApiResponse<UserResponseDto>> GetCurrentUserProfileAsync(int currentUserId)
        {
            // TODO: Implémenter avec informations étendues
            throw new NotImplementedException("Current user profile not yet implemented");
        }

        /// <summary>
        /// Change le rôle d'un utilisateur
        /// </summary>
        public Task<ApiResponse<bool>> ChangeUserRoleAsync(int userId, int newRoleId)
        {
            // TODO: Implémenter le changement de rôle
            throw new NotImplementedException("Role change not yet implemented");
        }

        /// <summary>
        /// Assigne plusieurs rôles à un utilisateur
        /// </summary>
        public Task<ApiResponse<bool>> AssignRolesToUserAsync(int userId, List<int> roleIds)
        {
            // TODO: Implémenter pour support multi-rôles
            throw new NotImplementedException("Multiple roles assignment not yet implemented");
        }

        /// <summary>
        /// Valide les données d'inscription
        /// </summary>
        public Task<ApiResponse<bool>> ValidateRegistrationAsync(RegisterRequestDto dto)
        {
            // TODO: Implémenter validation complète
            throw new NotImplementedException("Registration validation not yet implemented");
        }

        /// <summary>
        /// Exporte les utilisateurs en CSV
        /// </summary>
        public Task<byte[]> ExportUsersToCSVAsync()
        {
            // TODO: Implémenter l'export CSV
            throw new NotImplementedException("CSV export not yet implemented");
        }

        /// <summary>
        /// Importe des utilisateurs depuis un CSV
        /// </summary>
        public Task<ApiResponse<ImportResultDto>> ImportUsersFromCSVAsync(Stream csvStream)
        {
            // TODO: Implémenter l'import CSV
            throw new NotImplementedException("CSV import not yet implemented");
        }

        /// <summary>
        /// Récupère les statistiques d'un utilisateur
        /// </summary>
        public Task<ApiResponse<UserStatsDto>> GetUserStatisticsAsync(int userId)
        {
            // TODO: Implémenter les statistiques utilisateur
            throw new NotImplementedException("User statistics not yet implemented");
        }

        /// <summary>
        /// Récupère le tableau de bord admin
        /// </summary>
        public Task<ApiResponse<AdminDashboardDto>> GetAdminDashboardAsync()
        {
            // TODO: Implémenter le dashboard admin
            throw new NotImplementedException("Admin dashboard not yet implemented");
        }

        #endregion
    }
}