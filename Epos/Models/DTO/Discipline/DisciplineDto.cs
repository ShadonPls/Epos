namespace Epos.Models.DTO.Discipline
{
    public record DisciplineDto(
    int Id,
    string Name,
    int ProgramsCount,
    int TeachingLoadsCount
);
}
