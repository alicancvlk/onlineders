using FluentValidation;
using OnlineDers.DTOs.Lessons;

namespace OnlineDers.API.Validators
{
    public class LessonCreateDtoValidator : AbstractValidator<LessonCreateDto>
    {
        public LessonCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ContentUrl).MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.ContentUrl));
            RuleFor(x => x.VideoUrl).MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.VideoUrl));
            RuleFor(x => x.OrderNo).GreaterThanOrEqualTo(1);
        }
    }
}


