using OnlineDers.Common.Results;
using OnlineDers.DTOs.Courses;

namespace OnlineDers.Business.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<CourseListItemDto>> GetListAsync(string? category, Guid? instructorId, string? q, int page = 1, int pageSize = 20, CancellationToken ct = default);
        Task<CourseDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Guid> CreateAsync(CourseCreateDto dto, Guid currentUserId, CancellationToken ct = default);
        Task UpdateAsync(Guid id, CourseUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


