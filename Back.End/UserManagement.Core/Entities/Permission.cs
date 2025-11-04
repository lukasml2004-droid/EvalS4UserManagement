// Classe Permission si elle n'existe pas déjà
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Permissions")]
    public class Permission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        [Column(TypeName = "nvarchar(200)")]
        public string? Description { get; set; }

        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string? Category { get; set; } // Ex: "Users", "Reports", "Settings"

        public DateTime CreatedAt { get; set; }

        // Navigation property - Relation many-to-many avec Role
        public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}