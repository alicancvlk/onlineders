using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Quiz;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class QuizAnswerService : IQuizAnswerService
    {
        private readonly IUnitOfWork _uow;

        public QuizAnswerService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<QuizAnswerDetailDto> AnswerAsync(Guid questionId, QuizAnswerCreateDto dto, Guid currentUserId, CancellationToken ct = default)
        {
            var q = await _uow.QuizQuestions.AsQueryable().Cast<QuizQuestion>().Include(x => x.Course).FirstOrDefaultAsync(x => x.Id == questionId, ct);
            if (q == null) throw new AppException("Question not found", 404);

            var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == q.CourseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);

            var existing = (await _uow.QuizAnswers.GetAllAsync(a => ((QuizAnswer)a).QuizQuestionId == questionId && ((QuizAnswer)a).StudentId == currentUserId, ct)).Cast<QuizAnswer>().FirstOrDefault();
            var isCorrect = string.Equals(dto.SelectedOption, q.CorrectOption, StringComparison.OrdinalIgnoreCase);
            if (existing == null)
            {
                var entity = new QuizAnswer
                {
                    QuizQuestionId = questionId,
                    StudentId = currentUserId,
                    SelectedOption = dto.SelectedOption,
                    IsCorrect = isCorrect,
                    AnsweredAt = DateTime.UtcNow
                };
                await _uow.QuizAnswers.AddAsync(entity, ct);
                await _uow.SaveChangesAsync(ct);
                return new QuizAnswerDetailDto { Id = entity.Id, QuizQuestionId = entity.QuizQuestionId, StudentId = entity.StudentId, SelectedOption = entity.SelectedOption, IsCorrect = entity.IsCorrect, AnsweredAtUtc = entity.AnsweredAt };
            }
            else
            {
                existing.SelectedOption = dto.SelectedOption;
                existing.IsCorrect = isCorrect;
                existing.AnsweredAt = DateTime.UtcNow;
                _uow.QuizAnswers.Update(existing);
                await _uow.SaveChangesAsync(ct);
                return new QuizAnswerDetailDto { Id = existing.Id, QuizQuestionId = existing.QuizQuestionId, StudentId = existing.StudentId, SelectedOption = existing.SelectedOption, IsCorrect = existing.IsCorrect, AnsweredAtUtc = existing.AnsweredAt };
            }
        }

        public async Task<List<QuizAnswerDetailDto>> GetMyAnswersByCourseAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default)
        {
            var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);

            var qIds = (await _uow.QuizQuestions.GetAllAsync(q => ((QuizQuestion)q).CourseId == courseId, ct)).Cast<QuizQuestion>().Select(q => q.Id).ToList();
            var answers = (await _uow.QuizAnswers.GetAllAsync(a => qIds.Contains(((QuizAnswer)a).QuizQuestionId) && ((QuizAnswer)a).StudentId == currentUserId, ct)).Cast<QuizAnswer>().ToList();
            return answers.Select(a => new QuizAnswerDetailDto { Id = a.Id, QuizQuestionId = a.QuizQuestionId, StudentId = a.StudentId, SelectedOption = a.SelectedOption, IsCorrect = a.IsCorrect, AnsweredAtUtc = a.AnsweredAt }).ToList();
        }

        public async Task<QuizScoreDto> GetMyScoreByCourseAsync(Guid courseId, Guid currentUserId, CancellationToken ct = default)
        {
            var enrolled = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId && ((Enrollment)e).UserId == currentUserId, ct)).Any();
            if (!enrolled) throw new AppException("You are not enrolled for this course.", 403);

            var totalQuestions = (await _uow.QuizQuestions.GetAllAsync(q => ((QuizQuestion)q).CourseId == courseId, ct)).Count;
            var answers = (await _uow.QuizAnswers.GetAllAsync(a => ((QuizAnswer)a).StudentId == currentUserId && ((QuizAnswer)a).QuizQuestionId != Guid.Empty, ct)).Cast<QuizAnswer>().ToList();
            var qIds = (await _uow.QuizQuestions.GetAllAsync(q => ((QuizQuestion)q).CourseId == courseId, ct)).Cast<QuizQuestion>().Select(q => q.Id).ToHashSet();
            answers = answers.Where(a => qIds.Contains(a.QuizQuestionId)).ToList();

            var answered = answers.Count;
            var correct = answers.Count(a => a.IsCorrect);
            var incorrect = answered - correct;
            var percent = totalQuestions == 0 ? 0 : Math.Round((double)correct / Math.Max(1, totalQuestions) * 100, 2);

            return new QuizScoreDto { CourseId = courseId, TotalQuestions = totalQuestions, AnsweredCount = answered, CorrectCount = correct, IncorrectCount = incorrect, Percent = percent };
        }

        public async Task<QuizCourseResultsDto> GetCourseResultsAsync(Guid courseId, Guid currentUserId, bool isAdmin, CancellationToken ct = default)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId, ct) as Course;
            if (course == null) throw new AppException("Course not found", 404);
            if (!isAdmin && course.InstructorId != currentUserId) throw new AppException("Forbidden", 403);

            var totalQuestions = (await _uow.QuizQuestions.GetAllAsync(q => ((QuizQuestion)q).CourseId == courseId, ct)).Count;
            var enrollments = (await _uow.Enrollments.GetAllAsync(e => ((Enrollment)e).CourseId == courseId, ct)).Cast<Enrollment>().ToList();
            var studentIds = enrollments.Select(e => e.UserId).Distinct().ToList();
            var answers = (await _uow.QuizAnswers.GetAllAsync(a => studentIds.Contains(((QuizAnswer)a).StudentId), ct)).Cast<QuizAnswer>().ToList();

            var results = new List<QuizStudentResultDto>();
            foreach (var studentId in studentIds)
            {
                var sAnswers = answers.Where(a => a.StudentId == studentId).ToList();
                var sAnswersInCourse = sAnswers.Where(a => ((QuizQuestion?)_uow.QuizQuestions.GetByIdAsync(a.QuizQuestionId).Result)!.CourseId == courseId).ToList();
                var correct = sAnswersInCourse.Count(a => a.IsCorrect);
                var incorrect = sAnswersInCourse.Count - correct;
                var percent = totalQuestions == 0 ? 0 : Math.Round((double)correct / Math.Max(1, totalQuestions) * 100, 2);
                results.Add(new QuizStudentResultDto { StudentId = studentId, FullName = string.Empty, Correct = correct, Incorrect = incorrect, Percent = percent });
            }

            return new QuizCourseResultsDto { CourseId = courseId, TotalQuestions = totalQuestions, Results = results };
        }
    }
}


