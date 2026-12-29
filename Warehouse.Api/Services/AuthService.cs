using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Warehouse.Api.Auth;
using Warehouse.Api.Common;
using Warehouse.Api.Data;
using Warehouse.Api.Dtos;
using Warehouse.Api.Entities;

namespace Warehouse.Api.Services;

public class AuthService(AppDbContext db, IOptions<JwtOptions> jwt, IConfiguration config) : IAuthService
{
    // Băm sẵn để tên không tồn tại cũng tốn thời gian kiểm tra như tên có thật
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());

    public async Task<UserDto?> RegisterAsync(RegisterRequest request)
    {
        if (AdminSeeder.IsReservedUsername(request.Username, config)
            || await db.Users.AnyAsync(u => u.Username == request.Username))
            return null;

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Role = UserRole.Staff,
            IsActive = false
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<(LoginResponse? Response, LoginError Error)> LoginAsync(LoginRequest request)
    {
        var user = await db.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Username == request.Username);

        var passwordMatches = BCrypt.Net.BCrypt.Verify(request.Password, user?.PasswordHash ?? DummyHash);
        if (user is null || !passwordMatches || PasswordRules.IsTooLong(request.Password))
            return (null, LoginError.InvalidCredentials);

        // Chỉ báo "chưa kích hoạt" sau khi mật khẩu đúng
        if (!user.IsActive)
            return (null, LoginError.Inactive);

        var expiresAt = DateTime.UtcNow.AddMinutes(jwt.Value.ExpiresMinutes);
        return (new LoginResponse(CreateToken(user, expiresAt), expiresAt, ToDto(user)), LoginError.None);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id);
        return user is { IsActive: true } ? ToDto(user) : null;
    }

    public async Task<bool> IsTokenValidAsync(int userId, string? role)
    {
        var user = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.Role, u.IsActive })
            .SingleOrDefaultAsync();

        return user is { IsActive: true } && user.Role.ToString() == role;
    }

    private string CreateToken(User user, DateTime expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key));
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Value.Issuer,
            Audience = jwt.Value.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(
            [
                new Claim("userId", user.Id.ToString()),
                new Claim("role", user.Role.ToString())
            ]),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
    }

    private static UserDto ToDto(User u) =>
        new(u.Id, u.Username, u.FullName, u.Role.ToString(), u.IsActive);
}
