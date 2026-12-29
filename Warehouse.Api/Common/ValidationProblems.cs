using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Warehouse.Api.Common;

/// <summary>Trả lỗi 400 bằng tiếng Việt, khóa của errors trùng tên trường JSON (camelCase).</summary>
public static class ValidationProblems
{
    public static IActionResult Create(ActionContext context)
    {
        var invalid = context.ModelState.Where(e => e.Value!.Errors.Count > 0).ToList();

        // Khóa rỗng hoặc bắt đầu bằng $ là lỗi đọc JSON: thông báo gốc bằng tiếng Anh nên bỏ
        var unreadable = invalid.Any(e => e.Key.Length == 0 || e.Key.StartsWith('$'));

        var errors = unreadable
            ? []
            : invalid.ToDictionary(
                e => JsonNamingPolicy.CamelCase.ConvertName(e.Key),
                e => e.Value!.Errors.Select(Message).ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Dữ liệu không hợp lệ",
            Detail = unreadable ? "Dữ liệu gửi lên không đúng định dạng." : "Vui lòng kiểm tra lại các trường."
        };
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    }

    private static string Message(ModelError error) =>
        string.IsNullOrEmpty(error.ErrorMessage) ? "Giá trị không hợp lệ." : error.ErrorMessage;
}
