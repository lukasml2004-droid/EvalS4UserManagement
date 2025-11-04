using Microsoft.AspNetCore.Mvc;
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
        public class RoleController : ControllerBase
        {
            private readonly IRoleService _roleService;

            public RoleController(IRoleService roleService)
            {
                _roleService = roleService;
            }

            /// <summary>
            /// Récupère tous les utilisateurs
            /// GET: api/users
            /// </summary>
            [HttpGet]
            public async Task<IActionResult> GetAllRoles()
            {
                var result = await _roleService.GetAllRolesAsync();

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
            public async Task<IActionResult> GetRoleById(int id)
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid role ID" });
                }

                var result = await _roleService.GetRoleByIdAsync(id);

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
            public async Task<IActionResult> CreateRole([FromBody] RegisterRequestDto dto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _roleService.CreateRoleAsync(dto);

                if (result.Success)
                {
                    return CreatedAtAction(
                        nameof(GetRoleById),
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
            public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid role ID" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _roleService.UpdateRoleAsync(id, dto);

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
            public async Task<IActionResult> DeleteRole(int id)
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid role ID" });
                }

                var result = await _roleService.DeleteRoleAsync(id);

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
            public async Task<IActionResult> SearchRoles([FromQuery] string term)
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest(new { message = "Search term is required" });
                }

                var result = await _roleService.SearchRolesAsync(term);

                if (result.Success)
                {
                    return Ok(result);
                }

                return StatusCode(result.StatusCode, result);
            }

            
        }
   
}
