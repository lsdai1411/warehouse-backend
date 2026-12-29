using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;

namespace Warehouse.Api.Tests.Infrastructure;

/// <summary>
/// CSDL SQL Server dành riêng cho test. Lấy từ biến WAREHOUSE_TEST_CONNECTION; nếu không có
/// thì dùng SQL Server ở localhost:1433 với mật khẩu trong backend/.env.
/// Test không xóa CSDL; mỗi test tạo dữ liệu với tên ngẫu nhiên.
/// </summary>
public static class TestDatabase
{
    public static string ConnectionString { get; } = Resolve();

    public static async Task MigrateAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options;
        await using var db = new AppDbContext(options);
        await db.Database.MigrateAsync();
    }

    private static string Resolve()
    {
        var value = Environment.GetEnvironmentVariable("WAREHOUSE_TEST_CONNECTION")
            ?? "Server=localhost,1433;Database=WarehouseTest;User Id=sa;TrustServerCertificate=True;"
                + $"Password={PasswordFromEnvFile()}";

        // Chặn việc vô tình chạy test trên CSDL đang dùng
        var database = new SqlConnectionStringBuilder(value).InitialCatalog;
        if (!database.EndsWith("Test", StringComparison.Ordinal))
            throw new InvalidOperationException($"CSDL test phải có tên kết thúc bằng 'Test', đang là '{database}'.");

        return value;
    }

    private static string PasswordFromEnvFile()
    {
        const string key = "MSSQL_SA_PASSWORD=";
        var path = Path.Combine(SolutionDirectory.Path, ".env");
        var line = File.Exists(path) ? File.ReadLines(path).FirstOrDefault(l => l.StartsWith(key)) : null;
        return line?[key.Length..]
            ?? throw new InvalidOperationException("Đặt WAREHOUSE_TEST_CONNECTION hoặc tạo backend/.env.");
    }
}
