using FluentValidation;
using OnlineDers.DTOs.Quiz;

namespace OnlineDers.API.Validators
{
    public class QuizQuestionCreateDtoValidator : AbstractValidator<QuizQuestionCreateDto>
    {
        public QuizQuestionCreateDtoValidator()
        {
            RuleFor(x => x.CourseId).NotEmpty();
            RuleFor(x => x.QuestionText).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.OptionA).NotEmpty().MaximumLength(300);
            RuleFor(x => x.OptionB).NotEmpty().MaximumLength(300);
            RuleFor(x => x.OptionC).NotEmpty().MaximumLength(300);
            RuleFor(x => x.OptionD).NotEmpty().MaximumLength(300);
            RuleFor(x => x.CorrectOption).NotEmpty().Matches("^[ABCD]$");
        }
    }
}


