using Epos.Models.DTO.Students;

namespace Epos.Interfaces
{
    public interface IStudentService
    {
        Task<IReadOnlyCollection<StudentDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<StudentDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<StudentDto> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken);
        Task<StudentDto> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken);
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
