using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Warehouse.Api.Auth;
using Warehouse.Api.Common;
using Warehouse.Api.Data;
using Warehouse.Api.Middleware;
using Warehouse.Api.OpenApi;
using Warehouse.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidationProblems.Create);
builder.Services.AddProblemDetails();

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddOpenApi(options => options.AddBearerAuth());
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwt = jwtSection.Get<JwtOptions>();
if (jwt?.Key is null || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("Thiếu Jwt:Key (tối thiểu 32 byte) trong user-secrets.");

builder.Services.Configure<JwtOptions>(jwtSection);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "userId",
            RoleClaimType = "role"
        };
        // Kiểm tra lại CSDL để khóa tài khoản và đổi vai trò có hiệu lực ngay
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
                if (!int.TryParse(context.Principal?.FindFirst("userId")?.Value, out var userId)
                    || !await auth.IsTokenValidAsync(userId, context.Principal.FindFirst("role")?.Value))
                {
                    context.Fail("Token không còn hiệu lực.");
                }
            }
        };
    });
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthRateLimits(builder.Configuration);

var app = builder.Build();

await AdminSeeder.SeedAsync(app.Services, app.Configuration);

app.UseMiddleware<ExceptionHandlingMiddleware>();
// Lỗi không có nội dung (401, 403, 404...) cũng trả ProblemDetails
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI: /swagger
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Warehouse API v1"));
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();
