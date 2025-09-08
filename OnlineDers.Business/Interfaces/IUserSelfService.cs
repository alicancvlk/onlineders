using OnlineDers.DTOs.Users;

namespace OnlineDers.Business.Interfaces
{
    public interface IUserSelfService
    {
        Task<UserDetailDto> GetMeAsync(Guid currentUserId, CancellationToken ct = default);
        Task UpdateMeAsync(Guid currentUserId, UserSelfUpdateDto dto, CancellationToken ct = default);
    }
}


