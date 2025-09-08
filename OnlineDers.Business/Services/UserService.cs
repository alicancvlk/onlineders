using AutoMapper;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Results;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Users;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<UserResponseDto>> RegisterAsync(UserRegisterRequestDto request)
        {
            var existing = await _unitOfWork.Users.FindAsync(u => ((User)u).Email == request.Email);
            if (existing is User)
            {
                return Result<UserResponseDto>.Fail("Email already exists");
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var dto = new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email
            };
            return Result<UserResponseDto>.Ok(dto);
        }

        public async Task<Result<UserResponseDto>> GetByIdAsync(Guid id)
        {
            var entity = await _unitOfWork.Users.GetByIdAsync(id) as User;
            if (entity == null)
            {
                return Result<UserResponseDto>.Fail("User not found");
            }

            var dto = new UserResponseDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Email = entity.Email
            };
            return Result<UserResponseDto>.Ok(dto);
        }
    }
}


