namespace Epos.Models.DTO.Grades
{
    public record UpdateAttendanceRequest(
    int MissedMinutes,
    string? ExcuseFilePath
);
}
