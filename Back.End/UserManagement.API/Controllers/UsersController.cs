using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.API.Controllers
{
    /// <summary>
    /// Controller pour gérer les utilisateurs
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// GET: api/users
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Récupère un utilisateur par son ID
        /// GET: api/users/5
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            var result = await _userService.GetUserByIdAsync(id);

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
        /// POST: api/users
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] RegisterRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.CreateUserAsync(dto);

            if (result.Success)
            {
                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = result.Data?.Id },
                    result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Met à jour un utilisateur existant
        /// PUT: api/users/5
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.UpdateUserAsync(id, dto);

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
        /// DELETE: api/users/5
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            var result = await _userService.DeleteUserAsync(id);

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
        /// Recherche des utilisateurs
        /// GET: api/users/search?term=john
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest(new { message = "Search term is required" });
            }

            var result = await _userService.SearchUsersAsync(term);

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Change le mot de passe d'un utilisateur
        /// POST: api/users/{id}/change-password
        /// </summary>
        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.ChangePasswordAsync(id, dto);

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Active un utilisateur
        /// POST: api/users/{id}/activate
        /// </summary>
        [HttpPost("{id}/activate")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            var result = await _userService.ActivateUserAsync(id);

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Désactive un utilisateur
        /// POST: api/users/{id}/deactivate
        /// </summary>
        [HttpPost("{id}/deactivate")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            var result = await _userService.DeactivateUserAsync(id);

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Récupère les utilisateurs par rôle
        /// GET: api/users/role/{roleId}
        /// </summary>
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetUsersByRole(int roleId)
        {
            if (roleId <= 0)
            {
                return BadRequest(new { message = "Invalid role ID" });
            }

            var result = await _userService.GetUsersByRoleAsync(roleId);

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }
    }
}