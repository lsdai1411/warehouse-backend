using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Warehouse.Api.Dtos;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

[Collection(ApiCollection.Name)]
public class LoginTests(ApiFactory api)
{
    [Fact]
    public async Task Admin_dang_nhap_duoc_va_goi_duoc_me()
    {
        var client = await api.CreateClientForAsync(api.AdminUsername);

        var me = await client.GetFromJsonAsync<UserDto>("/api/auth/me");

        Assert.Equal("Admin", me!.Role);
    }

    [Fact]
    public async Task Sai_mat_khau_hoac_khong_co_tai_khoan_tra_401()
    {
        var user = await api.CreateUserAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, (await api.LoginAsync(user.Username, "sai-mat-khau")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.LoginAsync($"x_{ApiFactory.Unique()}")).StatusCode);
    }

    [Fact]
    public async Task Dang_ky_tao_Staff_chua_kich_hoat_va_chua_dang_nhap_duoc()
    {
        var username = $"r_{ApiFactory.Unique()}";

        var response = await api.CreateClient().PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(username, ApiFactory.Password, "Người mới"));
        var user = await response.Content.ReadFromJsonAsync<UserDto>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Staff", user!.Role);
        Assert.False(user.IsActive);
        Assert.Equal(HttpStatusCode.Forbidden, (await api.LoginAsync(username)).StatusCode);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("ADMIN")]
    public async Task Khong_dang_ky_duoc_ten_danh_rieng(string username)
    {
        var response = await api.CreateClient().PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(username, ApiFactory.Password, "x"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Mat_khau_qua_72_byte_bi_tra_400_bang_tieng_Viet()
    {
        var response = await api.CreateClient().PostAsJsonAsync("/api/auth/register",
            new RegisterRequest($"r_{ApiFactory.Unique()}", new string('ệ', 25), "x"));
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.StartsWith("Mật khẩu quá dài", body.GetProperty("errors").GetProperty("password")[0].GetString());
    }

    [Fact]
    public async Task Dang_nhap_qua_nhieu_lan_tra_429()
    {
        await using var limited = new LimitedApiFactory();
        var statuses = new List<HttpStatusCode>();

        for (var i = 0; i < 4; i++)
            statuses.Add((await limited.LoginAsync("khong_ton_tai", "sai-mat-khau")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[^1]);
        Assert.Equal(3, statuses.Count(s => s == HttpStatusCode.Unauthorized));
    }

    private sealed class LimitedApiFactory : ApiFactory
    {
        protected override int LoginPerMinute => 3;
    }
}
