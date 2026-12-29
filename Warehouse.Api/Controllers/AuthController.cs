using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Warehouse.Api.Auth;
using Warehouse.Api.Dtos;
using Warehouse.Api.Services;

namespace Warehouse.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting(AuthRateLimits.Register)]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest request)
    {
        var user = await auth.RegisterAsync(request);
        return user is null
            ? Problem("Tên đăng nhập đã tồn tại hoặc không được phép dùng.", statusCode: StatusCodes.Status409Conflict)
            : StatusCode(StatusCodes.Status201Created, user);
    }

    [HttpPost("login")]
    [EnableRateLimiting(AuthRateLimits.Login)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var (response, error) = await auth.LoginAsync(request);
        return error switch
        {
            LoginError.InvalidCredentials => Problem("Sai tên đăng nhập hoặc mật khẩu.",
                statusCode: StatusCodes.Status401Unauthorized),
            LoginError.Inactive => Problem("Tài khoản chưa được kích hoạt.",
                statusCode: StatusCodes.Status403Forbidden),
            _ => Ok(response)
        };
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        if (!int.TryParse(User.FindFirst("userId")?.Value, out var userId))
            return Unauthorized();

        var user = await auth.GetByIdAsync(userId);
        return user is null ? Unauthorized() : Ok(user);
    }
}
