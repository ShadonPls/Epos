using System.ComponentModel.DataAnnotations;

namespace Epos.Models.DTO.Groups
{
    public record CreateGroupRequest(
        string Name
    );
}
