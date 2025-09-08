using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Assignments
{
    public class AssignmentCreateDto
    {
        public Guid CourseId { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(2000)]
        public string? Description { get; set; }
        public DateTime? DueDateUtc { get; set; }
        [Range(1, 1000)]
        public int? MaxPoint { get; set; }
    }

    public class AssignmentUpdateDto
    {
        [StringLength(200)]
        public string? Title { get; set; }
        [StringLength(2000)]
        public string? Description { get; set; }
        public DateTime? DueDateUtc { get; set; }
        [Range(1, 1000)]
        public int? MaxPoint { get; set; }
    }

    public class AssignmentListItemDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? DueDateUtc { get; set; }
        public int? MaxPoint { get; set; }
    }

    public class AssignmentDetailDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDateUtc { get; set; }
        public int? MaxPoint { get; set; }
    }
}


