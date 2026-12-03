using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ShopOnline.Ch06.Application.Auth;
using ShopOnline.Ch06.Domain.Entities;

namespace ShopOnline.Ch06.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request, CancellationToken ct) =>
        Ok(await auth.RegisterAsync(request, ct));

    [HttpPost("login")]
    [EnableRateLimiting("auth")]   // 10 lan/phut/IP - chong brute-force
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request, CancellationToken ct) =>
        Ok(await auth.LoginAsync(request, ct));

    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshRequest request, CancellationToken ct) =>
        Ok(await auth.RefreshAsync(request.RefreshToken, ct));

    /// <summary>Thong tin tai khoan hien tai - lay userId de dat hang/check-in.</summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var sub = User.FindFirstValue("sub") ?? string.Empty;
        return Ok(new
        {
            id = sub,
            email = User.FindFirstValue("email"),
            roles = User.Claims.Where(c => c.Type == "role").Select(c => c.Value).ToArray(),
            claims = User.Claims.Where(c => c.Type == Permissions.QrIssue)
                                .Select(c => new { type = c.Type, value = c.Value }).ToArray()
        });
    }
}
