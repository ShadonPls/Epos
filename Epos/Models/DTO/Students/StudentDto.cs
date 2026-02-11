namespace Epos.Models.DTO.Students
{
    public record StudentDto(
        int id,
        string FullName,
        int GroupId,
        string GroupName,
        DateTime? ExpulsionDate
        );
}
