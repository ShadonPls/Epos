namespace Epos.Models.DTO.Groups
{
    public record GroupDto(
        int Id,
        string Name,
        int StudentsCount,
        int TeachingLoadsCount
    );
}
