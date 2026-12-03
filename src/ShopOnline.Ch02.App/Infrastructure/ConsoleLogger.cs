using ShopOnline.Ch02.App.Abstractions;

namespace ShopOnline.Ch02.App.Infrastructure;

/// <summary>DIP: cài đặt cụ thể của IAppLogger, được đưa vào qua constructor.</summary>
public sealed class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[LOG] {message}");
}
