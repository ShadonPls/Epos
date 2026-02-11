namespace Epos.Models.DTO.User
{
    public record RegisterUserRequest(
        string Login,
        string Password,
        int RoleId
    );
}
