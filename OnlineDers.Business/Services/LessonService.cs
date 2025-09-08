using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Lessons;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class LessonService : ILessonService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public LessonService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<LessonListItemDto>> GetByCourseAsync(Guid courseId, CancellationToken ct = default)
        {
            var list = (await _uow.Lessons.GetAllAsync(l => ((Lesson)l).CourseId == courseId, ct)).Cast<Lesson>().OrderBy(l => l.OrderNo).ToList();
            return _mapper.Map<List<LessonListItemDto>>(list);
        }

        public async Task<Guid> CreateAsync(Guid courseId, LessonCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            var entity = _mapper.Map<Lesson>(dto);
            entity.CourseId = courseId;
            await _uow.Lessons.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task<LessonDetailDto> GetDetailAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _uow.Lessons.GetByIdAsync(id, ct) as Lesson;
            if (entity == null) throw new AppException("Lesson not found", 404);
            return _mapper.Map<LessonDetailDto>(entity);
        }

        public async Task UpdateAsync(Guid id, LessonUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Lessons.GetByIdAsync(id, ct) as Lesson;
            if (entity == null) throw new AppException("Lesson not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            if (dto.Title != null) entity.Title = dto.Title;
            if (dto.ContentUrl != null) entity.ContentUrl = dto.ContentUrl;
            if (dto.VideoUrl != null) entity.VideoUrl = dto.VideoUrl;
            if (dto.DurationSeconds.HasValue) entity.DurationSeconds = dto.DurationSeconds;
            if (dto.OrderNo.HasValue) entity.OrderNo = dto.OrderNo.Value;

            _uow.Lessons.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Lessons.GetByIdAsync(id, ct) as Lesson;
            if (entity == null) throw new AppException("Lesson not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            _uow.Lessons.Delete(entity);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


