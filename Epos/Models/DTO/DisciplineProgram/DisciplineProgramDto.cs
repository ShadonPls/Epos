namespace Epos.Models.DTO.DisciplineProgram
{
    public record DisciplineProgramDto(
    int Id,
    int DisciplineId,
    string DisciplineName,
    string Theme,
    string LessonType,
    int Hours
);
}
