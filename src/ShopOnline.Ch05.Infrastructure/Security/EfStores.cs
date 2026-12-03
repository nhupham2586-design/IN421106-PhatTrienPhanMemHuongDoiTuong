using Microsoft.EntityFrameworkCore;
using ShopOnline.Ch05.Application.Auth;
using ShopOnline.Ch05.Application.Qr;
using ShopOnline.Ch05.Domain.Entities;

namespace ShopOnline.Ch05.Infrastructure.Security;

/// <summary>Luu BAM refresh token (khong luu token that) de co the thu hoi.</summary>
public sealed class EfRefreshTokenStore(ShopOnlineDbContext db) : IRefreshTokenStore
{
    public Task<RefreshToken?> FindByHashAsync(string hash, CancellationToken ct = default) =>
        db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

    public Task AddAsync(RefreshToken token, CancellationToken ct = default)
    {
        db.RefreshTokens.Add(token);
        return Task.CompletedTask;
    }

    public async Task RevokeAllForUserAsync(
        Guid userId, DateTimeOffset now, CancellationToken ct = default)
    {
        var active = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);
        foreach (var token in active)
            token.Revoke(now);
    }

    public async Task SaveAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct);
}

public sealed class EfCheckInRepository(ShopOnlineDbContext db) : ICheckInRepository
{
    public Task<bool> OrderExistsAsync(Guid orderId, CancellationToken ct = default) =>
        db.Orders.AnyAsync(o => o.Id == orderId, ct);

    public Task<bool> HasActiveOrderAsync(
        Guid userId, Guid orderId, CancellationToken ct = default) =>
        db.Orders.AnyAsync(o => o.Id == orderId
                                && o.CustomerId == userId
                                && o.Status != OrderStatus.Cancelled, ct);

    public Task<bool> AlreadyCheckedInAsync(Guid orderId, CancellationToken ct = default) =>
        db.CheckIns.AnyAsync(c => c.OrderId == orderId, ct);

    public void Add(CheckIn checkIn) => db.CheckIns.Add(checkIn);

    public async Task SaveAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct);
}
