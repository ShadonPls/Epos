namespace Epos.Models.DTO.Lesson
{
    public record LessonDto(
    int Id,
    int TeachingLoadId,
    string DisciplineName,
    string GroupName,
    DateTime Date,
    int? LessonNumber,
    int GradesCount,
    int AttendancesCount
);
}
