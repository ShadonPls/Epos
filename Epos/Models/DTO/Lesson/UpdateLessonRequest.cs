namespace Epos.Models.DTO.Lesson
{
    public record UpdateLessonRequest(
    DateTime Date,
    int? LessonNumber,
    int? DisciplineProgramId
);
}
