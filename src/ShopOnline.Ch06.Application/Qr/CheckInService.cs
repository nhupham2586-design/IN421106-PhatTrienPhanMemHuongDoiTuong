using ShopOnline.Ch06.Application.Auth;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Domain.Exceptions;

namespace ShopOnline.Ch06.Application.Qr;

public interface ICheckInRepository
{
    Task<bool> OrderExistsAsync(Guid orderId, CancellationToken ct = default);
    Task<bool> HasActiveOrderAsync(Guid userId, Guid orderId, CancellationToken ct = default);
    Task<bool> AlreadyCheckedInAsync(Guid orderId, CancellationToken ct = default);
    void Add(CheckIn checkIn);
    Task SaveAsync(CancellationToken ct = default);
}

/// <summary>
/// Check-in QR theo 5 buoc cua slide 5.6:
/// 400 (don QR) → 400 (QR) → 400 (sai don) → 403 (chua dang ky) → 409 (da check-in) → 200.
/// </summary>
public sealed class CheckInService(
    ICheckInRepository checkIns,
    IQrTokenService qr,
    IClock clock)
{
    public async Task<CheckIn> CheckInAsync(
        Guid orderId, string qrPayload, Guid currentUserId, CancellationToken ct = default)
    {
        if (!await checkIns.OrderExistsAsync(orderId, ct))
            throw new BusinessRuleException("Đơn hàng không tồn tại.");

        var validation = qr.Validate(qrPayload, out var qrOrderId);
        if (validation == QrValidation.Expired)
            throw new BusinessRuleException("QR đã hết hạn (15 phút).");
        if (validation != QrValidation.Valid || qrOrderId != orderId)
            throw new BusinessRuleException("QR không hợp lệ hoặc không đúng đơn hàng này.");

        if (!await checkIns.HasActiveOrderAsync(currentUserId, orderId, ct))
            throw new ForbiddenException("Bạn không có đơn hàng hợp lệ cho sự kiện này.");

        if (await checkIns.AlreadyCheckedInAsync(orderId, ct))
            throw new ConflictException("Đơn hàng này đã check-in.");

        var checkIn = new CheckIn
        {
            OrderId = orderId,
            CheckedInAt = clock.GetUtcNow().UtcDateTime,
            Method = "QR"
        };
        checkIns.Add(checkIn);
        await checkIns.SaveAsync(ct);
        return checkIn;
    }
}
