using ShopOnline.Ch06.Domain.Entities;

namespace ShopOnline.Ch06.Application.Auth;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "ShopOnline";
    public string Audience { get; set; } = "ShopOnlineClients";
    public int AccessTokenMinutes { get; set; } = 60;
}

public sealed class QrSettings
{
    public const string SectionName = "QrSettings";
    public string Secret { get; set; } = string.Empty;
    public int LifetimeMinutes { get; set; } = 15;
}

/// <summary>Abstraction cho dong ho - de test het han QR/không can sleep.</summary>
public interface IClock
{
    DateTimeOffset GetUtcNow();
}

public interface ITokenService
{
    string CreateAccessToken(
        AppUser user, IReadOnlyList<string> roles, IReadOnlyList<System.Security.Claims.Claim> claims);
}

public enum QrValidation { Valid, Invalid, Expired }

public sealed record QrPayload(string Token, DateTimeOffset ExpiresAt);

public interface IQrTokenService
{
    QrPayload Generate(Guid orderId);
    QrValidation Validate(string payload, out Guid orderId);
}

public interface IRefreshTokenStore
{
    Task<RefreshToken?> FindByHashAsync(string hash, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default);
    Task SaveAsync(CancellationToken ct = default);
}

// Request / response DTO — khong de entity ra ngoài
public sealed record RegisterRequest(
    string FullName, string Email, string Password, bool IsOrganizer = false);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
public sealed record TokenResponse(
    string AccessToken, string RefreshToken, int ExpiresIn, string TokenType = "Bearer");
