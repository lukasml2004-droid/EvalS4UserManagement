using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Request
{
    /// <summary> 
    /// DTO pour la mise à jour partielle d'un utilisateur 
    /// Tous les champs sont optionnels - seuls les champs fournis seront mis à jour 
    /// </summary> 
    public class UpdateUserDto
    {
        /// <summary> 
        /// Nouvel email (optionnel) 
        /// Si fourni, doit être unique dans le système 
        /// </summary> 
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string? Email { get; set; }

        /// <summary> 
        /// Nouveau prénom (optionnel) 
        /// </summary> 
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
            ErrorMessage = "First name can only contain letters")]
        public string? FirstName { get; set; }

        /// <summary> 
        /// Nouveau nom de famille (optionnel) 
        /// </summary> 
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
            ErrorMessage = "Last name can only contain letters")]
        public string? LastName { get; set; }

        /// <summary> 
        /// Nouveau numéro de téléphone (optionnel) 
        /// </summary> 
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        /// <summary> 
        /// Activation/Désactivation du compte (admin uniquement) 
        /// </summary> 
        public bool? IsActive { get; set; }

        /// <summary> 
        /// Changement de rôle (admin uniquement) 
        /// </summary> 
        [Range(1, int.MaxValue, ErrorMessage = "Invalid role ID")]
        public int? RoleId { get; set; }

        /// <summary> 
        /// URL de la photo de profil (optionnel) 
        /// </summary> 
        [Url(ErrorMessage = "Invalid URL format")]
        [StringLength(500, ErrorMessage = "Profile picture URL cannot exceed 500 characters")]
        public string? ProfilePictureUrl { get; set; }

        /// <summary> 
        /// Biographie ou description (optionnel) 
        /// </summary> 
        [StringLength(1000, ErrorMessage = "Bio cannot exceed 1000 characters")]
        public string? Bio { get; set; }
    }
}
