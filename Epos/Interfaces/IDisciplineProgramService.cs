using Epos.Models.DTO.DisciplineProgram;

namespace Epos.Interfaces
{
    public interface IDisciplineProgramService
    {
        Task<IReadOnlyCollection<DisciplineProgramDto>> GetAllAsync(CancellationToken ct);
        Task<DisciplineProgramDto> CreateAsync(CreateDisciplineProgramRequest request, CancellationToken ct);
        Task<DisciplineProgramDto> UpdateAsync(int id, UpdateDisciplineProgramRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
