using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using ShopOnline.Ch05.Application.Auth;
using ShopOnline.Ch05.Domain.Entities;
using ShopOnline.Ch05.Infrastructure.Security;

namespace ShopOnline.Ch05.Tests;

public sealed class FakeClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset Now { get; set; } = now;
    public DateTimeOffset GetUtcNow() => Now;
}

public class Argon2Tests
{
    private readonly Argon2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_ProducesSaltAndHashAndVerifiesCorrectPassword()
    {
        var stored = _hasher.Hash("MatKhau@123");

        Assert.Contains(':', stored);                 // base64(salt):base64(hash)
        Assert.True(_hasher.Verify("MatKhau@123", stored));
        Assert.False(_hasher.Verify("sai", stored));
    }

    [Fact]
    public void Hash_WithSamePassword_UsesRandomSaltSoHashesDiffer()
    {
        Assert.NotEqual(_hasher.Hash("abc123"), _hasher.Hash("abc123"));
    }

    [Fact]
    public void Verify_WithMalformedHash_ReturnsFalse()
    {
        Assert.False(_hasher.Verify("abc", "khong-dung-dinh-dang"));
    }
}

public class JwtTokenServiceTests
{
    [Fact]
    public void CreateAccessToken_ContainsSubRoleAndPermissionClaims()
    {
        var settings = Options.Create(new JwtSettings
        {
            Secret = "dev-test-secret-phai-dai-it-nhat-32-byte",
            Issuer = "ShopOnline",
            Audience = "ShopOnlineClients",
            AccessTokenMinutes = 60
        });
        var service = new JwtTokenService(settings, new FakeClock(DateTimeOffset.UtcNow));
        var user = new AppUser { Id = Guid.NewGuid(), Email = "a@shop.local" };

        var token = service.CreateAccessToken(
            user,
            new[] { Roles.Member },
            new[] { new Claim(Permissions.QrIssue, "true") });

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal(user.Id.ToString(), parsed.Subject);
        Assert.Contains(parsed.Claims, c => c.Type == "role" && c.Value == Roles.Member);
        Assert.Contains(parsed.Claims, c => c.Type == Permissions.QrIssue);
        Assert.Equal("HS256", parsed.Header.Alg);
        Assert.True(parsed.ValidTo > DateTime.UtcNow.AddMinutes(50));
    }
}

public class QrTokenServiceTests
{
    private static QrTokenService Create(FakeClock clock) =>
        new(Options.Create(new QrSettings
        {
            Secret = "dev-qr-secret-phai-dai-it-nhat-32-byte",
            LifetimeMinutes = 15
        }), clock);

    [Fact]
    public void GenerateThenValidate_ReturnsValidAndSameOrderId()
    {
        var clock = new FakeClock(DateTimeOffset.UtcNow);
        var service = Create(clock);
        var orderId = Guid.NewGuid();

        var payload = service.Generate(orderId);
        var result = service.Validate(payload.Token, out var parsedId);

        Assert.Equal(QrValidation.Valid, result);
        Assert.Equal(orderId, parsedId);
        Assert.Equal(TimeSpan.FromMinutes(15), payload.ExpiresAt - clock.Now);
    }

    [Fact]
    public void Validate_WithTamperedPayload_ReturnsInvalid()
    {
        var service = Create(new FakeClock(DateTimeOffset.UtcNow));
        var token = service.Generate(Guid.NewGuid()).Token;
        var parts = token.Split('.');
        var tampered = parts[0][..^2] + "AA." + parts[1];

        Assert.Equal(QrValidation.Invalid, service.Validate(tampered, out _));
        Assert.Equal(QrValidation.Invalid, service.Validate("abc.def", out _));
    }

    [Fact]
    public void Validate_After15Minutes_ReturnsExpired()
    {
        var clock = new FakeClock(DateTimeOffset.UtcNow);
        var service = Create(clock);
        var token = service.Generate(Guid.NewGuid()).Token;

        clock.Now = clock.Now.AddMinutes(16);

        Assert.Equal(QrValidation.Expired, service.Validate(token, out _));
    }
}
