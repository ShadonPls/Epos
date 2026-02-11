namespace Epos.Models.DTO.TeachingLoad
{
    public record TeachingLoadDto(
    int Id,
    int TeacherId,
    string TeacherFullName,
    int GroupId,
    string GroupName,
    int DisciplineId,
    string DisciplineName,
    int TotalHours
);
}
