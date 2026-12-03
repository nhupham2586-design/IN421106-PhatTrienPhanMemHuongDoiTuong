using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Abstractions;

/// <summary>S - ghi log la mot trach nhiem rieng, khong nam trong service.</summary>
public interface IAppLogger
{
    void Info(string message);
}

public enum NotificationChannel
{
    Email,
    Sms,
    Slack
}

/// <summary>O/D - service chi biet hop dong, khong biet kenh cu the.</summary>
public interface INotificationService
{
    void Send(string to, string message);
}

public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}

/// <summary>I - doc va ghi la hai hop dong rieng.</summary>
public interface IProductReader
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(Guid id);
}

/// <summary>L - chi nhungRepository nao thuc su Add/Save moi ky hop dong nay.</summary>
public interface IProductRepository : IProductReader
{
    void Add(Product product);
    void Save(Product product);
}

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> GetAll();
}

/// <summary>Observer: ben phat tin chi biet danh sach nhung nguoi nghe.</summary>
public interface IOrderObserver
{
    void OnOrderCreated(Order order, Customer customer);
}

/// <summary>Strategy: moi dinh dang bao cao la mot class rieng.</summary>
public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<Order> orders);
}
