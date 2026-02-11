namespace Epos.Models.DTO.Grades
{
    public record CreateGradeRequest(
    int LessonId,
    int StudentId,
    int Value,
    string Type
);
}
