using System;

namespace OnlineDers.Entities
{
    public class Lesson : BaseEntity
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ContentUrl { get; set; }
        public string? VideoUrl { get; set; }
        public int? DurationSeconds { get; set; }
        public int OrderNo { get; set; }

        public Course Course { get; set; } = null!;
    }
}


