using OnlineDers.DTOs.Lessons;

namespace OnlineDers.Business.Interfaces
{
    public interface ILessonService
    {
        Task<List<LessonListItemDto>> GetByCourseAsync(Guid courseId, CancellationToken ct = default);
        Task<Guid> CreateAsync(Guid courseId, LessonCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task<LessonDetailDto> GetDetailAsync(Guid id, CancellationToken ct = default);
        Task UpdateAsync(Guid id, LessonUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


