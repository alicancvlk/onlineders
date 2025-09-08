namespace OnlineDers.DTOs.Enrollments
{
    public class EnrollmentListItemDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
        public int? ProgressPercent { get; set; }
    }

    public class EnrollResponseDto
    {
        public Guid EnrollmentId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }
    }
}


