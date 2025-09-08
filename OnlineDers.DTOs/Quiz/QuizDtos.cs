using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Quiz
{
    public class QuizQuestionCreateDto
    {
        public Guid CourseId { get; set; }
        [Required]
        [StringLength(500)]
        public string QuestionText { get; set; } = string.Empty;
        [Required, StringLength(300)]
        public string OptionA { get; set; } = string.Empty;
        [Required, StringLength(300)]
        public string OptionB { get; set; } = string.Empty;
        [Required, StringLength(300)]
        public string OptionC { get; set; } = string.Empty;
        [Required, StringLength(300)]
        public string OptionD { get; set; } = string.Empty;
        [Required]
        [RegularExpression("^[ABCD]$")]
        public string CorrectOption { get; set; } = string.Empty; // A/B/C/D
    }

    public class QuizQuestionUpdateDto
    {
        [StringLength(500)]
        public string? QuestionText { get; set; }
        [StringLength(300)]
        public string? OptionA { get; set; }
        [StringLength(300)]
        public string? OptionB { get; set; }
        [StringLength(300)]
        public string? OptionC { get; set; }
        [StringLength(300)]
        public string? OptionD { get; set; }
        [RegularExpression("^[ABCD]$")]
        public string? CorrectOption { get; set; }
    }

    public class QuizQuestionListItemDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
    }

    public class QuizQuestionDetailDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string? CorrectOption { get; set; }
    }

    public class QuizAnswerCreateDto
    {
        public Guid QuizQuestionId { get; set; }
        public Guid StudentId { get; set; }
        [Required]
        [RegularExpression("^[ABCD]$")]
        public string SelectedOption { get; set; } = string.Empty; // A/B/C/D
    }

    public class QuizAnswerDetailDto
    {
        public Guid Id { get; set; }
        public Guid QuizQuestionId { get; set; }
        public Guid StudentId { get; set; }
        public string SelectedOption { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAtUtc { get; set; }
    }

    public class QuizScoreDto
    {
        public Guid CourseId { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int CorrectCount { get; set; }
        public int IncorrectCount { get; set; }
        public double Percent { get; set; }
    }

    public class QuizCourseResultsDto
    {
        public Guid CourseId { get; set; }
        public int TotalQuestions { get; set; }
        public List<QuizStudentResultDto> Results { get; set; } = new();
    }

    public class QuizStudentResultDto
    {
        public Guid StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Correct { get; set; }
        public int Incorrect { get; set; }
        public double Percent { get; set; }
    }
}


