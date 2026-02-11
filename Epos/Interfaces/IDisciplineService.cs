using Epos.Models.DTO.Discipline;

namespace Epos.Interfaces
{
    public interface IDisciplineService
    {
        Task<IReadOnlyCollection<DisciplineDto>> GetAllAsync(CancellationToken ct);
        Task<DisciplineDto> CreateAsync(CreateDisciplineRequest request, CancellationToken ct);
        Task<DisciplineDto> UpdateAsync(int id, UpdateDisciplineRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
