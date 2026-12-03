using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Observers;

/// <summary>OBSERVER 1: ghi log khi có đơn mới.</summary>
public sealed class LogNotifier : IOrderObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger) => _logger = logger;

    public void OnOrderCreated(Order order, Customer customer) =>
        _logger.Info($"[OBSERVER] Order {order.Id.ToString()[..8]} for {customer.FullName}");
}

/// <summary>OBSERVER 2: gửi email cho khách khi có đơn mới.</summary>
public sealed class EmailNotifier : IOrderObserver
{
    private readonly INotificationService _notifier;

    public EmailNotifier(INotificationService notifier) => _notifier = notifier;

    public void OnOrderCreated(Order order, Customer customer) =>
        _notifier.Send(customer.Email, $"Đơn hàng {order.Id.ToString()[..8]} đã được tạo");
}
