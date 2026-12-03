using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch06.Domain.Exceptions;

namespace ShopOnline.Ch06.API;

/// <summary>
/// IExceptionHandler (.NET 8+): exception tu Application di len middleware,
/// o day doi thanh ProblemDetails (RFC 9457). Controller khong can try/catch.
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Chưa xác thực"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Không đủ quyền"),
            NotFoundException => (StatusCodes.Status404NotFound, "Không tìm thấy tài nguyên"),
            ConflictException => (StatusCodes.Status409Conflict, "Xung đột dữ liệu"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Vi phạm quy tắc nghiệp vụ"),
            _ => (StatusCodes.Status500InternalServerError, "Lỗi hệ thống")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Lỗi chưa xử lý tại {Method} {Path}",
                http.Request.Method, http.Request.Path);
        else
            logger.LogWarning("{Title}: {Detail}", title, ex.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            // 500 khong lo chi tiet_internal ngoai Development
            Detail = status == StatusCodes.Status500InternalServerError && !env.IsDevelopment()
                ? "Đã xảy ra lỗi. Vui lòng thử lại sau."
                : ex.Message,
            Instance = http.Request.Path
        };
        problem.Extensions["traceId"] = http.TraceIdentifier;

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(
            problem, options: null, contentType: "application/problem+json", ct);
        return true; // da xu ly xong
    }
}
