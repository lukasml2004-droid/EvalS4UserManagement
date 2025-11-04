using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Repositories
{
    /// <summary>
     /// Interface pour les opérations spécifiques aux utilisateurs
     /// Hérite du repository générique et ajoute des méthodes métier
     /// </summary>
 public interface IUserRepository : IGenericRepository<User>
    {
        // ========== Recherche d'utilisateurs ==========

        /// <summary>
        /// Recherche un utilisateur par son nom d'utilisateur
        /// </summary>
        Task<User?> GetByUsernameAsync(string username);
        /// <summary>
        /// Recherche un utilisateur par son email
        /// </summary>
        Task<User?> GetByEmailAsync(string email);
        /// <summary>
        /// Recherche par username OU email (pour la connexion)
        /// </summary>
        Task<User?> GetByUsernameOrEmailAsync(string
       usernameOrEmail);
        /// <summary>
        /// Récupère un utilisateur avec son rôle chargé
        /// </summary>
        Task<User?> GetUserWithRoleAsync(int userId);
        /// <summary>
        /// Récupère un utilisateur avec toutes ses relations
        /// </summary>
        Task<User?> GetUserWithDetailsAsync(int userId);
        // ========== Filtrage d'utilisateurs ==========

        /// <summary>
        /// Récupère tous les utilisateurs d'un rôle spécifique
        /// </summary>
        Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId);
        /// <summary>
        /// Récupère tous les utilisateurs actifs
        /// </summary>
        Task<IEnumerable<User>> GetActiveUsersAsync();
        /// <summary>
        /// Récupère tous les utilisateurs inactifs
        /// </summary>
        Task<IEnumerable<User>> GetInactiveUsersAsync();
        /// <summary>
        /// Récupère les utilisateurs créés dans une période
        /// </summary>
        Task<IEnumerable<User>> GetUsersByDateRangeAsync(DateTime
       startDate, DateTime endDate);
        // ========== Validation d'unicité ==========

        /// <summary>
        /// Vérifie si un nom d'utilisateur est unique
        /// </summary>
        /// <param name="username">Le nom d'utilisateur àvérifier</param>
        /// <param name="excludeUserId">ID à exclure (pour la mise à jour)</param>
 Task<bool> IsUsernameUniqueAsync(string username, int?
excludeUserId = null);
        /// <summary>
        /// Vérifie si un email est unique
        /// </summary>
        /// <param name="email">L'email à vérifier</param>
        /// <param name="excludeUserId">ID à exclure (pour la mise à jour)</param>
 Task<bool> IsEmailUniqueAsync(string email, int?
excludeUserId = null);
        // ========== Mise à jour spécifiques ==========

        /// <summary>
        /// Met à jour la date de dernière connexion
        /// </summary>
        Task UpdateLastLoginAsync(int userId);
        /// <summary>
        /// Met à jour le mot de passe d'un utilisateur
        /// </summary>
        Task UpdatePasswordAsync(int userId, string passwordHash);
        /// <summary>
        /// Active ou désactive un utilisateur
        /// </summary>
        Task SetUserStatusAsync(int userId, bool isActive);
        /// <summary>
        /// Met à jour le refresh token
        /// </summary>
        Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt);
        // ========== Recherche avancée ==========

        /// <summary>
        /// Recherche des utilisateurs par terme (nom, email, etc.)
        /// </summary>
        Task<IEnumerable<User>> SearchUsersAsync(string searchTerm);
        /// <summary>
        /// Recherche avec pagination et filtres
        /// </summary>
        Task<PagedResponse<User>> SearchUsersPagedAsync(
        string? searchTerm,
        int? roleId,
        bool? isActive,
        int pageNumber,
        int pageSize,
        string? sortBy = "Username",
        bool ascending = true);
        // ========== Statistiques ==========

        /// <summary>
        /// Obtient les statistiques d'un utilisateur
        /// </summary>
        Task<UserStatsDto> GetUserStatisticsAsync(int userId);
        /// <summary>
        /// Compte les utilisateurs par rôle
        /// </summary>
        Task<Dictionary<string, int>> GetUserCountByRoleAsync();
    }
}
