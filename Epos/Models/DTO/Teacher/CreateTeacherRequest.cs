namespace Epos.Models.DTO.Teacher
{
    public record CreateTeacherRequest(
    string LastName,
    string FirstName,
    string? MiddleName,
    int UserId
);
}
