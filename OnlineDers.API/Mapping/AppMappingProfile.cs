using AutoMapper;
using OnlineDers.DTOs.Auth;
using OnlineDers.DTOs.Assignments;
using OnlineDers.DTOs.Submissions;
using OnlineDers.DTOs.Comments;
using OnlineDers.DTOs.Courses;
using OnlineDers.DTOs.Enrollments;
using OnlineDers.DTOs.Lessons;
using OnlineDers.DTOs.Quiz;
using OnlineDers.DTOs.Submissions;
using OnlineDers.Entities;

namespace OnlineDers.API.Mapping
{
    public class AppMappingProfile : Profile
    {
        public AppMappingProfile()
        {
            // User/Register/Auth
            CreateMap<RegisterRequestDto, User>()
                .ForMember(d => d.PasswordHash, opt => opt.Ignore());

            // Course
            CreateMap<CourseCreateDto, Course>();
            CreateMap<CourseUpdateDto, Course>();
            CreateMap<Course, CourseListItemDto>()
                .ForMember(d => d.InstructorId, o => o.MapFrom(s => s.InstructorId))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.CreatedAt));
            CreateMap<Course, CourseDetailDto>()
                .ForMember(d => d.InstructorId, o => o.MapFrom(s => s.InstructorId))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.CreatedAt))
                .ForMember(d => d.Lessons, o => o.MapFrom(s => s.Lessons));

            // Lesson
            CreateMap<LessonCreateDto, Lesson>();
            CreateMap<LessonUpdateDto, Lesson>();
            CreateMap<Lesson, LessonListItemDto>();
            CreateMap<Lesson, LessonDetailDto>();

            // Enrollment
            CreateMap<EnrollmentCreateDto, Enrollment>();

            // Assignment & Submission
            CreateMap<AssignmentCreateDto, Assignment>();
            CreateMap<AssignmentUpdateDto, Assignment>();
            CreateMap<SubmissionCreateDto, Submission>();

            // Quiz
            CreateMap<QuizQuestionCreateDto, QuizQuestion>();
            CreateMap<QuizAnswerCreateDto, QuizAnswer>();

            // Comment
            CreateMap<CourseCommentCreateDto, CourseComment>();

            // Assignment
            CreateMap<AssignmentCreateDto, Assignment>()
                .ForMember(d => d.DueDate, o => o.MapFrom(s => s.DueDateUtc));
            CreateMap<AssignmentUpdateDto, Assignment>()
                .ForMember(d => d.DueDate, o => o.MapFrom(s => s.DueDateUtc));
            CreateMap<Assignment, AssignmentListItemDto>()
                .ForMember(d => d.DueDateUtc, o => o.MapFrom(s => s.DueDate));
            CreateMap<Assignment, AssignmentDetailDto>()
                .ForMember(d => d.DueDateUtc, o => o.MapFrom(s => s.DueDate));

            // Submission
            CreateMap<Submission, SubmissionListItemDto>()
                .ForMember(d => d.SubmittedAtUtc, o => o.MapFrom(s => s.SubmittedAt))
                .ForMember(d => d.IsLate, o => o.MapFrom(s => s.Assignment != null && s.Assignment.DueDate.HasValue && s.SubmittedAt > s.Assignment.DueDate.Value));
            CreateMap<Submission, SubmissionDetailDto>()
                .ForMember(d => d.SubmittedAtUtc, o => o.MapFrom(s => s.SubmittedAt))
                .ForMember(d => d.IsLate, o => o.MapFrom(s => s.Assignment != null && s.Assignment.DueDate.HasValue && s.SubmittedAt > s.Assignment.DueDate.Value));
        }
    }
}


