using OnlineDers.DTOs.Quiz;

namespace OnlineDers.Business.Interfaces
{
    public interface IQuizAnswerService
    {
        Task<QuizAnswerDetailDto> AnswerAsync(Guid questionId, QuizAnswerCreateDto dto, Guid currentUserId, CancellationToken ct = default);
        Task<List<QuizAnswerDetailDto>> GetMyAnswersByCourseAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default);
        Task<QuizScoreDto> GetMyScoreByCourseAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default);
        Task<QuizCourseResultsDto> GetCourseResultsAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


