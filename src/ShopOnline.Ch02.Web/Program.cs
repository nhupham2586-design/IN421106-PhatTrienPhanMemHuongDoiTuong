using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.App.Infrastructure;
using ShopOnline.Ch02.App.Observers;
using ShopOnline.Ch02.App.Services;
using ShopOnline.Ch02.App.Strategies;
using ShopOnline.Ch02.Domain.Entities;
using ShopOnline.Ch02.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// COMPOSITION ROOT - noi duy nhat dung new cho class cu the (DIP).
// Mot MemoryLogger de web hien cac dong log cua Decorator/Observer/Factory.
builder.Services.AddSingleton<MemoryLogger>();
builder.Services.AddSingleton<IAppLogger>(sp => sp.GetRequiredService<MemoryLogger>());

builder.Services.AddSingleton<IProductRepository>(sp =>
{
    var inner = new InMemoryProductRepository();
    inner.Add(Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, 20));
    inner.Add(Product.Create("Hoa tulip vang", "Bo 10 bong", 320_000m, 15));
    inner.Add(Product.Create("Hoa cam tu cau", "Chau nho, de ban lam viec", 180_000m, 8));

    // DECORATOR: them ghi log ma khong sua InMemoryProductRepository.
    return new LoggingProductRepository(inner, sp.GetRequiredService<IAppLogger>());
});

builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<INotificationServiceFactory, WebNotificationServiceFactory>();
builder.Services.AddSingleton<ReportService>();
builder.Services.AddSingleton<IEnumerable<IReportStrategy>>(_ => new IReportStrategy[]
{
    new ConsoleReportStrategy(),
    new CsvReportStrategy()
});

builder.Services.AddScoped<OrderService>(sp =>
{
    var logger = sp.GetRequiredService<IAppLogger>();
    var service = new OrderService(
        sp.GetRequiredService<IProductRepository>(),
        sp.GetRequiredService<IOrderRepository>(),
        logger);

    // OBSERVER: 2 ben nhan tin khi co don moi, khong sua OrderService.
    service.Subscribe(new LogNotifier(logger));
    service.Subscribe(new EmailNotifier(new WebNotificationService(logger, "EMAIL")));
    return service;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
