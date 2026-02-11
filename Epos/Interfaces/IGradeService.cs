using Epos.Models.DTO.Grades;

namespace Epos.Interfaces
{
    public interface IGradeService
    {
        Task<IReadOnlyCollection<GradeDto>> GetByLessonAsync(int lessonId, CancellationToken ct);
        Task<GradeDto> CreateAsync(CreateGradeRequest request, CancellationToken ct);
        Task<GradeDto> UpdateAsync(int id, UpdateGradeRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
