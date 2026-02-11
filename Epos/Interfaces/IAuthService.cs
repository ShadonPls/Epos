using Epos.Models.DTO.User;

namespace Epos.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<LoginResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);
}
