using Warehouse.Api.Dtos;

namespace Warehouse.Api.Services;

public enum LoginError { None, InvalidCredentials, Inactive }

public interface IAuthService
{
    /// <summary>Trả về null nếu tên đăng nhập đã tồn tại.</summary>
    Task<UserDto?> RegisterAsync(RegisterRequest request);
    Task<(LoginResponse? Response, LoginError Error)> LoginAsync(LoginRequest request);
    Task<UserDto?> GetByIdAsync(int id);
}
