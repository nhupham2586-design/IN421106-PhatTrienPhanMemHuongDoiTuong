using Moq;
using ShopOnline.Ch05.Application.Auth;
using ShopOnline.Ch05.Application.Qr;
using ShopOnline.Ch05.Domain.Entities;
using ShopOnline.Ch05.Domain.Exceptions;

namespace ShopOnline.Ch05.Tests;

public class CheckInServiceTests
{
    private Guid _orderId = Guid.NewGuid();
    private Guid _userId = Guid.NewGuid();

    private (Mock<ICheckInRepository> Repo, Mock<IQrTokenService> Qr, CheckInService Service)
    Setup(bool exists, bool registered, bool already)
    {
        var repo = new Mock<ICheckInRepository>();
        var qr = new Mock<IQrTokenService>();

        repo.Setup(r => r.OrderExistsAsync(_orderId, default)).ReturnsAsync(exists);
        repo.Setup(r => r.HasActiveOrderAsync(_userId, _orderId, default)).ReturnsAsync(registered);
        repo.Setup(r => r.AlreadyCheckedInAsync(_orderId, default)).ReturnsAsync(already);
        qr.Setup(q => q.Validate("good.token", out _orderId)).Returns(QrValidation.Valid);

        var service = new CheckInService(repo.Object, qr.Object, new FakeClock(DateTimeOffset.UtcNow));
        return (repo, qr, service);
    }

    [Fact]
    public async Task CheckIn_WithAllChecksPassed_ReturnsCheckInAndSavesOnce()
    {
        var (repo, _, service) = Setup(true, true, false);

        var result = await service.CheckInAsync(_orderId, "good.token", _userId);

        Assert.Equal(_orderId, result.OrderId);
        Assert.Equal("QR", result.Method);
        repo.Verify(r => r.Add(It.IsAny<CheckIn>()), Times.Once);
        repo.Verify(r => r.SaveAsync(default), Times.Once);
    }

    [Fact]
    public async Task CheckIn_WithInvalidQr_ThrowsBusinessRuleException()
    {
        var (_, qr, service) = Setup(true, true, false);
        qr.Setup(q => q.Validate("bad", out _orderId)).Returns(QrValidation.Invalid);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CheckInAsync(_orderId, "bad", _userId));
    }

    [Fact]
    public async Task CheckIn_WithExpiredQr_ThrowsBusinessRuleException()
    {
        var (_, qr, service) = Setup(true, true, false);
        qr.Setup(q => q.Validate("expired", out _orderId)).Returns(QrValidation.Expired);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CheckInAsync(_orderId, "expired", _userId));
    }

    [Fact]
    public async Task CheckIn_WhenUserNotRegistered_ThrowsForbiddenException()
    {
        var (_, _, service) = Setup(true, false, false);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => service.CheckInAsync(_orderId, "good.token", _userId));
    }

    [Fact]
    public async Task CheckIn_WhenAlreadyCheckedIn_ThrowsConflictException()
    {
        var (_, _, service) = Setup(true, true, true);

        await Assert.ThrowsAsync<ConflictException>(
            () => service.CheckInAsync(_orderId, "good.token", _userId));
    }

    [Fact]
    public async Task CheckIn_WhenOrderMissing_ThrowsBusinessRuleException()
    {
        var (_, _, service) = Setup(false, true, false);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CheckInAsync(_orderId, "good.token", _userId));
    }
}
