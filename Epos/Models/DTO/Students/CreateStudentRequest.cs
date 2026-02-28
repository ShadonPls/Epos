namespace Epos.Models.DTO.Students
{
    public record CreateStudentRequest(
    string LastName,
    string FirstName,
    string? MiddleName,
    int GroupId,
    int userId
);
}
