using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;




namespace UserManagement.Core.Interfaces.Services
{
    /// <summary>
    /// Interface pour la logique métier des utilisateurs
    /// Orchestration entre les repositories et l'API
    /// </summary>
    public interface IUserService
    {
        // ========== Opérations CRUD ==========

        /// <summary>
        /// Récupère un utilisateur par son ID
        /// </summary>
        Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(int id);

        /// <summary>
        /// Récupère tous les utilisateurs
        /// </summary>
        Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync();

        /// <summary>
        /// Récupère les utilisateurs avec pagination
        /// </summary>
        Task<ApiResponse<PagedResponse<UserResponseDto>>> GetUsersPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            int? roleId = null,
            bool? isActive = null);

        /// <summary>
        /// Crée un nouvel utilisateur
        /// </summary>
        Task<ApiResponse<UserResponseDto>> CreateUserAsync(RegisterRequestDto dto);

        /// <summary>
        /// Met à jour un utilisateur existant
        /// </summary>
        Task<ApiResponse<UserResponseDto>> UpdateUserAsync(int id, UpdateUserDto dto);

        /// <summary>
        /// Supprime un utilisateur (soft delete recommandé)
        /// </summary>
        Task<ApiResponse<bool>> DeleteUserAsync(int id);

        // ========== Gestion des mots de passe ==========

        /// <summary>
        /// Change le mot de passe d'un utilisateur
        /// </summary>
        Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto);

        /// <summary>
        /// Réinitialise le mot de passe (admin)
        /// </summary>
        Task<ApiResponse<string>> ResetPasswordAsync(int userId);

        /// <summary>
        /// Vérifie la force d'un mot de passe
        /// </summary>
        Task<ApiResponse<PasswordStrengthDto>> CheckPasswordStrengthAsync(string password);

        // ========== Gestion des comptes ==========

        /// <summary>
        /// Active un compte utilisateur
        /// </summary>
        Task<ApiResponse<bool>> ActivateUserAsync(int id);

        /// <summary>
        /// Désactive un compte utilisateur
        /// </summary>
        Task<ApiResponse<bool>> DeactivateUserAsync(int id);

        /// <summary>
        /// Verrouille un compte après trop de tentatives
        /// </summary>
        Task<ApiResponse<bool>> LockUserAccountAsync(int id, int minutes);

        /// <summary>
        /// Déverrouille un compte
        /// </summary>
        Task<ApiResponse<bool>> UnlockUserAccountAsync(int id);

        // ========== Recherche et filtrage ==========

        /// <summary>
        /// Recherche des utilisateurs
        /// </summary>
        Task<ApiResponse<IEnumerable<UserResponseDto>>> SearchUsersAsync(string searchTerm);

        /// <summary>
        /// Récupère les utilisateurs par rôle
        /// </summary>
        Task<ApiResponse<IEnumerable<UserResponseDto>>> GetUsersByRoleAsync(int roleId);

        /// <summary>
        /// Récupère le profil de l'utilisateur connecté
        /// </summary>
        Task<ApiResponse<UserResponseDto>> GetCurrentUserProfileAsync(int currentUserId);

        // ========== Gestion des rôles ==========

        /// <summary>
        /// Change le rôle d'un utilisateur
        /// </summary>
        Task<ApiResponse<bool>> ChangeUserRoleAsync(int userId, int newRoleId);

        /// <summary>
        /// Assigne plusieurs rôles à un utilisateur (si multi-rôles supporté)
        /// </summary>
        Task<ApiResponse<bool>> AssignRolesToUserAsync(int userId, List<int> roleIds);

        // ========== Validation ==========

        /// <summary>
        /// Vérifie si un nom d'utilisateur est disponible
        /// </summary>
        Task<bool> IsUsernameAvailableAsync(string username);

        /// <summary>
        /// Vérifie si un email est disponible
        /// </summary>
        Task<bool> IsEmailAvailableAsync(string email);

        /// <summary>
        /// Valide les données d'inscription
        /// </summary>
        Task<ApiResponse<bool>> ValidateRegistrationAsync(RegisterRequestDto dto);

        // ========== Import/Export ==========

        /// <summary>
        /// Exporte les utilisateurs en CSV
        /// </summary>
        Task<byte[]> ExportUsersToCSVAsync();

        /// <summary>
        /// Importe des utilisateurs depuis un CSV
        /// </summary>
        Task<ApiResponse<ImportResultDto>> ImportUsersFromCSVAsync(Stream csvStream);

        // ========== Statistiques ==========

        /// <summary>
        /// Obtient les statistiques d'un utilisateur
        /// </summary>
        Task<ApiResponse<UserStatsDto>> GetUserStatisticsAsync(int userId);

        /// <summary>
        /// Obtient le tableau de bord admin
        /// </summary>
        Task<ApiResponse<AdminDashboardDto>> GetAdminDashboardAsync();
    }
}
