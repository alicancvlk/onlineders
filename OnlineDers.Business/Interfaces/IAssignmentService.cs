using OnlineDers.DTOs.Assignments;

namespace OnlineDers.Business.Interfaces
{
    public interface IAssignmentService
    {
        Task<List<AssignmentListItemDto>> GetByCourseAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task<AssignmentDetailDto> GetDetailAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task<Guid> CreateAsync(Guid courseId, AssignmentCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task UpdateAsync(Guid id, AssignmentUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


