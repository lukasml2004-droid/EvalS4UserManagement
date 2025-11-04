using System;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// DTO pour la réponse d'un rôle
    /// </summary>
    public class RoleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int UserCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Propriété Permissions supprimée car non présente dans l'entité Role
        // Si vous avez besoin de permissions, il faudrait :
        // 1. Ajouter une entité Permission
        // 2. Créer une relation Many-to-Many entre Role et Permission
        // 3. Puis restaurer cette propriété
    }
}