using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShopOnline.Ch06.Application.Auth;
using ShopOnline.Ch06.Domain.Entities;

namespace ShopOnline.Ch06.Infrastructure.Security;

/// <summary>Access token 1 gio, ky HMAC-SHA256, claims sub/email/role/permission/jti.</summary>
public sealed class JwtTokenService(IOptions<JwtSettings> options, IClock clock)
    : ITokenService
{
    public string CreateAccessToken(
        AppUser user, IReadOnlyList<string> roles, IReadOnlyList<Claim> claims)
    {
        var settings = options.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));

        var payload = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        payload.AddRange(roles.Select(r => new Claim("role", r)));
        payload.AddRange(claims); // permission = qr.issue

        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            payload,
            expires: clock.GetUtcNow().UtcDateTime.AddMinutes(settings.AccessTokenMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
