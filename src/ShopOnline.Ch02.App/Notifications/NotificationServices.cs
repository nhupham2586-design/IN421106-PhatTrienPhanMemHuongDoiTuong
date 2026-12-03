using ShopOnline.Ch02.App.Abstractions;

namespace ShopOnline.Ch02.App.Notifications;

public sealed class EmailNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[EMAIL] to {to}: {message}");
}

public sealed class SmsNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[SMS] to {to}: {message}");
}

/// <summary>Kênh MỚI: thêm class này, không sửa OrderService hay code gọi cũ.</summary>
public sealed class SlackNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[SLACK] to {to}: {message}");
}
