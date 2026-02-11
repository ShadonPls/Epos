using Epos.Models.DTO.Groups;

namespace Epos.Interfaces
{
    public interface IGroupService
    {
        Task<IReadOnlyCollection<GroupDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<GroupDto> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken);
        Task<GroupDto> UpdateAsync(int id, UpdateGroupRequest request, CancellationToken cancellationToken);
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
