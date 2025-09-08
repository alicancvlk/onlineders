using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.DTOs.Assignments;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _service;

        public AssignmentsController(IAssignmentService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet("courses/{courseId:guid}/assignments")]
        public async Task<ActionResult<List<AssignmentListItemDto>>> GetByCourse(Guid courseId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var list = await _service.GetByCourseAsync(courseId, currentUserId, isAdmin, ct);
            return Ok(list);
        }

        [Authorize]
        [HttpGet("assignments/{id:guid}")]
        public async Task<ActionResult<AssignmentDetailDto>> GetDetail(Guid id, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var dto = await _service.GetDetailAsync(id, currentUserId, isAdmin, ct);
            return Ok(dto);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpPost("courses/{courseId:guid}/assignments")]
        public async Task<ActionResult<Guid>> Create(Guid courseId, [FromBody] AssignmentCreateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var id = await _service.CreateAsync(courseId, dto, currentUserId, isAdmin, ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, id);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpPut("assignments/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AssignmentUpdateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.UpdateAsync(id, dto, currentUserId, isAdmin, ct);
            return NoContent();
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpDelete("assignments/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.DeleteAsync(id, currentUserId, isAdmin, ct);
            return NoContent();
        }
    }
}


