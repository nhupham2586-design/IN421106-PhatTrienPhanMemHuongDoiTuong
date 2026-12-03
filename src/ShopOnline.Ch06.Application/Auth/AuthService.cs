using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Domain.Exceptions;

namespace ShopOnline.Ch06.Application.Auth;

/// <summary>
/// Dang ky / dang nhap / lam moi token (slide 5.2).
/// Sai email hay sai mat khau deu tra CUNG mot loi -> khong lo email ton tai.
/// </summary>
public sealed class AuthService(
    UserManager<AppUser> users,
    ITokenService tokenService,
    IRefreshTokenStore refreshTokens,
    IClock clock,
    IOptions<JwtSettings> jwt)
{
    public async Task<TokenResponse> RegisterAsync(
        RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            DisplayName = request.FullName.Trim()
        };

        // Identity kiem tra do manh mat khau va dam bao khong trung email
        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new BusinessRuleException(
                string.Join("; ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, Roles.Member);
        if (request.IsOrganizer)
            await users.AddClaimAsync(user, new Claim(Permissions.QrIssue, "true"));

        return await IssueAsync(user, ct);
    }

    public async Task<TokenResponse> LoginAsync(
        LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await users.FindByEmailAsync(email);

        // CUNG mot thong bao cho ca 2 truong hop -> chong user enumeration
        if (user is null || !await users.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");

        return await IssueAsync(user, ct);
    }

    public async Task<TokenResponse> RefreshAsync(
        string token, CancellationToken ct = default)
    {
        var stored = await refreshTokens.FindByHashAsync(RefreshToken.Hash(token), ct)
            ?? throw new UnauthorizedAccessException("Refresh token không hợp lệ.");

        var now = clock.GetUtcNow();
        if (stored.IsRevoked)
        {
            // Token cu bi dung lai = co the da bi dan cap: thu hieu ca phien (rotation)
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, now, ct);
            await refreshTokens.SaveAsync(ct);
            throw new UnauthorizedAccessException(
                "Refresh token bị dùng lại; đã thu hồi toàn bộ phiên.");
        }
        if (stored.IsExpired(now))
            throw new UnauthorizedAccessException("Refresh token đã hết hạn.");

        stored.Revoke(now);   // dung 1 lan: token cu chet ngay
        var user = await users.FindByIdAsync(stored.UserId.ToString())
            ?? throw new UnauthorizedAccessException("Người dùng không tồn tại.");

        var response = await IssueAsync(user, ct);
        await refreshTokens.SaveAsync(ct);
        return response;
    }

    private async Task<TokenResponse> IssueAsync(AppUser user, CancellationToken ct)
    {
        var roles = await users.GetRolesAsync(user);
        var claims = await users.GetClaimsAsync(user);
        var accessToken = tokenService.CreateAccessToken(
            user,
            roles.ToList().AsReadOnly(),
            claims.ToList().AsReadOnly());

        var plain = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var now = clock.GetUtcNow();
        await refreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = RefreshToken.Hash(plain),
            IssuedAt = now,
            ExpiresAt = now.AddDays(7)
        });
        await refreshTokens.SaveAsync(ct);

        return new TokenResponse(
            accessToken, plain, jwt.Value.AccessTokenMinutes * 60);
    }
}
