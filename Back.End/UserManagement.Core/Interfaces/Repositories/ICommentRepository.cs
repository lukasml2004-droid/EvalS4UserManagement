using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Repositories
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
        /// <summary>
        /// Recherche un rôle par son nom
        /// </summary>
        Task<Comment?> GetByNameAsync(string name);
        /// <summary>
        /// Récupère un rôle avec ses utilisateurs
        /// </summary>
        Task<Comment?> GetCommentWithCommentsAsync(int commentId);
        /// <summary>
        /// Récupère un rôle avec ses permissions
        /// </summary>
        Task<Comment?> GetCommentWithPermissionsAsync(int commentId);
        /// <summary>
        /// Vérifie si un rôle est utilisé par des utilisateurs
        /// </summary>
        Task<bool> IsCommentInUseAsync(int commentId);
        /// <summary>
        /// Vérifie si un nom de rôle est unique
        /// </summary>
        Task<bool> IsCommentNameUniqueAsync(string name, int?
       excludeCommentId = null);
        /// <summary>
        /// Récupère tous les rôles actifs
        /// </summary>
        Task<IEnumerable<Comment>> GetActiveCommentsAsync();
        /// <summary>
        /// Assigne des permissions à un rôle
        /// </summary>
        Task AssignPermissionsToCommentAsync(int commentId, List<int> permissionIds);
        /// <summary>
        /// Retire des permissions d'un rôle
        /// </summary>
        Task RemovePermissionsFromCommentAsync(int commentId, List<int> permissionIds);
    }
}
