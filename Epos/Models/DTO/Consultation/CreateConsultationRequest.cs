namespace Epos.Models.DTO.Consultation
{
    public record CreateConsultationRequest(
    int TeacherId,
    int GroupId,
    DateTime Date,
    string? Description
);
}
