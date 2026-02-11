using Epos.Models.DTO.Lesson;

namespace Epos.Interfaces
{
    public interface ILessonService
    {
        Task<IReadOnlyCollection<LessonDto>> GetAllAsync(CancellationToken ct);
        Task<LessonDto> CreateAsync(CreateLessonRequest request, CancellationToken ct);
        Task<LessonDto> UpdateAsync(int id, UpdateLessonRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
