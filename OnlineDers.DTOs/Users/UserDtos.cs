using System.ComponentModel.DataAnnotations;

namespace OnlineDers.DTOs.Users
{
    public class UserListItemDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class UserDetailDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class UserUpdateDto
    {
        public string? FullName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
    }

    public class UserSelfUpdateDto
    {
        public string? FullName { get; set; }
    }

    public class PasswordResetDto
    {
        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class AssignRolesDto
    {
        [MinLength(1)]
        public Guid[] RoleIds { get; set; } = Array.Empty<Guid>();
    }
}


