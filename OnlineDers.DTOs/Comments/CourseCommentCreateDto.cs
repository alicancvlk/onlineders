using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Comments
{
    public class CourseCommentCreateDto
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        [Range(1,5)]
        public int Rating { get; set; }
        [Required]
        [StringLength(1000)]
        public string CommentText { get; set; } = string.Empty;
    }
}


