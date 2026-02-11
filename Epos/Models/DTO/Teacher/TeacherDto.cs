namespace Epos.Models.DTO.Teacher
{
    public record TeacherDto(
    int Id,
    string LastName,
    string FirstName,
    string? MiddleName,
    string FullName,
    int UserId,
    string Login
);
}
