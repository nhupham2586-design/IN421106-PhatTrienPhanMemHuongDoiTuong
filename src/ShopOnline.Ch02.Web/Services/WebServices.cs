using ShopOnline.Ch02.App.Abstractions;

namespace ShopOnline.Ch02.Web.Services;

/// <summary>
/// IAppLogger cai dat ghi vao bo nho de trang web hien duoc log
/// (decorator, observer, factory deu ghi qua day).
/// </summary>
public sealed class MemoryLogger : IAppLogger
{
    private readonly List<string> _entries = new();

    public IReadOnlyList<string> Entries => _entries.AsReadOnly();

    public void Info(string message) => _entries.Add($"{DateTime.Now:HH:mm:ss}  {message}");
}

/// <summary>INotificationService ghi ket qua vao log cua web de nhin thay tren UI.</summary>
public sealed class WebNotificationService : INotificationService
{
    private readonly IAppLogger _logger;
    private readonly string _channel;

    public WebNotificationService(IAppLogger logger, string channel)
    {
        _logger = logger;
        _channel = channel;
    }

    public void Send(string to, string message) =>
        _logger.Info($"[{_channel}] to {to}: {message}");
}

/// <summary>FACTORY chon kenh thong bao; nguoi goi chi biet INotificationService.</summary>
public sealed class WebNotificationServiceFactory : INotificationServiceFactory
{
    private readonly IAppLogger _logger;

    public WebNotificationServiceFactory(IAppLogger logger) => _logger = logger;

    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new WebNotificationService(_logger, "EMAIL"),
        NotificationChannel.Sms => new WebNotificationService(_logger, "SMS"),
        NotificationChannel.Slack => new WebNotificationService(_logger, "SLACK"),
        _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };
}
