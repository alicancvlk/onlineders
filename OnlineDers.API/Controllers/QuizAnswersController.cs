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
    public class QuizAnswersController : ControllerBase
    {
        private readonly IQuizAnswerService _service;

        public QuizAnswersController(IQuizAnswerService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("quiz/questions/{questionId:guid}/answer")]
        public async Task<ActionResult<QuizAnswerDetailDto>> Answer(Guid questionId, [FromBody] QuizAnswerCreateDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.AnswerAsync(questionId, dto, currentUserId, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("courses/{courseId:guid}/quiz/my-answers")]
        public async Task<ActionResult<List<QuizAnswerDetailDto>>> GetMyAnswersByCourse(Guid courseId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.GetMyAnswersByCourseAsync(courseId, currentUserId, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("courses/{courseId:guid}/quiz/my-score")]
        public async Task<ActionResult<QuizScoreDto>> GetMyScore(Guid courseId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var result = await _service.GetMyScoreByCourseAsync(courseId, currentUserId, ct);
            return Ok(result);
        }

        [Authorize(Roles = "Eğitmen,Admin")]
        [HttpGet("courses/{courseId:guid}/quiz/results")]
        public async Task<ActionResult<QuizCourseResultsDto>> GetCourseResults(Guid courseId, CancellationToken ct)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var isAdmin = User.IsInRole("Admin");
            var result = await _service.GetCourseResultsAsync(courseId, currentUserId, isAdmin, ct);
            return Ok(result);
        }
    }
}


