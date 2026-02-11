namespace Epos.Models.DTO.DisciplineProgram
{
    public record CreateDisciplineProgramRequest(
    int DisciplineId,
    string Theme,
    string LessonType,
    int Hours
);
}
