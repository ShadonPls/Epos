using System.ComponentModel.DataAnnotations;

namespace Epos.Models.DTO.Groups
{
    public record UpdateGroupRequest(
        string Name
    );
}
