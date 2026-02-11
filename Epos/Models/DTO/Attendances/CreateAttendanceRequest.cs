namespace Epos.Models.DTO.Attendances
{
    public record CreateAttendanceRequest(
    int LessonId,
    int StudentId,
    int MissedMinutes,
    string? ExcuseFilePath
);
}
