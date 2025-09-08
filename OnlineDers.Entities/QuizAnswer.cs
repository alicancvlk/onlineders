using System;

namespace OnlineDers.Entities
{
    public class QuizAnswer : BaseEntity
    {
        public Guid QuizQuestionId { get; set; }
        public Guid StudentId { get; set; }
        public string SelectedOption { get; set; } = string.Empty; // A/B/C/D
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        public QuizQuestion QuizQuestion { get; set; } = null!;
        public User Student { get; set; } = null!;
    }
}


