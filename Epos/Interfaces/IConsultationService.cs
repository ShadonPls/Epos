using Epos.Models.DTO.Consultation;

namespace Epos.Interfaces
{
    public interface IConsultationService
    {
        Task<IReadOnlyCollection<ConsultationDto>> GetAllAsync(CancellationToken ct);
        Task<ConsultationDto> CreateAsync(CreateConsultationRequest request, CancellationToken ct);
        Task<ConsultationDto> UpdateAsync(int id, UpdateConsultationRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
