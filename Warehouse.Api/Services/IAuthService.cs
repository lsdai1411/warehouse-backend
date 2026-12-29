using Warehouse.Api.Dtos;

namespace Warehouse.Api.Services;

public enum LoginError { None, InvalidCredentials, Inactive }

public interface IAuthService
{
    /// <summary>Trả về null nếu tên đăng nhập đã tồn tại hoặc dành riêng.</summary>
    Task<UserDto?> RegisterAsync(RegisterRequest request);
    Task<(LoginResponse? Response, LoginError Error)> LoginAsync(LoginRequest request);
    Task<UserDto?> GetByIdAsync(int id);
    /// <summary>Token còn hiệu lực khi tài khoản đang hoạt động và vai trò chưa đổi.</summary>
    Task<bool> IsTokenValidAsync(int userId, string? role);
}
