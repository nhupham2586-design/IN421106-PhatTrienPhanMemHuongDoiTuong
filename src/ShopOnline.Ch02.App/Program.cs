using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.App.Factories;
using ShopOnline.Ch02.App.Infrastructure;
using ShopOnline.Ch02.App.Notifications;
using ShopOnline.Ch02.App.Observers;
using ShopOnline.Ch02.App.Services;
using ShopOnline.Ch02.App.Strategies;
using ShopOnline.Ch02.Domain.Entities;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("====================================================");
Console.WriteLine(" ShopOnline.Ch02 - SOLID + 4 patterns (Visual Studio)");
Console.WriteLine("====================================================");

// Du lieu mau (domain thuan, khong doi tuong nao tu new repository)
var hoaHong = Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, 20);
var tulip = Product.Create("Hoa tulip vang", "Bo 10 bong", 320_000m, 15);
var products = new[] { hoaHong, tulip };

// COMPOSITION ROOT - noi duy nhat dung new cho cac class cu the (DIP)
IAppLogger logger = new ConsoleLogger();
IProductRepository productRepo = new InMemoryProductRepository();
foreach (var product in products)
    productRepo.Add(product);

// Decorator: boc repo de them ghi log, khong sua InMemoryProductRepository
IProductRepository loggingRepo = new LoggingProductRepository(productRepo, logger);
IOrderRepository orderRepo = new InMemoryOrderRepository();
var orderService = new OrderService(loggingRepo, orderRepo, logger);

// Observer: dang ky 2 nguoi nghe, khong can sua OrderService
orderService.Subscribe(new LogNotifier(logger));
orderService.Subscribe(new EmailNotifier(new EmailNotificationService()));

var customer = Customer.Create("Nguyen Van A", "a@dthu.edu.vn", "0909123456");

Console.WriteLine("\n== 1. Dat hang qua OrderService (da refactor) ==");
var order = orderService.PlaceOrder(customer, hoaHong.Id, 2);
Console.WriteLine($"   Don hang: {order}");
Console.WriteLine($"   Ton kho con: {productRepo.GetById(hoaHong.Id)!.Stock}");

Console.WriteLine("\n== 2. Observer: 2 ben nhan tin khi co don moi ==");
Console.WriteLine("   (xem 2 dong [OBSERVER]/[EMAIL] o tren)");

Console.WriteLine("\n== 3. Strategy: cung mot danh sach don, 2 dinh dang ==");
IReportStrategy[] strategies = { new ConsoleReportStrategy(), new CsvReportStrategy() };
var reportService = new ReportService();
foreach (var strategy in strategies)
{
    Console.WriteLine($"   --- {strategy.Name} ---");
    foreach (var line in reportService.Generate(orderRepo.GetAll(), strategy).Split('\n'))
        Console.WriteLine("   " + line);
}

Console.WriteLine("\n== 4. Factory: chon kenh thong bao luc chay ==");
INotificationServiceFactory factory = new NotificationServiceFactory();
foreach (var channel in Enum.GetValues<NotificationChannel>())
    factory.Create(channel).Send(customer.Email, $"Thu kenh {channel}");

Console.WriteLine("\n== 5. Thu vi pham luat domain ==");
try
{
    orderService.PlaceOrder(customer, hoaHong.Id, 9999);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("   [+] " + ex.Message);
}

Console.WriteLine("\nHoan tat demo Ch02.");
