using System;

namespace OnlineDers.Entities
{
    public class Enrollment : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public int? ProgressPercent { get; set; }

        public User User { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}


