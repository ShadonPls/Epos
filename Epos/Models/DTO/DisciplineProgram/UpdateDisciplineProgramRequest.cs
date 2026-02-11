namespace Epos.Models.DTO.DisciplineProgram
{
    public record UpdateDisciplineProgramRequest(
    string Theme,
    string LessonType,
    int Hours
);
}
