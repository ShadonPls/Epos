using BCrypt.Net;
using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Epos.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;

    public AuthService(AppDbContext dbContext, IOptions<JwtSettings> jwtSettings)
    {
        _dbContext = dbContext;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == request.Login, cancellationToken);

        if (user == null)
            throw new UnauthorizedAccessException("Неверный логин или пароль.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Неверный логин или пароль.");

        var token = GenerateJwtToken(user);

        return new LoginResponse(
            Token: token,
            RoleName: user.Role.Name
        );
    }

    public async Task<LoginResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var loginExists = await _dbContext.Users
            .AnyAsync(u => u.Login == request.Login, cancellationToken);

        if (loginExists)
            throw new InvalidOperationException($"Пользователь с логином '{request.Login}' уже существует.");

        var role = await _dbContext.Roles.FindAsync(new object?[] { request.RoleId }, cancellationToken);
        if (role == null)
            throw new ArgumentException($"Роль с ID {request.RoleId} не найдена.");

        // Хэшируем пароль
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Создаём пользователя
        var user = new User(request.Login, passwordHash, role);
        _dbContext.Users.Add(user);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var token = GenerateJwtToken(user);

        return new LoginResponse(
            Token: token,
            RoleName: role.Name
        );
    }

    private string GenerateJwtToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Login),
            new Claim(ClaimTypes.Role, user.Role.Name),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
