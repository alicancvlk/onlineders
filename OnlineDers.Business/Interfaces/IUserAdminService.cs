using OnlineDers.Common.Results;
using OnlineDers.DTOs.Users;

namespace OnlineDers.Business.Interfaces
{
    public interface IUserAdminService
    {
        Task<PagedResult<UserListItemDto>> GetListAsync(string? q, string? role, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default);
        Task<UserDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task UpdateAsync(Guid id, UserUpdateDto dto, CancellationToken ct = default);
        Task ResetPasswordAsync(Guid id, PasswordResetDto dto, CancellationToken ct = default);
        Task AssignRolesAsync(Guid id, AssignRolesDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}


