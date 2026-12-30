using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Warehouse.Api.Data;
using Warehouse.Api.Dtos;
using Warehouse.Api.Entities;

namespace Warehouse.Api.Tests.Infrastructure;

/// <summary>Chạy API thật trong bộ nhớ, trỏ vào CSDL test.</summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "Test-password-1";

    // Tên admin riêng cho mỗi lần chạy vì CSDL test giữ lại dữ liệu cũ
    public string AdminUsername { get; } = $"admin_{Unique()}";

    protected virtual int LoginPerMinute => 10_000;
    protected virtual int RegisterPerMinute => 10_000;

    public static string Unique() => Guid.NewGuid().ToString("N")[..10];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", TestDatabase.ConnectionString);
        builder.UseSetting("Jwt:Key", Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
        builder.UseSetting("Admin:Username", AdminUsername);
        builder.UseSetting("Admin:Password", Password);
        builder.UseSetting("RateLimit:LoginPerMinute", LoginPerMinute.ToString());
        builder.UseSetting("RateLimit:RegisterPerMinute", RegisterPerMinute.ToString());
        // Thêm controller chỉ dùng cho test để kiểm tra phân quyền
        builder.ConfigureTestServices(services =>
            services.AddControllers().AddApplicationPart(typeof(ApiFactory).Assembly));
    }

    async Task IAsyncLifetime.InitializeAsync() => await TestDatabase.MigrateAsync();

    async Task IAsyncLifetime.DisposeAsync() => await DisposeAsync();

    public async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public Task<User> CreateUserAsync(UserRole role = UserRole.Staff, bool active = true) =>
        WithDbAsync(async db =>
        {
            var user = new User
            {
                Username = $"u_{Unique()}",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password),
                FullName = "Người dùng test",
                Role = role,
                IsActive = active
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return user;
        });

    public Task<HttpResponseMessage> LoginAsync(string username, string password = Password) =>
        CreateClient().PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

    public async Task<HttpClient> CreateClientForAsync(string username)
    {
        var response = await LoginAsync(username);
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }
}

/// <summary>Dùng chung một API và chạy tuần tự để migration không bị tranh chấp.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
