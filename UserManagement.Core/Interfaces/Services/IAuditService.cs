using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;

namespace UserManagement.Core.Interfaces.Services
{
    /// <summary>
    /// Interface pour le service de gestion des logs d'audit
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Enregistre une action dans les logs d'audit
        /// </summary>
        Task LogActionAsync(string action, string entityName, int entityId,
            int? userId = null, string? oldValues = null, string? newValues = null,
            string? ipAddress = null);

        /// <summary>
        /// Récupère les logs d'audit d'un utilisateur
        /// </summary>
        Task<ApiResponse<IEnumerable<AuditLog>>> GetUserAuditLogsAsync(int userId);

        /// <summary>
        /// Récupère les logs d'audit d'une entité
        /// </summary>
        Task<ApiResponse<IEnumerable<AuditLog>>> GetEntityAuditLogsAsync(string entityName, int entityId);

        /// <summary>
        /// Récupère les logs récents avec pagination
        /// </summary>
        Task<ApiResponse<PagedResponse<AuditLog>>> GetRecentLogsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Recherche dans les logs d'audit
        /// </summary>
        Task<ApiResponse<IEnumerable<AuditLog>>> SearchLogsAsync(string searchTerm);

        /// <summary>
        /// Supprime les anciens logs selon la politique de rétention
        /// </summary>
        Task<ApiResponse<int>> CleanupOldLogsAsync(int daysToKeep);
    }
}

