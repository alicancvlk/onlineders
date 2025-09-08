using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Common.Results;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Comments;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class CourseCommentService : ICourseCommentService
    {
        private readonly IUnitOfWork _uow;

        public CourseCommentService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<CourseCommentListItemDto>> GetByCourseAsync(Guid courseId, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var query = _uow.CourseComments.AsQueryable().Cast<CourseComment>().Where(c => c.CourseId == courseId).AsNoTracking();
            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var userIds = items.Select(i => i.StudentId).Distinct().ToList();
            var users = (await _uow.Users.GetAllAsync(u => userIds.Contains(((User)u).Id), ct)).Cast<User>().ToDictionary(u => u.Id, u => u);

            var dtos = items.Select(i => new CourseCommentListItemDto
            {
                Id = i.Id,
                CourseId = i.CourseId,
                StudentId = i.StudentId,
                StudentName = users.TryGetValue(i.StudentId, out var u) ? u.FullName : string.Empty,
                Rating = i.Rating,
                CommentText = i.CommentText,
                CreatedAtUtc = i.CreatedAt
            }).ToList();

            return new PagedResult<CourseCommentListItemDto> { Items = dtos, Total = total, Page = page, PageSize = pageSize };
        }

        public async Task<CourseRatingSummaryDto> GetRatingSummaryAsync(Guid courseId, CancellationToken ct = default)
        {
            var query = _uow.CourseComments.AsQueryable().Cast<CourseComment>().Where(c => c.CourseId == courseId).AsNoTracking();
            var count = await query.CountAsync(ct);
            double avg = 0;
            if (count > 0)
            {
                avg = Math.Round(await query.AverageAsync(c => (double)c.Rating, ct), 2);
            }
            return new CourseRatingSummaryDto { CourseId = courseId, Count = count, Average = avg };
        }

        public async Task<Guid> CreateAsync(Guid courseId, CourseCommentCreateDto dto, Guid currentUserId, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);

            var exist = (await _uow.CourseComments.GetAllAsync(c => ((CourseComment)c).CourseId == courseId && ((CourseComment)c).StudentId == currentUserId, ct)).Any();
            if (exist) throw new AppException("Comment already exists.", 409);

            var entity = new CourseComment
            {
                CourseId = courseId,
                StudentId = currentUserId,
                Rating = dto.Rating,
                CommentText = dto.CommentText,
                CreatedAt = DateTime.UtcNow
            };
            await _uow.CourseComments.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task DeleteAsync(Guid commentId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.CourseComments.GetByIdAsync(commentId, ct) as CourseComment;
            if (entity == null) throw new AppException("Comment not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            var canDelete = isAdmin || entity.StudentId == currentUserId || course.InstructorId == currentUserId;
            if (!canDelete) throw new AppException("You are not allowed to remove this comment.", 403);

            _uow.CourseComments.Delete(entity);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


