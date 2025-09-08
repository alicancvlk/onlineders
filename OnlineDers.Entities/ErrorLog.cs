using System;

namespace OnlineDers.Entities
{
    public class ErrorLog : BaseEntity
    {
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? Endpoint { get; set; }
        public string? Method { get; set; }
        public Guid? UserId { get; set; }
        public string? TraceId { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}


