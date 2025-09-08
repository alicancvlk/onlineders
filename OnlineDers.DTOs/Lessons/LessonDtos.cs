using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Lessons
{
    public class LessonCreateDto
    {
        public Guid CourseId { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? ContentUrl { get; set; }
        [StringLength(1000)]
        public string? VideoUrl { get; set; }
        public int? DurationSeconds { get; set; }
        [Range(1, int.MaxValue)]
        public int OrderNo { get; set; }
    }

    public class LessonUpdateDto
    {
        [StringLength(200)]
        public string? Title { get; set; }
        [StringLength(1000)]
        public string? ContentUrl { get; set; }
        [StringLength(1000)]
        public string? VideoUrl { get; set; }
        public int? DurationSeconds { get; set; }
        [Range(1, int.MaxValue)]
        public int? OrderNo { get; set; }
    }

    public class LessonListItemDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ContentUrl { get; set; }
        public string? VideoUrl { get; set; }
        public int? DurationSeconds { get; set; }
        public int OrderNo { get; set; }
    }

    public class LessonDetailDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ContentUrl { get; set; }
        public string? VideoUrl { get; set; }
        public int OrderNo { get; set; }
        public int? DurationSeconds { get; set; }
    }
}


