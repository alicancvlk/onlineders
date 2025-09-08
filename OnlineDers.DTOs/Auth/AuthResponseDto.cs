namespace OnlineDers.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}


