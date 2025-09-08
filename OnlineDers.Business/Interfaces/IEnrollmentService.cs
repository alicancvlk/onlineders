using OnlineDers.Common.Results;
using OnlineDers.DTOs.Enrollments;

namespace OnlineDers.Business.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollResponseDto> EnrollAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default);
        Task UnenrollAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task<PagedResult<EnrollmentListItemDto>> GetMyEnrollmentsAsync(Guid currentUserId, int page = 1, int pageSize = 20, CancellationToken ct = default);
        Task<PagedResult<EnrollmentListItemDto>> GetCourseEnrollmentsAsync(Guid courseId, Guid currentUserId, bool isAdminOrInstructorOfCourse, int page = 1, int pageSize = 50, CancellationToken ct = default);
    }
}


