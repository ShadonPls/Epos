namespace Epos.Models.DTO.TeachingLoad
{
    public record UpdateTeachingLoadRequest(
    int LectureHours,
    int PracticeHours,
    int ConsultationHours,
    int CourseworkHours,
    int ExamHours
);
}
