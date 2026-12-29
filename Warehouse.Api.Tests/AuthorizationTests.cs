using System.Net;
using System.Net.Http.Headers;
using Warehouse.Api.Entities;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

[Collection(ApiCollection.Name)]
public class AuthorizationTests(ApiFactory api)
{
    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/test-only/signed-in")]
    [InlineData("/test-only/admin")]
    public async Task Khong_co_token_hoac_token_sai_tra_401(string path)
    {
        var client = api.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(path)).StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "khong.phai.token");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Chi_Admin_vao_duoc_endpoint_Admin()
    {
        var staff = await api.CreateClientForAsync((await api.CreateUserAsync()).Username);
        var admin = await api.CreateClientForAsync((await api.CreateUserAsync(UserRole.Admin)).Username);

        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync("/test-only/admin")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/test-only/admin")).StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/test-only/signed-in")]
    public async Task Tai_khoan_bi_khoa_thi_token_cu_bi_tu_choi(string path)
    {
        var user = await api.CreateUserAsync();
        var client = await api.CreateClientForAsync(user.Username);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);

        await UpdateUserAsync(user.Id, u => u.IsActive = false);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Doi_vai_tro_thi_token_cu_bi_tu_choi()
    {
        var user = await api.CreateUserAsync(UserRole.Admin);
        var client = await api.CreateClientForAsync(user.Username);

        await UpdateUserAsync(user.Id, u => u.Role = UserRole.Staff);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/test-only/admin")).StatusCode);
    }

    private Task<int> UpdateUserAsync(int id, Action<User> change) =>
        api.WithDbAsync(async db =>
        {
            change((await db.Users.FindAsync(id))!);
            return await db.SaveChangesAsync();
        });
}
