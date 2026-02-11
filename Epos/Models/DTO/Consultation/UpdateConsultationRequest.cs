namespace Epos.Models.DTO.Consultation
{
    public record UpdateConsultationRequest(
     DateTime Date,
     string? Description
 );
}
