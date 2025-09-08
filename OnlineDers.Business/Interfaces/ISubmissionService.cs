using OnlineDers.DTOs.Submissions;

namespace OnlineDers.Business.Interfaces
{
    public interface ISubmissionService
    {
        Task<SubmissionDetailDto> CreateAsync(Guid assignmentId, SubmissionCreateDto dto, Guid currentUserId, CancellationToken ct = default);
        Task<SubmissionDetailDto> GetMySubmissionAsync(Guid assignmentId, Guid currentUserId, CancellationToken ct = default);
        Task<List<SubmissionListItemDto>> GetByAssignmentAsync(Guid assignmentId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task UpdateAsync(Guid submissionId, SubmissionUpdateDto dto, Guid currentUserId, CancellationToken ct = default);
        Task DeleteAsync(Guid submissionId, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
        Task UpdateScoreAsync(Guid submissionId, ScoreUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default);
    }
}


