using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.DTOs.Lessons;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")] // we will define full routes per action
    [Authorize]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonService _service;

        public LessonsController(ILessonService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("courses/{courseId:guid}/lessons")]
        [ProducesResponseType(typeof(IEnumerable<LessonListItemDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCourse(Guid courseId, CancellationToken ct)
        {
            var list = await _service.GetByCourseAsync(courseId, ct);
            return Ok(list);
        }

        [AllowAnonymous]
        [HttpGet("lessons/{id:guid}")]
        [ProducesResponseType(typeof(LessonDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDetail(Guid id, CancellationToken ct)
        {
            var dto = await _service.GetDetailAsync(id, ct);
            return Ok(dto);
        }

        [HttpPost("courses/{courseId:guid}/lessons")]
        [Authorize(Roles = "Eğitmen,Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(Guid courseId, [FromBody] LessonCreateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var id = await _service.CreateAsync(courseId, dto, currentUserId, isAdmin, ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
        }

        [HttpPut("lessons/{id:guid}")]
        [Authorize(Roles = "Eğitmen,Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update(Guid id, [FromBody] LessonUpdateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.UpdateAsync(id, dto, currentUserId, isAdmin, ct);
            return NoContent();
        }

        [HttpDelete("lessons/{id:guid}")]
        [Authorize(Roles = "Eğitmen,Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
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


