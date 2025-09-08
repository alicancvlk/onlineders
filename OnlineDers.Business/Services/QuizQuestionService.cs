using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Quiz;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class QuizQuestionService : IQuizQuestionService
    {
        private readonly IUnitOfWork _uow;

        public QuizQuestionService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<QuizQuestionListItemDto>> GetByCourseAsync(Guid courseId, Guid currentUserId, bool isAdmin, bool isInstructor, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            if (!isAdmin && !isInstructor)
            {
                var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
                if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);
            }

            var list = (await _uow.QuizQuestions.GetAllAsync(q => ((QuizQuestion)q).CourseId == courseId, ct)).Cast<QuizQuestion>()
                .OrderBy(q => q.Id)
                .Select(q => new QuizQuestionListItemDto
                {
                    Id = q.Id,
                    CourseId = q.CourseId,
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD
                }).ToList();
            return list;
        }

        public async Task<QuizQuestionDetailDto> GetDetailAsync(Guid id, Guid currentUserId, bool isAdmin, bool isInstructor, CancellationToken ct = default)
        {
            var q = await _uow.QuizQuestions.GetByIdAsync(id, ct) as QuizQuestion;
            if (q == null) throw new AppException("Question not found", 404);
            var course = await _uow.Courses.GetByIdAsync(q.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);

            if (!isAdmin && !isInstructor)
            {
                var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == course.Id && ((Enrollment)e).UserId == currentUserId, ct)).Any();
                if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);
            }

            return new QuizQuestionDetailDto
            {
                Id = q.Id,
                CourseId = q.CourseId,
                QuestionText = q.QuestionText,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectOption = (isAdmin || isInstructor) ? q.CorrectOption : null
            };
        }

        public async Task<Guid> CreateAsync(Guid courseId, QuizQuestionCreateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            var entity = new QuizQuestion
            {
                CourseId = courseId,
                QuestionText = dto.QuestionText,
                OptionA = dto.OptionA,
                OptionB = dto.OptionB,
                OptionC = dto.OptionC,
                OptionD = dto.OptionD,
                CorrectOption = dto.CorrectOption
            };
            await _uow.QuizQuestions.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, QuizQuestionUpdateDto dto, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.QuizQuestions.GetByIdAsync(id, ct) as QuizQuestion;
            if (entity == null) throw new AppException("Question not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            if (dto.QuestionText != null) entity.QuestionText = dto.QuestionText;
            if (dto.OptionA != null) entity.OptionA = dto.OptionA;
            if (dto.OptionB != null) entity.OptionB = dto.OptionB;
            if (dto.OptionC != null) entity.OptionC = dto.OptionC;
            if (dto.OptionD != null) entity.OptionD = dto.OptionD;
            if (dto.CorrectOption != null) entity.CorrectOption = dto.CorrectOption;

            _uow.QuizQuestions.Update(entity);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var entity = await _uow.QuizQuestions.GetByIdAsync(id, ct) as QuizQuestion;
            if (entity == null) throw new AppException("Question not found", 404);
            var course = await _uow.Courses.GetByIdAsync(entity.CourseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("You are not allowed to manage this course.", 403);

            try
            {
                _uow.QuizQuestions.Delete(entity);
                await _uow.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw new AppException("Question has answers.", 409);
            }
        }
    }
}


