using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ShopOnline.Ch05.Application.Auth;

namespace ShopOnline.Ch05.Infrastructure.Security;

/// <summary>
/// QR = base64url(body) + "." + base64url(HMAC-SHA256(body, secret)).
/// Kiem tra CHU KY TRUOC, roi moi doc body va xet han 15 phut (slide 5.4).
/// </summary>
public sealed class QrTokenService(IOptions<QrSettings> options, IClock clock)
    : IQrTokenService
{
    private byte[] Secret => Encoding.UTF8.GetBytes(options.Value.Secret);

    public QrPayload Generate(Guid orderId)
    {
        var issued = clock.GetUtcNow();
        var json = JsonSerializer.SerializeToUtf8Bytes(
            new Body(orderId, issued.ToUnixTimeSeconds()));
        var body = Encode(json);
        var signature = Encode(
            HMACSHA256.HashData(Secret, Encoding.UTF8.GetBytes(body)));

        return new QrPayload(
            $"{body}.{signature}",
            issued.AddMinutes(options.Value.LifetimeMinutes));
    }

    public QrValidation Validate(string payload, out Guid orderId)
    {
        orderId = Guid.Empty;
        var parts = payload.Split('.');
        if (parts.Length != 2)
            return QrValidation.Invalid;

        try
        {
            // 1. Chu ky truoc - sai thi khong tin bat cu noi dung nao
            var signature = Decode(parts[1]);
            var expected = HMACSHA256.HashData(Secret, Encoding.UTF8.GetBytes(parts[0]));
            if (!CryptographicOperations.FixedTimeEquals(expected, signature))
                return QrValidation.Invalid;

            // 2. Doc noi dung, xet han
            var body = JsonSerializer.Deserialize<Body>(Decode(parts[0]));
            if (body is null)
                return QrValidation.Invalid;

            orderId = body.OrderId;
            var expires = DateTimeOffset.FromUnixTimeSeconds(body.IssuedAt)
                .AddMinutes(options.Value.LifetimeMinutes);
            return clock.GetUtcNow() > expires
                ? QrValidation.Expired
                : QrValidation.Valid;
        }
        catch (FormatException)
        {
            return QrValidation.Invalid;
        }
        catch (JsonException)
        {
            return QrValidation.Invalid;
        }
    }

    private static string Encode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Decode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
        return Convert.FromBase64String(padded);
    }

    private sealed record Body(Guid OrderId, long IssuedAt);
}
