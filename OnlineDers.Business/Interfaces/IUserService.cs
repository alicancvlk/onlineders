using OnlineDers.Common.Results;
using OnlineDers.DTOs.Users;

namespace OnlineDers.Business.Interfaces
{
    public interface IUserService
    {
        Task<Result<UserResponseDto>> RegisterAsync(UserRegisterRequestDto request);
        Task<Result<UserResponseDto>> GetByIdAsync(Guid id);
    }
}


