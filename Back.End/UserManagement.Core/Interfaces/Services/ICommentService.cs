using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Interfaces.Services
{
    interface ICommentService
    {
        Task<ApiResponse<IEnumerable<CommentDto>>> GetAllCommentsAsync();
        Task<CommentDto> GetCommentByIdAsync(int id);
        Task<CommentDto> CreateCommentAsync(CreateCommentDto dto);
        Task<CommentDto> UpdateCommentAsync(int id, UpdateCommentDto dto);
        Task<bool> DeleteCommentAsync(int id);
    }
}
