using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ShopOnline.Ch06.Application.Auth;
using ShopOnline.Ch06.Application.Qr;

namespace ShopOnline.Ch06.API.Controllers;

/// <summary>Tao QR (can policy) va check-in (can dang nhap + 5 buoc kiem tra).</summary>
[ApiController]
[Route("api/orders")]
public sealed class QrController(
    IQrTokenService qr,
    CheckInService checkIn) : ControllerBase
{
    [HttpPost("{id:guid}/generate-qr")]
    [Authorize(Policy = Policies.CanIssueQr)]
    [ProducesResponseType(typeof(QrPayload), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult Generate(Guid id) => Ok(qr.Generate(id));

    [HttpPost("{id:guid}/checkin")]
    [Authorize]
    [EnableRateLimiting("checkin")]  // 20 lan/phut/nguoi dung
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CheckIn(
        Guid id, [FromBody] CheckInRequest request, CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("Không đọc được định danh từ token.");
        var result = await checkIn.CheckInAsync(id, request.QrPayload, Guid.Parse(sub), ct);

        return Ok(new
        {
            orderId = result.OrderId,
            checkedInAt = result.CheckedInAt,
            method = result.Method
        });
    }
}

public sealed record CheckInRequest(string QrPayload);
