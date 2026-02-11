namespace Epos.Models.DTO.Consultation
{
    public record ConsultationDto(
    int Id,
    int TeacherId,
    string TeacherFullName,
    int GroupId,
    string GroupName,
    DateTime Date,
    string? Description,
    int ResultsCount
);
}
