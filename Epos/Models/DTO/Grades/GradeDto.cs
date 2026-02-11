namespace Epos.Models.DTO.Grades
{
    public record GradeDto(
    int Id,
    int StudentId,
    string StudentFullName,
    int Value
);
}
