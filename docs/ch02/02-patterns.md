# Bài tập Ch02 — Bốn Design Pattern

Áp dụng vào chủ đề **ShopOnline**. Cả bốn pattern đều có trong code chạy được (`dotnet run`).

| Pattern | Nhóm GoF | Bài toán ShopOnline | Thành phần |
|---------|----------|---------------------|------------|
| Factory | Creational | Tạo đúng kênh thông báo lúc chạy | `INotificationServiceFactory`, `NotificationServiceFactory` |
| Decorator | Structural | Thêm ghi log cho repository mà không sửa class gốc | `LoggingProductRepository` bọc `IProductRepository` |
| Strategy | Behavioral | Xuất báo cáo theo nhiều định dạng | `IReportStrategy`, `ConsoleReportStrategy`, `CsvReportStrategy` |
| Observer | Behavioral | Báo cho nhiều bên khi có đơn hàng mới | `IOrderObserver`, `LogNotifier`, `EmailNotifier` |

---

## 1. Factory — chọn kênh thông báo

`Program.cs` **không** `new EmailNotificationService()`; nó chỉ nói cần kênh nào:

```csharp
INotificationServiceFactory factory = new NotificationServiceFactory();
foreach (var channel in Enum.GetValues<NotificationChannel>())
    factory.Create(channel).Send(customer.Email, $"Thu kenh {channel}");
```

Nhà máy (`Factories/NotificationServiceFactory.cs`) dùng `switch` trả về implementation cụ thể.

**Muốn thêm kênh Zalo?** Thêm `ZaloNotificationService : INotificationService` + một nhánh trong factory.
`OrderService` và code gọi **không đổi** (OCP).

## 2. Decorator — ghi log cho repository

`LoggingProductRepository` **cùng ký `IProductRepository`** với `InMemoryProductRepository`,
nhận bản thật qua constructor, ghi log rồi giao lại:

```csharp
IProductRepository productRepo = new InMemoryProductRepository();
IProductRepository loggingRepo = new LoggingProductRepository(productRepo, logger);
```

Khác với kế thừa: decorator **bọc** một object khác và có thể tháo bỏ ở `Program.cs`
(bỏ dòng bọc → log biến mất, `OrderService` không phải sửa).

## 3. Strategy — đổi cách xuất báo cáo

`ReportService.Generate(orders, strategy)` chỉ gọi `strategy.Render(orders)`;
không biết đó là Console hay CSV. Thêm `JsonReportStrategy` không phải sửa `ReportService`.

```
--- Console ---
Id        | Trang thai | Tong tien
...
--- CSV ---
Id,Status,Total
...
```

## 4. Observer — đơn hàng mới thì báo mọi bên

`OrderService` giữ `List<IOrderObserver>`; sau khi tạo đơn, gọi `OnOrderCreated` cho từng observer.
`Program.cs` đăng ký:

```csharp
orderService.Subscribe(new LogNotifier(logger));
orderService.Subscribe(new EmailNotifier(new EmailNotificationService()));
```

Thêm `SmsNotifier` chỉ là thêm một class + một dòng `Subscribe` — không sửa `OrderService`.

> **Observer khác Strategy:** Observer = nhiều bên cùng được báo một sự kiện;
> Strategy = một việc có nhiều cách làm, chọn một cách lúc chạy.

---

## 5. Pattern có sẵn trong .NET (biết để nhận ra)

| Công cụ .NET | Pattern |
|--------------|---------|
| `builder.Services.AddScoped/AddSingleton` | DI / Singleton do container quản lý |
| `app.Use(...)` middleware | Chain of Responsibility |
| `IOptions<T>` + `Configure<T>` | Configuration object |
| `WebApplication.CreateBuilder()` | Builder |

Bài Ch02 **không bắt buộc** cài Builder/Singleton/Adapter/Facade/Command — chỉ nhận ra và
dùng khi thực sự có vấn đề (slide 2.3/2.4).
