using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.App.Notifications;

namespace ShopOnline.Ch02.App.Factories;

/// <summary>
/// FACTORY: nơi gọi chỉ nói cần kênh nào; nhà máy quyết định new class cụ thể.
/// </summary>
public sealed class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };
}
