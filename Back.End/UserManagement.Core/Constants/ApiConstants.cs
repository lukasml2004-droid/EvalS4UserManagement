using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Constants
{
    /// <summary>
    /// Constantes utilisées dans toute l'application
    /// Centralisation pour faciliter la maintenance
    /// </summary>
    public static class ApiConstants
    {
        /// <summary>
        /// Configuration de l'application
        /// </summary>
        public static class Configuration
        {
            // JWT et Tokens
            public const string JwtKey = "YourSuperSecretKeyForJWT_MustBe32CharactersOrMore!";
            public const string JwtIssuer = "UserManagementAPI";
            public const int AccessTokenExpiryMinutes = 60; // 1 heure
            public const int RefreshTokenExpiryDays = 7;
            public const int EmailVerificationTokenExpiryHours = 24;
            public const int PasswordResetTokenExpiryHours = 2;

            // Pagination
            public const int DefaultPageNumber = 1;
            public const int DefaultPageSize = 10;
            public const int MaxPageSize = 100;
            public const int MinPageSize = 1;

            // Mot de passe
            public const int MinPasswordLength = 6;
            public const int MaxPasswordLength = 100;
            public const int PasswordSaltSize = 128;
            public const int PasswordIterations = 10000;
            public const bool RequireUppercase = true;
            public const bool RequireLowercase = true;
            public const bool RequireDigit = true;
            public const bool RequireSpecialCharacter = true;

            // Sécurité
            public const int MaxLoginAttempts = 5;
            public const int AccountLockoutMinutes = 30;
            public const int SessionTimeoutMinutes = 30;

            // Limites
            public const int MaxFileUploadSize = 5242880; // 5 MB
            public const int MaxProfilePictureSize = 2097152; // 2 MB
            public const int MaxBioLength = 500;
            public const int MaxUsernameLength = 50;

            // Cache
            public const int CacheExpiryMinutes = 5;
            public const string CacheKeyPrefix = "UserMgmt_";
        }

        /// <summary>
        /// Messages d'erreur
        /// </summary>
        public static class ErrorMessages
        {
            public const string InvalidCredentials = "Invalid username or password";
            public const string AccountInactive = "Account is inactive";
            public const string AccountLocked = "Account is locked";
            public const string EmailNotVerified = "Email not verified";
            public const string UserNotFound = "User not found";
            public const string EmailAlreadyExists = "Email already exists";
            public const string UsernameAlreadyExists = "Username already exists";
            public const string InvalidToken = "Invalid or expired token";
            public const string Unauthorized = "Unauthorized access";
            public const string InternalServerError = "An error occurred while processing your request";
            public const string RoleNotFound = "Role not found";
            public const string PermissionDenied = "Permission denied";
            public const string InvalidPassword = "Password does not meet security requirements";
        }

        /// <summary>
        /// Messages de succès
        /// </summary>
        public static class SuccessMessages
        {
            public const string LoginSuccess = "Login successful";
            public const string LogoutSuccess = "Logout successful";
            public const string RegistrationSuccess = "Registration successful";
            public const string PasswordChangeSuccess = "Password changed successfully";
            public const string UserUpdateSuccess = "User updated successfully";
            public const string UserDeleteSuccess = "User deleted successfully";
            public const string AccountActivated = "Account activated successfully";
            public const string AccountDeactivated = "Account deactivated successfully";
            public const string RoleAssigned = "Role assigned successfully";
        }

        /// <summary>
        /// Rôles par défaut du système
        /// </summary>
        public static class Roles
        {
            public const string SuperAdmin = "SuperAdmin";
            public const string Admin = "Admin";
            public const string Manager = "Manager";
            public const string User = "User";
            public const string Guest = "Guest";

            public static readonly int DefaultRoleId = 3; // User role by default
            public static readonly string[] AllRoles = { SuperAdmin, Admin, Manager, User, Guest };
            public static readonly string[] AdminRoles = { SuperAdmin, Admin };
            public static readonly string[] ManagementRoles = { SuperAdmin, Admin, Manager };
        }

        /// <summary>
        /// Permissions du système
        /// </summary>
        public static class Permissions
        {
            // Permissions utilisateur
            public const string UserView = "user.view";
            public const string UserCreate = "user.create";
            public const string UserEdit = "user.edit";
            public const string UserDelete = "user.delete";
            public const string UserManageRoles = "user.manage.roles";

            // Permissions rôle
            public const string RoleView = "role.view";
            public const string RoleCreate = "role.create";
            public const string RoleEdit = "role.edit";
            public const string RoleDelete = "role.delete";
            public const string RoleManagePermissions = "role.manage.permissions";

            // Permissions système
            public const string SystemSettings = "system.settings";
            public const string SystemAudit = "system.audit";
            public const string SystemBackup = "system.backup";
            public const string SystemMaintenance = "system.maintenance";

            // Permissions rapport
            public const string ReportView = "report.view";
            public const string ReportExport = "report.export";
            public const string ReportSchedule = "report.schedule";
        }

        /// <summary>
        /// Actions d'audit
        /// </summary>
        public static class AuditActions
        {
            // Actions utilisateur
            public const string UserCreated = "USER_CREATED";
            public const string UserUpdated = "USER_UPDATED";
            public const string UserDeleted = "USER_DELETED";
            public const string UserActivated = "USER_ACTIVATED";
            public const string UserDeactivated = "USER_DEACTIVATED";
            public const string UserLocked = "USER_LOCKED";
            public const string UserUnlocked = "USER_UNLOCKED";

            // Actions authentification
            public const string Login = "LOGIN";
            public const string LoginFailed = "LOGIN_FAILED";
            public const string Logout = "LOGOUT";
            public const string PasswordChanged = "PASSWORD_CHANGED";
            public const string PasswordReset = "PASSWORD_RESET";
            public const string TokenRefreshed = "TOKEN_REFRESHED";

            // Actions rôle
            public const string RoleCreated = "ROLE_CREATED";
            public const string RoleUpdated = "ROLE_UPDATED";
            public const string RoleDeleted = "ROLE_DELETED";
            public const string RoleAssigned = "ROLE_ASSIGNED";
            public const string RoleRemoved = "ROLE_REMOVED";

            // Actions permission
            public const string PermissionGranted = "PERMISSION_GRANTED";
            public const string PermissionRevoked = "PERMISSION_REVOKED";

            // Actions système
            public const string SettingsUpdated = "SETTINGS_UPDATED";
            public const string BackupCreated = "BACKUP_CREATED";
            public const string DataExported = "DATA_EXPORTED";
            public const string DataImported = "DATA_IMPORTED";
        }

        /// <summary>
        /// Headers HTTP personnalisés
        /// </summary>
        public static class Headers
        {
            public const string ApiVersion = "X-API-Version";
            public const string RequestId = "X-Request-Id";
            public const string RateLimit = "X-RateLimit-Limit";
            public const string RateLimitRemaining = "X-RateLimit-Remaining";
            public const string RateLimitReset = "X-RateLimit-Reset";
            public const string Authorization = "Authorization";
            public const string Bearer = "Bearer";
        }

        /// <summary>
        /// Versions de l'API
        /// </summary>
        public static class ApiVersions
        {
            public const string V1 = "1.0";
            public const string V2 = "2.0";
            public const string Current = V1;
        }

        /// <summary>
        /// Formats de date et heure
        /// </summary>
        public static class DateFormats
        {
            public const string DateOnly = "yyyy-MM-dd";
            public const string DateTime = "yyyy-MM-dd HH:mm:ss";
            public const string DateTimeWithMs = "yyyy-MM-dd HH:mm:ss.fff";
            public const string ISO8601 = "yyyy-MM-dd'T'HH:mm:ss'Z'";
            public const string FriendlyDate = "MMM dd, yyyy";
            public const string FriendlyDateTime = "MMM dd, yyyy HH:mm";
        }

        /// <summary>
        /// Expressions régulières
        /// </summary>
        public static class RegexPatterns
        {
            public const string Username = @"^[a-zA-Z0-9_-]{3,50}$";
            public const string Email = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            public const string PasswordHash = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$";
            public const string PhoneNumber = @"^\+?[1-9]\d{1,14}$"; // Format E.164
            public const string AlphabeticWithSpaces = @"^[a-zA-ZÀ-ÿ\s'-]+$";
            public const string AlphaNumeric = @"^[a-zA-Z0-9]+$";
            public const string Url = @"^https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$";
        }
    }
}