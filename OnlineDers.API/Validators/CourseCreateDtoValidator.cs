using FluentValidation;
using OnlineDers.DTOs.Courses;

namespace OnlineDers.API.Validators
{
    public class CourseCreateDtoValidator : AbstractValidator<CourseCreateDto>
    {
        public CourseCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Category).MaximumLength(100);
        }
    }
}


