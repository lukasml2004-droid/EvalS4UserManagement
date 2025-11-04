using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UserManagement.Core.Constants.ApiConstants;

namespace UserManagement.Core.DTOs.Request
{
    class UpdateCommentDto
    {
        /// <summary> 
        /// Nouvel email (optionnel) 
        /// Si fourni, doit être unique dans le système 
        /// </summary> 
        [StringLength(256, ErrorMessage = "Comment cannot exceed 256 characters")]
        public string? Content { get; set; }

        /// <summary> 
        /// Nouvelle note (optionnel) 
        /// </summary> 
        [Range(1, 5)]
        public int? Note { get; set; }

        /// <summary> 
        /// Nouveau nom de famille (optionnel) 
        /// </summary> 
        public bool? Approve { get; set; }
    }
}
