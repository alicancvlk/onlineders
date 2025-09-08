using System;
using System.Collections.Generic;

namespace OnlineDers.Entities
{
    public class QuizQuestion : BaseEntity
    {
        public Guid CourseId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string CorrectOption { get; set; } = string.Empty; // A/B/C/D

        public Course Course { get; set; } = null!;
        public ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();
    }
}


