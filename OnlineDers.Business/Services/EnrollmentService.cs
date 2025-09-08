using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Common.Results;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Enrollments;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _uow;

        public EnrollmentService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<EnrollResponseDto> EnrollAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            var exists = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (exists) throw new AppException("User already enrolled to this course", 409);

            var enrollment = new Enrollment
            {
                CourseId = courseId,
                UserId = currentUserId,
                EnrolledAt = DateTime.UtcNow
            };
            await _uow.Enrollments.AddAsync(enrollment, ct);
            await _uow.SaveChangesAsync(ct);

            return new EnrollResponseDto
            {
                EnrollmentId = enrollment.Id,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt
            };
        }

        public async Task UnenrollAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var enrollment = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Cast<Enrollment>().FirstOrDefault();
            if (enrollment == null) throw new AppException("Enrollment not found", 404);

            try
            {
                _uow.Enrollments.Delete(enrollment);
                await _uow.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw new AppException("Enrollment has related data", 409);
            }
        }

        public async Task<PagedResult<EnrollmentListItemDto>> GetMyEnrollmentsAsync(Guid currentUserId, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var query = _uow.Enrollments.AsQueryable().Cast<Enrollment>().Where(e => e.UserId == currentUserId).AsNoTracking();
            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(e => e.EnrolledAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // join course title
            var courseIds = items.Select(i => i.CourseId).Distinct().ToList();
            var courses = (await _uow.Courses.GetAllAsync(c => courseIds.Contains(((Course)c).Id), ct)).Cast<Course>().ToDictionary(c => c.Id, c => c);

            var dtos = items.Select(i => new EnrollmentListItemDto
            {
                CourseId = i.CourseId,
                CourseTitle = courses.TryGetValue(i.CourseId, out var c) ? c.Title : string.Empty,
                EnrolledAt = i.EnrolledAt,
                ProgressPercent = i.ProgressPercent
            }).ToList();

            return new PagedResult<EnrollmentListItemDto> { Items = dtos, Total = total, Page = page, PageSize = pageSize };
        }

        public async Task<PagedResult<EnrollmentListItemDto>> GetCourseEnrollmentsAsync(Guid courseId, Guid currentUserId, bool isAdminOrInstructorOfCourse, int page = 1, int pageSize = 50, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            var isAllowed = isAdminOrInstructorOfCourse || course.InstructorId == currentUserId;
            if (!isAllowed) throw new AppException("Forbidden", 403);

            var query = _uow.Enrollments.AsQueryable().Cast<Enrollment>().Where(e => e.CourseId == courseId).AsNoTracking();
            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(e => e.EnrolledAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(i => new EnrollmentListItemDto
            {
                CourseId = i.CourseId,
                CourseTitle = course.Title,
                EnrolledAt = i.EnrolledAt,
                ProgressPercent = i.ProgressPercent
            }).ToList();

            return new PagedResult<EnrollmentListItemDto> { Items = dtos, Total = total, Page = page, PageSize = pageSize };
        }
    }
}


