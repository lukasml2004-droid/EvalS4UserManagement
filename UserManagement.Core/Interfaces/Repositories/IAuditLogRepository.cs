using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    using UserManagement.Core.Entities;
 


    namespace UserManagement.Core.Interfaces.Repositories
    {
        /// <summary>
        /// Interface pour les opérations sur les logs d'audit
        /// Hérite du repository générique et ajoute des méthodes spécifiques
        /// </summary>
        public interface IAuditLogRepository : IGenericRepository<AuditLog>
        {
            /// <summary>
            /// Récupère tous les logs d'audit d'un utilisateur spécifique
            /// Triés par date décroissante
            /// </summary>
            /// <param name="userId">ID de l'utilisateur</param>
            /// <returns>Collection des logs de l'utilisateur</returns>
            Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);

            /// <summary>
            /// Récupère tous les logs d'une entité spécifique
            /// Utile pour voir l'historique complet d'un objet
            /// </summary>
            /// <param name="entityName">Nom de l'entité (ex: "User", "Role")</param>
            /// <param name="entityId">ID de l'entité</param>
            /// <returns>Collection des logs de l'entité</returns>
            Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, int entityId);

            /// <summary>
            /// Récupère les logs dans une période donnée
            /// Utile pour les rapports et analyses
            /// </summary>
            /// <param name="startDate">Date de début (inclusive)</param>
            /// <param name="endDate">Date de fin (inclusive)</param>
            /// <returns>Collection des logs dans la période</returns>
            Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

            /// <summary>
            /// Récupère les logs récents
            /// Inclut les informations utilisateur
            /// </summary>
            /// <param name="count">Nombre de logs à récupérer (défaut: 100)</param>
            /// <returns>Collection des logs récents</returns>
            Task<IEnumerable<AuditLog>> GetRecentLogsAsync(int count = 100);

            /// <summary>
            /// Enregistre une nouvelle action dans les logs d'audit
            /// Méthode principale pour tracer toutes les actions importantes
            /// </summary>
            /// <param name="action">Type d'action (CREATE, UPDATE, DELETE, LOGIN, etc.)</param>
            /// <param name="entityName">Nom de l'entité affectée</param>
            /// <param name="entityId">ID de l'entité affectée</param>
            /// <param name="userId">ID de l'utilisateur qui effectue l'action (null pour système)</param>
            /// <param name="oldValues">Anciennes valeurs (JSON pour UPDATE)</param>
            /// <param name="newValues">Nouvelles valeurs (JSON pour CREATE/UPDATE)</param>
            /// <param name="ipAddress">Adresse IP de l'utilisateur</param>
            /// <returns>Task asynchrone</returns>
            Task LogActionAsync(
                string action,
                string entityName,
                int entityId,
                int? userId,
                string? oldValues,
                string? newValues,
                string? ipAddress);

            /// <summary>
            /// Récupère les logs par type d'action
            /// </summary>
            /// <param name="action">Type d'action à filtrer</param>
            /// <param name="limit">Nombre maximum de résultats</param>
            /// <returns>Collection des logs filtrés</returns>
            Task<IEnumerable<AuditLog>> GetByActionAsync(string action, int limit = 100);

            /// <summary>
            /// Compte le nombre de logs pour un utilisateur
            /// Utile pour les statistiques
            /// </summary>
            /// <param name="userId">ID de l'utilisateur</param>
            /// <returns>Nombre total de logs</returns>
            Task<int> GetUserLogCountAsync(int userId);

            /// <summary>
            /// Supprime les logs plus anciens qu'une certaine date
            /// Pour la maintenance et le respect des politiques de rétention
            /// </summary>
            /// <param name="beforeDate">Date limite (les logs avant cette date seront supprimés)</param>
            /// <returns>Nombre de logs supprimés</returns>
            Task<int> DeleteOldLogsAsync(DateTime beforeDate);

            /// <summary>
            /// Recherche des logs par terme
            /// Recherche dans action, entityName, oldValues et newValues
            /// </summary>
            /// <param name="searchTerm">Terme à rechercher</param>
            /// <param name="limit">Nombre maximum de résultats</param>
            /// <returns>Collection des logs correspondants</returns>
            Task<IEnumerable<AuditLog>> SearchLogsAsync(string searchTerm, int limit = 100);
        }
    }

