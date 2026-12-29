using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI: /swagger
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Warehouse API v1"));
}

app.UseAuthorization();

app.MapControllers();

app.Run();
