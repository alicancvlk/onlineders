using FluentValidation;
using OnlineDers.DTOs.Comments;

namespace OnlineDers.API.Validators
{
    public class CourseCommentCreateDtoValidator : AbstractValidator<CourseCommentCreateDto>
    {
        public CourseCommentCreateDtoValidator()
        {
            RuleFor(x => x.CourseId).NotEmpty();
            RuleFor(x => x.StudentId).NotEmpty();
            RuleFor(x => x.Rating).InclusiveBetween(1, 5);
            RuleFor(x => x.CommentText).NotEmpty().MaximumLength(1000);
        }
    }
}


