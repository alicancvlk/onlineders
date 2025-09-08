using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Results;
using OnlineDers.DTOs.Comments;
using OnlineDers.API.Common;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    public class CourseCommentsController : ControllerBase
    {
        private readonly ICourseCommentService _service;

        public CourseCommentsController(ICourseCommentService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("courses/{courseId:guid}/comments")]
        [ProducesResponseType(typeof(PagedResult<CourseCommentListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<CourseCommentListItemDto>>> GetByCourse(Guid courseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var result = await _service.GetByCourseAsync(courseId, page, pageSize, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("courses/{courseId:guid}/rating")]
        [ProducesResponseType(typeof(CourseRatingSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<CourseRatingSummaryDto>> GetRatingSummary(Guid courseId, CancellationToken ct = default)
        {
            var result = await _service.GetRatingSummaryAsync(courseId, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("courses/{courseId:guid}/comments")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<ActionResult<Guid>> Create(Guid courseId, [FromBody] CourseCommentCreateDto dto, CancellationToken ct = default)
        {
            if (!User.TryGetUserId(out var currentUserId))
            {
                return Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Invalid user id claim.");
            }
            var id = await _service.CreateAsync(courseId, dto, currentUserId, ct);
            return Created($"/api/courses/{courseId}/comments", id);
        }

        [Authorize]
        [HttpDelete("courses/{courseId:guid}/comments/{commentId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(Guid courseId, Guid commentId, CancellationToken ct = default)
        {
            if (!User.TryGetUserId(out var currentUserId))
            {
                return Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Invalid user id claim.");
            }
            var isAdmin = User.IsInRole("Admin");
            await _service.DeleteAsync(commentId, currentUserId, isAdmin, ct);
            return NoContent();
        }
    }
}


