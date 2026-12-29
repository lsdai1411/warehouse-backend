using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.Dtos;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3), RegularExpression("^[A-Za-z0-9._-]+$")] string Username,
    // BCrypt chỉ dùng 72 byte đầu của mật khẩu
    [Required, StringLength(72, MinimumLength = 8)] string Password,
    [Required, StringLength(100)] string FullName);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record LoginResponse(string Token, DateTime ExpiresAt, UserDto User);

public record UserDto(int Id, string Username, string FullName, string Role, bool IsActive);
