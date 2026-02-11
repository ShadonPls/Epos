using Epos.Models.DTO.Teacher;

namespace Epos.Interfaces
{
    public interface ITeacherService
    {
        Task<IReadOnlyCollection<TeacherDto>> GetAllAsync(CancellationToken ct);
        Task<TeacherDto> CreateAsync(CreateTeacherRequest request, CancellationToken ct);
        Task<TeacherDto> UpdateAsync(int id, UpdateTeacherRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
