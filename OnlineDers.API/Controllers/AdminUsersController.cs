using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Results;
using OnlineDers.DTOs.Users;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    [Produces("application/json")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserAdminService _service;

        public AdminUsersController(IUserAdminService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<UserListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<UserListItemDto>>> Get([FromQuery] string? q, [FromQuery] string? role, [FromQuery] bool? isActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var result = await _service.GetListAsync(q, role, isActive, page, pageSize, ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserDetailDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDetailDto>> GetById(Guid id, CancellationToken ct = default)
        {
            var dto = await _service.GetByIdAsync(id, ct);
            return Ok(dto);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateDto dto, CancellationToken ct = default)
        {
            await _service.UpdateAsync(id, dto, ct);
            return NoContent();
        }

        [HttpPatch("{id:guid}/password")]
        public async Task<IActionResult> ResetPassword(Guid id, [FromBody] PasswordResetDto dto, CancellationToken ct = default)
        {
            await _service.ResetPasswordAsync(id, dto, ct);
            return NoContent();
        }

        [HttpPatch("{id:guid}/roles")]
        public async Task<IActionResult> AssignRoles(Guid id, [FromBody] AssignRolesDto dto, CancellationToken ct = default)
        {
            await _service.AssignRolesAsync(id, dto, ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}


