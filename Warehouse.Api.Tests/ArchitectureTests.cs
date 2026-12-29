using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

public partial class ArchitectureTests
{
    private static readonly string ControllersPath =
        Path.Combine(SolutionDirectory.Path, "Warehouse.Api", "Controllers");

    // Đọc mã nguồn để bắt cả trường hợp lấy DbContext trong thân hàm (RequestServices)
    [Fact]
    public void Controller_khong_dung_DbContext()
    {
        var files = Directory.GetFiles(ControllersPath, "*.cs", SearchOption.AllDirectories);
        Assert.NotEmpty(files);

        var violations = files.Where(f => DataAccess().IsMatch(File.ReadAllText(f))).Select(Path.GetFileName);

        Assert.Empty(violations);
    }

    // Bảo đảm không controller nào nằm ngoài thư mục được kiểm tra ở trên
    [Fact]
    public void Moi_controller_nam_trong_thu_muc_Controllers()
    {
        var controllers = typeof(Program).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ControllerBase)))
            .ToList();

        Assert.NotEmpty(controllers);
        Assert.All(controllers, t =>
        {
            Assert.StartsWith("Warehouse.Api.Controllers", t.Namespace);
            Assert.True(File.Exists(Path.Combine(ControllersPath, t.Name + ".cs")), $"Thiếu file {t.Name}.cs");
        });
    }

    [GeneratedRegex(@"DbContext|Warehouse\.Api\.Data|Microsoft\.EntityFrameworkCore")]
    private static partial Regex DataAccess();
}
