using Epos.Models.DTO.TeachingLoad;

namespace Epos.Interfaces
{
    public interface ITeachingLoadService
    {
        Task<IReadOnlyCollection<TeachingLoadDto>> GetAllAsync(CancellationToken ct);
        Task<TeachingLoadDto> CreateAsync(CreateTeachingLoadRequest request, CancellationToken ct);
        Task<TeachingLoadDto> UpdateAsync(int id, UpdateTeachingLoadRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
