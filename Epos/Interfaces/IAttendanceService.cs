using Epos.Models.DTO.Attendances;
using Epos.Models.DTO.Grades;

namespace Epos.Interfaces
{
    public interface IAttendanceService
    {
        Task<IReadOnlyCollection<AttendanceDto>> GetByLessonAsync(int lessonId, CancellationToken ct);
        Task<AttendanceDto> CreateAsync(CreateAttendanceRequest request, CancellationToken ct);
        Task<AttendanceDto> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
