using OnlineDers.DTOs.Quiz;

namespace OnlineDers.Business.Interfaces
{
    public interface IQuizQuestionService
    {
        Task<List<QuizQuestionListItemDto>> GetByCourseAsync(Guid courseId, Guid currentUserId, bool isAdmin, bool isInstructor, CancellationToken ct = default);
        Task<QuizQuestionDetailDto> GetDetailAsync(Guid id, Guid currentUserId, bool isAdmin, bool isInstructor, CancellationToken ct = default);
        Task<Guid> CreateAsync(Guid courseId, QuizQuestionCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task UpdateAsync(Guid id, QuizQuestionUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


