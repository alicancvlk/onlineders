using System;
using System.Collections.Generic;

namespace OnlineDers.Entities
{
    public class Assignment : BaseEntity
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public int? MaxPoint { get; set; }

        public Course Course { get; set; } = null!;
        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}


