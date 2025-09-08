using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Results;
using OnlineDers.DTOs.Enrollments;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        public EnrollmentsController(IEnrollmentService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet("enrollments/my")]
        [ProducesResponseType(typeof(PagedResult<EnrollmentListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<EnrollmentListItemDto>>> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.GetMyEnrollmentsAsync(currentUserId, page, pageSize, ct);
            return Ok(result);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpGet("courses/{courseId:guid}/enrollments")]
        [ProducesResponseType(typeof(PagedResult<EnrollmentListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<EnrollmentListItemDto>>> GetCourseEnrollments([FromRoute] Guid courseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            // service kendi içinde instructor check'ini yapacak, burada admin veya instructor olduğunu kabul edip veririz
            var result = await _service.GetCourseEnrollmentsAsync(courseId, currentUserId, isAdmin || true, page, pageSize, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("courses/{courseId:guid}/enroll")]
        [ProducesResponseType(typeof(EnrollResponseDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<EnrollResponseDto>> Enroll([FromRoute] Guid courseId, CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var dto = await _service.EnrollAsync(courseId, currentUserId, ct);
            return Created($"/api/courses/{courseId}/enrollments", dto);
        }

        [Authorize]
        [HttpDelete("courses/{courseId:guid}/enroll")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Unenroll([FromRoute] Guid courseId, CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.UnenrollAsync(courseId, currentUserId, isAdmin, ct);
            return NoContent();
        }
    }
}


