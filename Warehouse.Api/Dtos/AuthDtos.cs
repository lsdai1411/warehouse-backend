using System.ComponentModel.DataAnnotations;
using Warehouse.Api.Common;

namespace Warehouse.Api.Dtos;

public record RegisterRequest(
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập dài từ 3 đến 50 ký tự.")]
    [RegularExpression("^[A-Za-z0-9._-]+$", ErrorMessage = "Tên đăng nhập chỉ gồm chữ không dấu, số và . _ -")]
    string Username,

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [MinLength(PasswordRules.MinLength, ErrorMessage = "Mật khẩu cần ít nhất 8 ký tự.")]
    [MaxPasswordBytes]
    string Password,

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    string FullName);

public record LoginRequest(
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")] string Username,
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")] string Password);

public record LoginResponse(string Token, DateTime ExpiresAt, UserDto User);

public record UserDto(int Id, string Username, string FullName, string Role, bool IsActive);
