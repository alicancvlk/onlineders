using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Submissions;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly IUnitOfWork _uow;

        public SubmissionService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubmissionDetailDto> CreateAsync(Guid assignmentId, SubmissionCreateDto dto, Guid currentUserId, CancellationToken ct = default)
        {
            var assignment = await _uow.Assignments.AsQueryable().Cast<Assignment>().Include(a => a.Course).FirstOrDefaultAsync(a => a.Id == assignmentId, ct);
            if (assignment == null) throw new AppException("Assignment not found", 404);

            // Must be enrolled
            var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == assignment.CourseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);

            // Deadline
            if (assignment.DueDate.HasValue && DateTime.UtcNow > assignment.DueDate.Value)
                throw new AppException("Deadline passed.", 409);

            // Unique
            var exists = (await _uow.Submissions.GetAllAsync(s => ((Submission)s).AssignmentId == assignmentId && ((Submission)s).StudentId == currentUserId, ct)).Any();
            if (exists) throw new AppException("Submission already exists.", 409);

            var entity = new Submission
            {
                AssignmentId = assignmentId,
                StudentId = currentUserId,
                FileUrl = dto.FileUrl,
                AnswerText = dto.AnswerText,
                SubmittedAt = DateTime.UtcNow
            };
            await _uow.Submissions.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return new SubmissionDetailDto
            {
                Id = entity.Id,
                AssignmentId = entity.AssignmentId,
                StudentId = entity.StudentId,
                FileUrl = entity.FileUrl,
                AnswerText = entity.AnswerText,
                SubmittedAtUtc = entity.SubmittedAt,
                Score = entity.Score,
                IsLate = assignment.DueDate.HasValue && entity.SubmittedAt > assignment.DueDate.Value
            };
        }

        public async Task<SubmissionDetailDto> GetMySubmissionAsync(Guid assignmentId, Guid currentUserId, CancellationToken ct = default)
        {
            var submission = (await _uow.Submissions.GetAllAsync(s => ((Submission)s).AssignmentId == assignmentId && ((Submission)s).StudentId == currentUserId, ct)).Cast<Submission>().FirstOrDefault();
            if (submission == null) throw new AppException("Submission not found", 404);
            var assignment = await _uow.Assignments.GetByIdAsync(assignmentId, ct) as Assignment;
            return new SubmissionDetailDto
            {
                Id = submission.Id,
                AssignmentId = submission.AssignmentId,
                StudentId = submission.StudentId,
                FileUrl = submission.FileUrl,
                AnswerText = submission.AnswerText,
                SubmittedAtUtc = submission.SubmittedAt,
                Score = submission.Score,
                IsLate = assignment != null && assignment.DueDate.HasValue && submission.SubmittedAt > assignment.DueDate.Value
            };
        }

        public async Task<List<SubmissionListItemDto>> GetByAssignmentAsync(Guid assignmentId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var assignment = await _uow.Assignments.AsQueryable().Cast<Assignment>().Include(a => a.Course).FirstOrDefaultAsync(a => a.Id == assignmentId, ct);
            if (assignment == null) throw new AppException("Assignment not found", 404);
            if (!isAdmin && assignment.Course!.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            var list = (await _uow.Submissions.GetAllAsync(s => ((Submission)s).AssignmentId == assignmentId, ct)).Cast<Submission>().OrderByDescending(s => s.SubmittedAt).ToList();
            return list.Select(s => new SubmissionListItemDto
            {
                Id = s.Id,
                AssignmentId = s.AssignmentId,
                StudentId = s.StudentId,
                SubmittedAtUtc = s.SubmittedAt,
                Score = s.Score,
                IsLate = assignment.DueDate.HasValue && s.SubmittedAt > assignment.DueDate.Value
            }).ToList();
        }

        public async Task UpdateAsync(Guid submissionId, SubmissionUpdateDto dto, Guid currentUserId, CancellationToken ct = default)
        {
            var entity = await _uow.Submissions.GetByIdAsync(submissionId, ct) as Submission;
            if (entity == null) throw new AppException("Submission not found", 404);
            if (entity.StudentId != currentUserId) throw new AppException("Forbidden", 403);

            var assignment = await _uow.Assignments.GetByIdAsync(entity.AssignmentId, ct) as Assignment;
            if (assignment == null) throw new AppException("Assignment not found", 404);
            if (assignment.DueDate.HasValue && DateTime.UtcNow > assignment.DueDate.Value) throw new AppException("Deadline passed.", 409);
            if (entity.Score.HasValue) throw new AppException("Already graded", 409);

            if (dto.FileUrl != null) entity.FileUrl = dto.FileUrl;
            if (dto.AnswerText != null) entity.AnswerText = dto.AnswerText;

            _uow.Submissions.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid submissionId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Submissions.GetByIdAsync(submissionId, ct) as Submission;
            if (entity == null) throw new AppException("Submission not found", 404);
            var assignment = await _uow.Assignments.GetByIdAsync(entity.AssignmentId, ct) as Assignment;
            if (assignment == null) throw new AppException("Assignment not found", 404);
            if (!isAdmin && entity.StudentId != currentUserId) throw new AppException("Forbidden", 403);
            if (!isAdmin && assignment.DueDate.HasValue && DateTime.UtcNow > assignment.DueDate.Value) throw new AppException("Deadline passed.", 409);

            _uow.Submissions.Delete(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task UpdateScoreAsync(Guid submissionId, ScoreUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Submissions.AsQueryable().Cast<Submission>().Include(s => s.Assignment).ThenInclude(a => a!.Course).FirstOrDefaultAsync(s => s.Id == submissionId, ct);
            if (entity == null) throw new AppException("Submission not found", 404);
            var course = entity.Assignment!.Course!;
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("Forbidden", 403);
            if (!entity.Assignment!.MaxPoint.HasValue) throw new AppException("Score cannot be set when MaxPoint is null.", 409);
            if (dto.Score < 0 || dto.Score > entity.Assignment!.MaxPoint!.Value) throw new AppException("Invalid score value.", 409);

            entity.Score = dto.Score;
            _uow.Submissions.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


