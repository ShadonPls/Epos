namespace Epos.Models.DTO.TeachingLoad
{
    public record CreateTeachingLoadRequest(
    int TeacherId,
    int GroupId,
    int DisciplineId,
    int LectureHours,
    int PracticeHours,
    int ConsultationHours,
    int CourseworkHours,
    int ExamHours
);
}
