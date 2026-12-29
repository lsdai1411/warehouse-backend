using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Common;
using Warehouse.Api.Entities;

namespace Warehouse.Api.Data;

public static class AdminSeeder
{
    private const string DefaultUsername = "admin";

    /// <summary>Tên dành riêng cho quản trị, không cho đăng ký công khai.</summary>
    public static bool IsReservedUsername(string username, IConfiguration config) =>
        username.Equals(DefaultUsername, StringComparison.OrdinalIgnoreCase)
        || username.Equals(Username(config), StringComparison.OrdinalIgnoreCase);

    private static string Username(IConfiguration config) => config["Admin:Username"] ?? DefaultUsername;

    /// <summary>Tạo tài khoản admin nếu chưa có. Mật khẩu lấy từ Admin:Password (user-secrets).</summary>
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeeder))
                .LogWarning("Thiếu Admin:Password trong user-secrets: tài khoản admin sẽ không được tạo nếu chưa có.");
            return;
        }

        if (PasswordRules.IsTooLong(password))
        {
            services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeeder))
                .LogWarning("Admin:Password dài hơn 72 byte nên tài khoản admin không được tạo.");
            return;
        }

        var username = Username(config);
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Users.AnyAsync(u => u.Username == username)) return;

        db.Users.Add(new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FullName = "Quản trị viên",
            Role = UserRole.Admin,
            IsActive = true
        });
        await db.SaveChangesAsync();
    }
}
