using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Entities;

namespace Warehouse.Api.Data;

public static class AdminSeeder
{
    /// <summary>Tạo tài khoản admin nếu chưa có. Mật khẩu lấy từ Admin:Password (user-secrets).</summary>
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(password)) return;

        var username = config["Admin:Username"] ?? "admin";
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
