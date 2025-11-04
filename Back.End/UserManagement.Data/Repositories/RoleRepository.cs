using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;

namespace UserManagement.Data.Repositories
{
    /// <summary>
    /// Repository spécifique pour les opérations sur les rôles.
    /// </summary>
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Associe une liste de permissions à un rôle.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task AssignPermissionsToRoleAsync(int roleId, List<int> permissionIds)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère tous les rôles actifs.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task<IEnumerable<Role>> GetActiveRolesAsync()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère un rôle par son nom.
        /// </summary>
        public async Task<Role?> GetByNameAsync(string name)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower());
        }

        /// <summary>
        /// Récupère un rôle avec toutes ses permissions.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task<Role?> GetRoleWithPermissionsAsync(int roleId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère un rôle avec tous ses utilisateurs.
        /// </summary>
        public async Task<Role?> GetRoleWithUsersAsync(int roleId)
        {
            return await _dbSet
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == roleId);
        }

        /// <summary>
        /// Vérifie si un rôle est utilisé par des utilisateurs.
        /// Utile avant suppression.
        /// </summary>
        public async Task<bool> IsRoleInUseAsync(int roleId)
        {
            return await _context.Users.AnyAsync(u => u.RoleId == roleId);
        }

        /// <summary>
        /// Vérifie si un nom de rôle est unique.
        /// </summary>
        public async Task<bool> IsRoleNameUniqueAsync(string name, int? excludeRoleId = null)
        {
            var query = _dbSet.Where(r => r.Name.ToLower() == name.ToLower());

            if (excludeRoleId.HasValue)
            {
                query = query.Where(r => r.Id != excludeRoleId.Value);
            }

            return !await query.AnyAsync();
        }

        /// <summary>
        /// Supprime une liste de permissions d’un rôle.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task RemovePermissionsFromRoleAsync(int roleId, List<int> permissionIds)
        {
            throw new NotImplementedException();
        }
    }
}
