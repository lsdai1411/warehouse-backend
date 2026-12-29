using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Warehouse.Api.Common;

public static class PasswordRules
{
    public const int MinLength = 8;

    // BCrypt chỉ dùng 72 byte đầu, phần sau bị bỏ qua
    public const int MaxBytes = 72;

    public static bool IsTooLong(string password) => Encoding.UTF8.GetByteCount(password) > MaxBytes;
}

public sealed class MaxPasswordBytesAttribute : ValidationAttribute
{
    public MaxPasswordBytesAttribute()
        : base("Mật khẩu quá dài: tối đa 72 byte (khoảng 72 ký tự không dấu, ít hơn nếu có dấu).") { }

    public override bool IsValid(object? value) => value is not string s || !PasswordRules.IsTooLong(s);
}
