using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// DTOs pour la création et mise à jour de commentaire
    /// </summary>
    class CommentDto
    {
        public string Content { get; set; } = string.Empty;

        public int Note { get; set; }
        
        public DateTime CommentDate { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]

        public int EventId { get; set; }
        [ForeignKey("EventId")]

        public bool Approve { get; set; }

    }
}
