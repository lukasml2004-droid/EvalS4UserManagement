using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Request
{
    /// <summary>
    /// DTO pour la création d'un nouveau commentaire
    /// </summary>
    class CreateCommentDto
    {
        /// <summary>
        /// Contenu du commentaire
        /// </summary>
        [Required]
        [StringLength(256)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Note du commentaire
        /// </summary>
        [Range(1, 5)]
        public int Note { get; set; }

        /// <summary>
        /// Indique si l'utilisateur veut rester connecté
        /// </summary>
        public bool Approve { get; set; } = true;

        [Required]
        public int UserId { get; set; }

        [Required]
        public int EventId { get; set; }
    }
}
