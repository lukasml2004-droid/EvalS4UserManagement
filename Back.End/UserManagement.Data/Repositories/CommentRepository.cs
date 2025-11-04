using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;

namespace UserManagement.Data.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Associe une liste de permissions à un rôle.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task AssignPermissionsToCommentAsync(int roleId, List<int> permissionIds)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère tous les rôles actifs.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task<IEnumerable<Comment>> GetActiveCommentsAsync()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère un rôle par son nom.
        /// </summary>
        public async Task<Comment?> GetByContentAsync(string content)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.Content.ToLower() == content.ToLower());
        }

        public Task<Comment?> GetByNameAsync(string name)
        {
            throw new NotImplementedException();
        }

        public Task<Comment?> GetCommentWithCommentsAsync(int commentId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère un rôle avec toutes ses permissions.
        /// (Non implémenté pour l’instant)
        /// </summary>
        public Task<Comment?> GetCommentWithPermissionsAsync(int commentId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Récupère un rôle avec tous ses utilisateurs.
        /// </summary>
        public async Task<Comment?> GetCommentWithUsersAsync(int commentId)
        {
            return await _dbSet
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == commentId);
        }

        public Task<bool> IsCommentInUseAsync(int commentId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsCommentNameUniqueAsync(string name, int? excludeCommentId = null)
        {
            throw new NotImplementedException();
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
            var query = _dbSet.Where(r => r.Content.ToLower() == name.ToLower());

            if (excludeRoleId.HasValue)
            {
                query = query.Where(r => r.Id != excludeRoleId.Value);
            }

            return !await query.AnyAsync();
        }

        public Task RemovePermissionsFromCommentAsync(int commentId, List<int> permissionIds)
        {
            throw new NotImplementedException();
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
