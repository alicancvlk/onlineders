using Microsoft.EntityFrameworkCore;
using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Common.Results;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Users;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class UserAdminService : IUserAdminService
    {
        private readonly IUnitOfWork _uow;

        public UserAdminService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<UserListItemDto>> GetListAsync(string? q, string? role, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var usersQuery = _uow.Users.AsQueryable().Cast<User>().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                usersQuery = usersQuery.Where(u => (u.FullName != null && u.FullName.Contains(q)) || (u.Email != null && u.Email.Contains(q)));
            }
            if (isActive.HasValue)
            {
                usersQuery = usersQuery.Where(u => u.IsActive == isActive.Value);
            }

            // Filter by role if provided
            if (!string.IsNullOrWhiteSpace(role))
            {
                var roleEntities = await _uow.Roles.GetAllAsync(r => ((Role)r).Name == role, ct);
                var roleEntity = roleEntities.Cast<Role>().FirstOrDefault();
                if (roleEntity == null)
                {
                    // no users will match
                    return new PagedResult<UserListItemDto> { Items = Array.Empty<UserListItemDto>(), Page = page, PageSize = pageSize, Total = 0 };
                }
                var allowedUserIds = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).RoleId == roleEntity.Id, ct)).Cast<UserRole>().Select(ur => ur.UserId).ToHashSet();
                usersQuery = usersQuery.Where(u => allowedUserIds.Contains(u.Id));
            }

            var total = await usersQuery.CountAsync(ct);
            var users = await usersQuery
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // roles per user
            var userIds = users.Select(u => u.Id).ToList();
            var userRoles = (await _uow.UserRoles.GetAllAsync(ur => userIds.Contains(((UserRole)ur).UserId), ct)).Cast<UserRole>().ToList();
            var roleIds = userRoles.Select(ur => ur.RoleId).Distinct().ToList();
            var roles = (await _uow.Roles.GetAllAsync(r => roleIds.Contains(((Role)r).Id), ct)).Cast<Role>().ToDictionary(r => r.Id, r => r.Name);

            var items = users.Select(u => new UserListItemDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                IsActive = u.IsActive,
                Roles = userRoles.Where(ur => ur.UserId == u.Id).Select(ur => roles.TryGetValue(ur.RoleId, out var rn) ? rn : string.Empty).Where(n => !string.IsNullOrEmpty(n)).ToArray(),
                CreatedAt = u.CreatedAt
            });

            return new PagedResult<UserListItemDto> { Items = items, Total = total, Page = page, PageSize = pageSize };
        }

        public async Task<UserDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(id, ct) as User;
            if (u == null) throw new AppException("User not found", 404);
            var roles = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).UserId == id, ct)).Cast<UserRole>().ToList();
            var roleNames = (await _uow.Roles.GetAllAsync(r => roles.Select(x => x.RoleId).Contains(((Role)r).Id), ct)).Cast<Role>().Select(r => r.Name).ToArray();
            return new UserDetailDto { Id = u.Id, FullName = u.FullName, Email = u.Email, IsActive = u.IsActive, Roles = roleNames, CreatedAt = u.CreatedAt };
        }

        public async Task UpdateAsync(Guid id, UserUpdateDto dto, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(id, ct) as User;
            if (u == null) throw new AppException("User not found", 404);

            if (dto.Email != null && !string.Equals(dto.Email, u.Email, StringComparison.OrdinalIgnoreCase))
            {
                var exists = (await _uow.Users.GetAllAsync(x => ((User)x).Email == dto.Email, ct)).Any();
                if (exists) throw new AppException("Email already in use.", 409);
                u.Email = dto.Email;
            }
            if (dto.FullName != null) u.FullName = dto.FullName;
            if (dto.IsActive.HasValue) u.IsActive = dto.IsActive.Value;

            _uow.Users.Update(u);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task ResetPasswordAsync(Guid id, PasswordResetDto dto, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(id, ct) as User;
            if (u == null) throw new AppException("User not found", 404);
            u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            _uow.Users.Update(u);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task AssignRolesAsync(Guid id, AssignRolesDto dto, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(id, ct) as User;
            if (u == null) throw new AppException("User not found", 404);

            var current = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).UserId == id, ct)).Cast<UserRole>().ToList();
            var currentRoleIds = current.Select(cr => cr.RoleId).ToHashSet();
            var newRoleIds = dto.RoleIds.ToHashSet();

            // remove
            foreach (var rem in current.Where(cr => !newRoleIds.Contains(cr.RoleId)).ToList())
            {
                _uow.UserRoles.Delete(rem);
            }
            // add
            foreach (var addId in newRoleIds.Where(nr => !currentRoleIds.Contains(nr)))
            {
                await _uow.UserRoles.AddAsync(new UserRole { UserId = id, RoleId = addId }, ct);
            }
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var u = await _uow.Users.GetByIdAsync(id, ct) as User;
            if (u == null) throw new AppException("User not found", 404);
            _uow.Users.Delete(u);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


