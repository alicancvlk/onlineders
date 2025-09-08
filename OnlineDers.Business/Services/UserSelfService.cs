using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Users;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class UserSelfService : IUserSelfService
    {
        private readonly IUnitOfWork _uow;

        public UserSelfService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<UserDetailDto> GetMeAsync(Guid currentUserId, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(currentUserId, ct) as User;
            if (u == null) throw new AppException("User not found", 404);
            var roleNames = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).UserId == currentUserId, ct)).Cast<UserRole>()
                .Join((await _uow.Roles.GetAllAsync(_ => true, ct)).Cast<Role>(), ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                .ToArray();
            return new UserDetailDto { Id = u.Id, FullName = u.FullName, Email = u.Email, IsActive = u.IsActive, Roles = roleNames, CreatedAt = u.CreatedAt };
        }

        public async Task UpdateMeAsync(Guid currentUserId, UserSelfUpdateDto dto, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(currentUserId, ct) as User;
            if (u == null) throw new AppException("User not found", 404);
            if (dto.FullName != null) u.FullName = dto.FullName;
            _uow.Users.Update(u);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


