using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using ShopOnline.Ch05.Domain.Entities;

namespace ShopOnline.Ch05.Infrastructure.Security;

/// <summary>
/// Argon2id: 64 MB RAM, 4 vong, 2 luong, salt 16 byte (slide 5.1).
/// Luu dang base64(salt):base64(hash); so sanh bang FixedTimeEquals.
/// </summary>
public sealed class Argon2PasswordHasher
{
    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Compute(password, salt);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split(':');
        if (parts.Length != 2)
            return false;

        try
        {
            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);
            var actual = Compute(password, salt);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false; // chuoi sai dinh dang -> that bai, khong lam sap API
        }
    }

    private static byte[] Compute(string password, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = 65536,   // 64 MB
            Iterations = 4,
            DegreeOfParallelism = 2
        };
        return argon2.GetBytes(32);
    }
}

/// <summary>Dang ky thay PBKDF2 mac dinh cua Identity (sau AddIdentityCore).</summary>
public sealed class IdentityArgon2Hasher(Argon2PasswordHasher hasher)
    : IPasswordHasher<AppUser>
{
    public string HashPassword(AppUser user, string password) => hasher.Hash(password);

    public PasswordVerificationResult VerifyHashedPassword(
        AppUser user, string hashedPassword, string providedPassword) =>
        hasher.Verify(providedPassword, hashedPassword)
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.Failed;
}
