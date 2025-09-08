using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Assignments;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _uow;

        public AssignmentService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<AssignmentListItemDto>> GetByCourseAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            // Authorization: student must be enrolled; instructor must own; admin free
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            if (!isAdmin)
            {
                var isInstructor = course.InstructorId == currentUserId;
                if (!isInstructor)
                {
                    // for student access, check enrollment
                    var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
                    if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);
                }
            }

            var list = (await _uow.Assignments.GetAllAsync(a => ((Assignment)a).CourseId == courseId, ct)).Cast<Assignment>()
                .OrderBy(a => a.DueDate ?? DateTime.MaxValue)
                .ThenBy(a => a.Title)
                .Select(a => new AssignmentListItemDto
                {
                    Id = a.Id,
                    CourseId = a.CourseId,
                    Title = a.Title,
                    DueDateUtc = a.DueDate,
                    MaxPoint = a.MaxPoint
                }).ToList();
            return list;
        }

        public async Task<AssignmentDetailDto> GetDetailAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var a = await _uow.Assignments.GetByIdAsync(id, ct) as Assignment;
            if (a == null) throw new AppException("Assignment not found", 404);

            var course = await _uow.Courses.GetByIdAsync(a.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            if (!isAdmin)
            {
                var isInstructor = course.InstructorId == currentUserId;
                if (!isInstructor)
                {
                    var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == course.Id && ((Enrollment)e).UserId == currentUserId, ct)).Any();
                    if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);
                }
            }

            return new AssignmentDetailDto
            {
                Id = a.Id,
                CourseId = a.CourseId,
                Title = a.Title,
                Description = a.Description,
                DueDateUtc = a.DueDate,
                MaxPoint = a.MaxPoint
            };
        }

        public async Task<Guid> CreateAsync(Guid courseId, AssignmentCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new AppException("Title is required.", 400);
            if (!dto.MaxPoint.HasValue)
                throw new AppException("MaxPoint is required.", 400);

            var entity = new Assignment
            {
                CourseId = courseId,
                Title = dto.Title!,
                Description = dto.Description ?? string.Empty,
                DueDate = dto.DueDateUtc,
                MaxPoint = dto.MaxPoint.Value
            };
            await _uow.Assignments.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, AssignmentUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Assignments.GetByIdAsync(id, ct) as Assignment;
            if (entity == null) throw new AppException("Assignment not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            if (dto.Title != null) entity.Title = dto.Title;
            if (dto.Description != null) entity.Description = dto.Description;
            if (dto.DueDateUtc.HasValue) entity.DueDate = dto.DueDateUtc;
            if (dto.MaxPoint.HasValue) entity.MaxPoint = dto.MaxPoint;

            _uow.Assignments.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Assignments.GetByIdAsync(id, ct) as Assignment;
            if (entity == null) throw new AppException("Assignment not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            try
            {
                _uow.Assignments.Delete(entity);
                await _uow.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw new AppException("Assignment has related submissions.", 409);
            }
        }
    }
}


