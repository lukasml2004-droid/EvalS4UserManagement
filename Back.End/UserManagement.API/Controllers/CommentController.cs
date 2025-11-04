using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// GET: api/users
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var result = await _commentService.GetAllCommentsAsync();

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }


        /// <summary>
        /// Récupère un utilisateur par son ID
        /// GET: api/Comments/5
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid Comment ID" });
            }

            var result = await _commentService.GetCommentByIdAsync(id);

            if (result.Success)
            {
                return Ok(result);
            }

            if (result.StatusCode == 404)
            {
                return NotFound(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Crée un nouvel utilisateur
        /// POST: api/Comments
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] RegisterRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _commentService.CreateCommentAsync(dto);

            if (result.Success)
            {
                return CreatedAtAction(
                    nameof(GetCommentById),
                    new { id = result.Data?.Id },
                    result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Met à jour un utilisateur existant
        /// PUT: api/Comments/5
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] UpdateCommentDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid Comment ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _commentService.UpdateCommentAsync(id, dto);

            if (result.Success)
            {
                return Ok(result);
            }

            if (result.StatusCode == 404)
            {
                return NotFound(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Supprime un utilisateur
        /// DELETE: api/Comments/5
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid Comment ID" });
            }

            var result = await _commentService.DeleteCommentAsync(id);

            if (result.Success)
            {
                return Ok(result);
            }

            if (result.StatusCode == 404)
            {
                return NotFound(result);
            }

            return StatusCode(result.StatusCode, result);
        }
        
    }
}
