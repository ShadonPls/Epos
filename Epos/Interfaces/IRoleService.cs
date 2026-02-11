using Epos.Models.DTO.Role;

namespace Epos.Interfaces
{
    public interface IRoleService
    {
        Task<IReadOnlyCollection<RoleDto>> GetAllAsync(CancellationToken ct);
    }
}
