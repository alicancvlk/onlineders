using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.DTOs.Quiz;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    public class QuizQuestionsController : ControllerBase
    {
        private readonly IQuizQuestionService _service;

        public QuizQuestionsController(IQuizQuestionService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet("courses/{courseId:guid}/quiz/questions")]
        public async Task<ActionResult<List<QuizQuestionListItemDto>>> GetByCourse(Guid courseId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var isInstructor = User.IsInRole("Eğitmen");
            var list = await _service.GetByCourseAsync(courseId, currentUserId, isAdmin, isInstructor, ct);
            return Ok(list);
        }

        [Authorize]
        [HttpGet("quiz/questions/{id:guid}")]
        public async Task<ActionResult<QuizQuestionDetailDto>> GetDetail(Guid id, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var isInstructor = User.IsInRole("Eğitmen");
            var dto = await _service.GetDetailAsync(id, currentUserId, isAdmin, isInstructor, ct);
            return Ok(dto);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpPost("courses/{courseId:guid}/quiz/questions")]
        public async Task<ActionResult<Guid>> Create(Guid courseId, [FromBody] QuizQuestionCreateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var id = await _service.CreateAsync(courseId, dto, currentUserId, isAdmin, ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, id);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpPut("quiz/questions/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] QuizQuestionUpdateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            await _service.UpdateAsync(id, dto, currentUserId, isAdmin, ct);
            return NoContent();
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpDelete("quiz/questions/{id:guid}")]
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


