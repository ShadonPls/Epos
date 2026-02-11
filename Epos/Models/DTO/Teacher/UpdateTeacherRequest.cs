namespace Epos.Models.DTO.Teacher
{
    public record UpdateTeacherRequest(
    string LastName,
    string FirstName,
    string? MiddleName
);
}
