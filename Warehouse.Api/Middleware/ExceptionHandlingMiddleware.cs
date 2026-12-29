using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Warehouse.Api.Middleware;

/// <summary>Bắt mọi lỗi chưa xử lý và trả về ProblemDetails, không lộ chi tiết nội bộ.</summary>
public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IProblemDetailsService problemDetails)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (status, message) = ex switch
            {
                // 2601, 2627: vi phạm chỉ mục/khóa duy nhất
                DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
                    (StatusCodes.Status409Conflict, "Dữ liệu đã tồn tại."),
                _ => (StatusCodes.Status500InternalServerError, "Đã có lỗi xảy ra, vui lòng thử lại.")
            };

            logger.LogError(ex, "Lỗi khi xử lý {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.Clear();
            context.Response.StatusCode = status;
            await problemDetails.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = new ProblemDetails { Status = status, Detail = message }
            });
        }
    }
}
