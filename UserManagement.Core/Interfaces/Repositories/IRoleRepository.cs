using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Repositories
{
    /// <summary>
    /// Interface pour les opérations sur les rôles
    /// </summary>
    public interface IRoleRepository : IGenericRepository<Role>
    {
        /// <summary>
        /// Recherche un rôle par son nom
        /// </summary>
        Task<Role?> GetByNameAsync(string name);
        /// <summary>
        /// Récupère un rôle avec ses utilisateurs
        /// </summary>
        Task<Role?> GetRoleWithUsersAsync(int roleId);
        /// <summary>
        /// Récupère un rôle avec ses permissions
        /// </summary>
        Task<Role?> GetRoleWithPermissionsAsync(int roleId);
        /// <summary>
        /// Vérifie si un rôle est utilisé par des utilisateurs
        /// </summary>
        Task<bool> IsRoleInUseAsync(int roleId);
        /// <summary>
        /// Vérifie si un nom de rôle est unique
        /// </summary>
        Task<bool> IsRoleNameUniqueAsync(string name, int?
       excludeRoleId = null);
        /// <summary>
        /// Récupère tous les rôles actifs
        /// </summary>
        Task<IEnumerable<Role>> GetActiveRolesAsync();
        /// <summary>
        /// Assigne des permissions à un rôle
        /// </summary>
        Task AssignPermissionsToRoleAsync(int roleId, List<int> permissionIds);
        /// <summary>
        /// Retire des permissions d'un rôle
        /// </summary>
        Task RemovePermissionsFromRoleAsync(int roleId, List<int>
       permissionIds);
    }

    }
