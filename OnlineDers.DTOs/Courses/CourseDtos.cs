using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Courses
{
    public class CourseCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }
        public bool IsPublished { get; set; }
    }

    public class CourseUpdateDto
    {
        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }
        public bool? IsPublished { get; set; }
    }

    public class CourseListItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Category { get; set; }
        public bool IsPublished { get; set; }
        public Guid InstructorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CourseDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public Guid InstructorId { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Lessons.LessonListItemDto>? Lessons { get; set; }
    }
}


