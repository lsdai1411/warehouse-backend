using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Dtos;
using Warehouse.Api.Entities;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

[Collection(ApiCollection.Name)]
public class RegisterTests(ApiFactory api)
{
    [Theory]
    [InlineData("", "Test-password-1", "x", "username")]
    [InlineData("ab", "Test-password-1", "x", "username")]
    [InlineData("co dau cach", "Test-password-1", "x", "username")]
    [InlineData("tên_có_dấu", "Test-password-1", "x", "username")]
    [InlineData("hop_le", "", "x", "password")]
    [InlineData("hop_le", "1234567", "x", "password")]
    [InlineData("hop_le", "Test-password-1", "   ", "fullName")]
    public async Task Du_lieu_sai_tra_400_dung_truong(string username, string password, string fullName, string field)
    {
        var response = await RegisterAsync(new RegisterRequest(username, password, fullName));
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = Assert.Single(body.GetProperty("errors").EnumerateObject());
        Assert.Equal(field, error.Name);
    }

    [Fact]
    public async Task Trung_ten_tra_409_ke_ca_khac_hoa_thuong()
    {
        var existing = await api.CreateUserAsync();

        foreach (var username in new[] { existing.Username, existing.Username.ToUpperInvariant() })
        {
            var response = await RegisterAsync(new RegisterRequest(username, ApiFactory.Password, "x"));
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.StartsWith("Tên đăng nhập đã tồn tại", body.GetProperty("detail").GetString());
        }
    }

    [Fact]
    public async Task Gui_trung_cung_luc_chi_tao_mot_tai_khoan()
    {
        var request = new RegisterRequest($"r_{ApiFactory.Unique()}", ApiFactory.Password, "x");

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => RegisterAsync(request)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(1, await api.WithDbAsync(db => db.Users.CountAsync(u => u.Username == request.Username)));
    }

    [Fact]
    public async Task Khong_tu_chon_duoc_vai_tro_va_trang_thai()
    {
        var username = $"r_{ApiFactory.Unique()}";

        var response = await api.CreateClient().PostAsJsonAsync("/api/auth/register", new
        {
            username,
            password = ApiFactory.Password,
            fullName = "  Người mới  ",
            role = "Admin",
            isActive = true
        });
        var saved = await api.WithDbAsync(db => db.Users.SingleAsync(u => u.Username == username));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(UserRole.Staff, saved.Role);
        Assert.False(saved.IsActive);
        Assert.Equal("Người mới", saved.FullName);
        Assert.NotEqual(ApiFactory.Password, saved.PasswordHash);
    }

    [Fact]
    public async Task Chua_kich_hoat_tra_403_chi_khi_dung_mat_khau()
    {
        var user = await api.CreateUserAsync(active: false);

        var right = await api.LoginAsync(user.Username);
        var wrong = await api.LoginAsync(user.Username, "sai-mat-khau");
        var body = await right.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Forbidden, right.StatusCode);
        Assert.Equal("Tài khoản chưa được kích hoạt.", body.GetProperty("detail").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
    }

    [Fact]
    public async Task Dang_ky_qua_nhieu_lan_tra_429()
    {
        await using var limited = new LimitedApiFactory();
        var client = limited.CreateClient();
        var responses = new List<HttpResponseMessage>();

        // Dữ liệu sai cũng bị tính lượt, và không tạo thêm tài khoản
        for (var i = 0; i < 3; i++)
            responses.Add(await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("", "", "")));

        Assert.Equal(HttpStatusCode.BadRequest, responses[1].StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, responses[2].StatusCode);
        Assert.NotNull(responses[2].Headers.RetryAfter);
    }

    private Task<HttpResponseMessage> RegisterAsync(RegisterRequest request) =>
        api.CreateClient().PostAsJsonAsync("/api/auth/register", request);

    private sealed class LimitedApiFactory : ApiFactory
    {
        protected override int RegisterPerMinute => 2;
    }
}
