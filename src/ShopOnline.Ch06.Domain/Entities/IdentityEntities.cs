using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace ShopOnline.Ch06.Domain.Entities;

/// <summary>Nguoi dung cua ShopOnline (slide 5.3): Identity + thong tin rieng.</summary>
public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}

public sealed class AppRole : IdentityRole<Guid>
{
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Organizer = "Organizer";
    public const string Member = "Member";
}

public static class Permissions
{
    public const string QrIssue = "qr.issue";
}

/// <summary>
/// Refresh token: chi luu BAM (hash), khong luu chuoi that -> co the thu hoi.
/// </summary>
public sealed class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset IssuedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }

    public bool IsRevoked => RevokedAt is not null;

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;

    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;

    public static string Hash(string token) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

/// <summary>Mot don hang chi duoc check-in mot lan (unique index OrderId).</summary>
public sealed class CheckIn
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public DateTimeOffset CheckedInAt { get; set; }
    public string Method { get; set; } = "QR";
}
