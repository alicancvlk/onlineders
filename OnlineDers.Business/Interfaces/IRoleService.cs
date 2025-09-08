using OnlineDers.DTOs.Roles;

namespace OnlineDers.Business.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleListItemDto>> GetAllAsync(CancellationToken ct = default);
        Task<RoleDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Guid> CreateAsync(RoleCreateDto dto, CancellationToken ct = default);
        Task UpdateAsync(Guid id, RoleUpdateDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}


