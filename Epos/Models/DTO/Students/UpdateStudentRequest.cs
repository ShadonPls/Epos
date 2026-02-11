namespace Epos.Models.DTO.Students
{
    public record UpdateStudentRequest(
        string LastName,
        string FirstName,
        string MiddleName,
        int? GroupId,
        DateTime? ExpulsionDate
    );
}
