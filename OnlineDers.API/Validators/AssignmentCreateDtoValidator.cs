using FluentValidation;
using OnlineDers.DTOs.Assignments;

namespace OnlineDers.API.Validators
{
    public class AssignmentCreateDtoValidator : AbstractValidator<AssignmentCreateDto>
    {
        public AssignmentCreateDtoValidator()
        {
            RuleFor(x => x.CourseId).NotEmpty();
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        }
    }
}


