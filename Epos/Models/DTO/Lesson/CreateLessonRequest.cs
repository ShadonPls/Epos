namespace Epos.Models.DTO.Lesson
{
    public record CreateLessonRequest(
    int TeachingLoadId,
    DateTime Date,
    int? LessonNumber,
    int? DisciplineProgramId
);
}
