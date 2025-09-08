using System;

namespace OnlineDers.Entities
{
    public class Submission : BaseEntity
    {
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public string? FileUrl { get; set; }
        public string? AnswerText { get; set; }
        public int? Score { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public Assignment Assignment { get; set; } = null!;
        public User Student { get; set; } = null!;
    }
}


