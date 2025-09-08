using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.DTOs.Submissions;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _service;

        public SubmissionsController(ISubmissionService service)
        {
            _service = service;
        }

        [HttpPost("assignments/{assignmentId:guid}/submissions")]
        [Authorize]
        public async Task<IActionResult> Create(Guid assignmentId, [FromBody] SubmissionCreateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.CreateAsync(assignmentId, dto, currentUserId, ct);
            return Created($"/api/assignments/{assignmentId}/my-submission", result);
        }

        [HttpGet("assignments/{assignmentId:guid}/my-submission")]
        [Authorize]
        public async Task<IActionResult> GetMine(Guid assignmentId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.GetMySubmissionAsync(assignmentId, currentUserId, ct);
            return Ok(result);
        }

        [HttpGet("assignments/{assignmentId:guid}/submissions")]
        [Authorize(Roles = "Eğitmen,Admin")]
        [ProducesResponseType(typeof(List<SubmissionListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByAssignment(Guid assignmentId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var list = await _service.GetByAssignmentAsync(assignmentId, currentUserId, isAdmin, ct);
            return Ok(list);
        }

        [HttpPut("submissions/{submissionId:guid}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(Guid submissionId, [FromBody] SubmissionUpdateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            await _service.UpdateAsync(submissionId, dto, currentUserId, ct);
            return NoContent();
        }

        [HttpDelete("submissions/{submissionId:guid}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid submissionId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.DeleteAsync(submissionId, currentUserId, isAdmin, ct);
            return NoContent();
        }

        [HttpPatch("submissions/{submissionId:guid}/score")]
        [Authorize(Roles = "Eğitmen,Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateScore(Guid submissionId, [FromBody] ScoreUpdateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.UpdateScoreAsync(submissionId, dto, currentUserId, isAdmin, ct);
            return NoContent();
        }
    }
}


