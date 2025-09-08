using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Submissions
{
    public class SubmissionCreateDto
    {
        [StringLength(1000)]
        public string? FileUrl { get; set; }
        [StringLength(4000)]
        public string? AnswerText { get; set; }
    }
}


