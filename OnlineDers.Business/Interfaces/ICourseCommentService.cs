using OnlineDers.Common.Results;
using OnlineDers.DTOs.Comments;

namespace OnlineDers.Business.Interfaces
{
    public interface ICourseCommentService
    {
        Task<PagedResult<CourseCommentListItemDto>> GetByCourseAsync(Guid courseId, int page = 1, int pageSize = 20, CancellationToken ct = default);
        Task<CourseRatingSummaryDto> GetRatingSummaryAsync(Guid courseId, CancellationToken ct = default);
        Task<Guid> CreateAsync(Guid courseId, OnlineDers.DTOs.Comments.CourseCommentCreateDto dto, Guid currentUserId, CancellationToken ct = default);
        Task DeleteAsync(Guid commentId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


