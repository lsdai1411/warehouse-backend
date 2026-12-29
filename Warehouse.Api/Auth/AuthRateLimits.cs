using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace Warehouse.Api.Auth;

/// <summary>Giới hạn số lần đăng nhập, đăng ký theo địa chỉ IP trong mỗi phút.</summary>
public static class AuthRateLimits
{
    public const string Login = "login";
    public const string Register = "register";

    public static IServiceCollection AddAuthRateLimits(this IServiceCollection services, IConfiguration config)
    {
        var loginLimit = config.GetValue("RateLimit:LoginPerMinute", 10);
        var registerLimit = config.GetValue("RateLimit:RegisterPerMinute", 5);

        return services.AddRateLimiter(options =>
        {
            options.AddPolicy(Login, context => PerIp(context, loginLimit));
            options.AddPolicy(Register, context => PerIp(context, registerLimit));
            options.OnRejected = async (context, _) =>
            {
                var http = context.HttpContext;
                http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

                await http.RequestServices.GetRequiredService<IProblemDetailsService>()
                    .WriteAsync(new ProblemDetailsContext
                    {
                        HttpContext = http,
                        ProblemDetails = new ProblemDetails
                        {
                            Status = StatusCodes.Status429TooManyRequests,
                            Detail = "Bạn thử quá nhiều lần. Vui lòng đợi một phút rồi thử lại."
                        }
                    });
            };
        });
    }

    private static RateLimitPartition<string> PerIp(HttpContext context, int permitLimit) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
}
