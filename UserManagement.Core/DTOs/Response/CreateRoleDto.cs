using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// DTOs pour la création et mise à jour de rôles
    /// </summary>
    public class CreateRoleDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<int>? PermissionIds { get; set; }
    }
}
