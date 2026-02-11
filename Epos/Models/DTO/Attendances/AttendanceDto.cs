namespace Epos.Models.DTO.Attendances
{
    public record AttendanceDto(
    int Id,
    int StudentId,
    string StudentFullName,
    int MissedMinutes,
    string? ExcuseFilePath
);
}
