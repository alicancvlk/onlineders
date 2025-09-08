using OnlineDers.Business.Interfaces;
using OnlineDers.Common.Exceptions;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Roles;
using OnlineDers.Entities;

namespace OnlineDers.Business.Services
{
    public class RoleService : IRoleService
    {
        private static readonly HashSet<string> ReservedRoleNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin", "Eğitmen", "Öğrenci"
        };

        private readonly IUnitOfWork _uow;

        public RoleService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<RoleListItemDto>> GetAllAsync(CancellationToken ct = default)
        {
            var roles = (await _uow.Roles.GetAllAsync(_ => true, ct)).Cast<Role>().OrderBy(r => r.Name).ToList();
            return roles.Select(r => new RoleListItemDto { Id = r.Id, Name = r.Name }).ToList();
        }

        public async Task<RoleDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var role = await _uow.Roles.GetByIdAsync(id, ct) as Role;
            if (role == null) throw new AppException("Role not found", 404);
            return new RoleDetailDto { Id = role.Id, Name = role.Name };
        }

        public async Task<Guid> CreateAsync(RoleCreateDto dto, CancellationToken ct = default)
        {
            if (ReservedRoleNames.Contains(dto.Name)) throw new AppException("Reserved role cannot be created.", 409);
            var exists = (await _uow.Roles.GetAllAsync(r => ((Role)r).Name == dto.Name, ct)).Any();
            if (exists) throw new AppException("Role name already exists.", 409);
            var entity = new Role { Name = dto.Name };
            await _uow.Roles.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, RoleUpdateDto dto, CancellationToken ct = default)
        {
            var role = await _uow.Roles.GetByIdAsync(id, ct) as Role;
            if (role == null) throw new AppException("Role not found", 404);
            if (ReservedRoleNames.Contains(role.Name) || ReservedRoleNames.Contains(dto.Name))
                throw new AppException("Reserved role cannot be modified.", 409);
            var duplicate = (await _uow.Roles.GetAllAsync(r => ((Role)r).Name == dto.Name && ((Role)r).Id != id, ct)).Any();
            if (duplicate) throw new AppException("Role name already exists.", 409);
            role.Name = dto.Name;
            _uow.Roles.Update(role);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var role = await _uow.Roles.GetByIdAsync(id, ct) as Role;
            if (role == null) throw new AppException("Role not found", 404);
            if (ReservedRoleNames.Contains(role.Name)) throw new AppException("Reserved role cannot be deleted.", 409);
            var inUse = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).RoleId == id, ct)).Any();
            if (inUse) throw new AppException("Role is in use.", 409);
            _uow.Roles.Delete(role);
            await _uow.SaveChangesAsync(ct);
        }
    }
}


