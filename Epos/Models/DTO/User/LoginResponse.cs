namespace Epos.Models.DTO.User
{
    public record LoginResponse(
        string Token,  // JWT или заглушка
        string RoleName
    );
}
