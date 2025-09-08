namespace OnlineDers.DTOs.Comments
{
    public class CourseCommentListItemDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CourseRatingSummaryDto
    {
        public Guid CourseId { get; set; }
        public int Count { get; set; }
        public double Average { get; set; }
    }
}


