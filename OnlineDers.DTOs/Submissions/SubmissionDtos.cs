namespace OnlineDers.DTOs.Submissions
{
    public class SubmissionUpdateDto
    {
        public string? FileUrl { get; set; }
        public string? AnswerText { get; set; }
    }

    public class SubmissionListItemDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public DateTime SubmittedAtUtc { get; set; }
        public int? Score { get; set; }
        public bool IsLate { get; set; }
    }

    public class SubmissionDetailDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public string? FileUrl { get; set; }
        public string? AnswerText { get; set; }
        public DateTime SubmittedAtUtc { get; set; }
        public int? Score { get; set; }
        public bool IsLate { get; set; }
    }

    public class ScoreUpdateDto
    {
        public int Score { get; set; }
    }
}


