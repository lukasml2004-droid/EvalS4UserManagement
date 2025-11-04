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
         public interface IRoleService
         {

            // ========== Opérations CRUD ==========

            /// <summary>
            /// Récupère un utilisateur par son ID
            /// </summary>
            Task<ApiResponse<RoleResponseDto>> GetRoleByIdAsync(int id);

            /// <summary>
            /// Récupère tous les utilisateurs
            /// </summary>
            Task<ApiResponse<IEnumerable<RoleResponseDto>>> GetAllRolesAsync();

            /// <summary>
            /// Récupère les utilisateurs avec pagination
            /// </summary>
            Task<ApiResponse<PagedResponse<RoleResponseDto>>> GetRolesPagedAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm = null,
                int? roleId = null,
                bool? isActive = null);

            /// <summary>
            /// Crée un nouvel utilisateur
            /// </summary>
            Task<ApiResponse<RoleResponseDto>> CreateRoleAsync(RegisterRequestDto dto);

            /// <summary>
            /// Met à jour un utilisateur existant
            /// </summary>
            Task<ApiResponse<RoleResponseDto>> UpdateRoleAsync(int id, UpdateRoleDto dto);

            /// <summary>
            /// Supprime un utilisateur (soft delete recommandé)
            /// </summary>
            Task<ApiResponse<bool>> DeleteRoleAsync(int id);

            /// <summary>
            /// Récupère les utilisateurs par rôle
            /// </summary>
            Task<ApiResponse<IEnumerable<RoleResponseDto>>> GetRolesByRoleAsync(int roleId);

            // ========== Gestion des rôles ==========

            /// <summary>
            /// Change le rôle d'un utilisateur
            /// </summary>
            Task<ApiResponse<bool>> ChangeUserRoleAsync(int roleId, int newRoleId);

         }
    }


