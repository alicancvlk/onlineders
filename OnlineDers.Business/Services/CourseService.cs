using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Common.Results;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Courses;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CourseService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PagedResult<CourseListItemDto>> GetListAsync(string? category, Guid? instructorId, string? q, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var query = _uow.Courses.AsQueryable().AsNoTracking().Cast<Course>();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(c => c.Category != null && c.Category.Contains(category));
            if (instructorId.HasValue)
                query = query.Where(c => c.InstructorId == instructorId.Value);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c => (c.Title != null && c.Title.Contains(q)) || (c.Description != null && c.Description.Contains(q)));

            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<CourseListItemDto>
            {
                Items = _mapper.Map<List<CourseListItemDto>>(items),
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<CourseDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _uow.Courses.AsQueryable().Include(c => c.Lessons).AsNoTracking().Cast<Course>().FirstOrDefaultAsync(c => c.Id == id, ct);
            if (entity == null) throw new AppException("Course not found", 404);
            return _mapper.Map<CourseDetailDto>(entity);
        }

        public async Task<Guid> CreateAsync(CourseCreateDto dto, Guid currentUserId, CancellationToken ct = default)
        {
            var entity = _mapper.Map<Course>(dto);
            entity.InstructorId = currentUserId;
            entity.CreatedAt = DateTime.UtcNow;
            await _uow.Courses.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, CourseUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Courses.GetByIdAsync(id, ct) as Course;
            if (entity == null) throw new AppException("Course not found", 404);
            if (!isAdmin && entity.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            if (dto.Title != null) entity.Title = dto.Title;
            if (dto.Description != null) entity.Description = dto.Description;
            if (dto.Category != null) entity.Category = dto.Category;
            if (dto.IsPublished.HasValue) entity.IsPublished = dto.IsPublished.Value;

            _uow.Courses.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.Courses.GetByIdAsync(id, ct) as Course;
            if (entity == null) throw new AppException("Course not found", 404);
            if (!isAdmin && entity.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            try
            {
                _uow.Courses.Delete(entity);
                await _uow.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw new AppException("Course has related data", 409);
            }
        }
    }
}


