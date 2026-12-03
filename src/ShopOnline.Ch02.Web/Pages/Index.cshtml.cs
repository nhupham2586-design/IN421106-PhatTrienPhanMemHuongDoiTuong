using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.App.Services;
using ShopOnline.Ch02.Domain.Entities;
using ShopOnline.Ch02.Web.Services;

namespace ShopOnline.Ch02.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly OrderService _orders;
    private readonly INotificationServiceFactory _factory;
    private readonly IAppLogger _logger;
    private readonly MemoryLogger _memory;

    public IndexModel(
        IProductRepository products,
        OrderService orders,
        INotificationServiceFactory factory,
        IAppLogger logger,
        MemoryLogger memory)
    {
        _products = products;
        _orders = orders;
        _factory = factory;
        _logger = logger;
        _memory = memory;
    }

    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();

    public IReadOnlyList<string> Activity => _memory.Entries;

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public Guid ProductId { get; set; }

    [BindProperty]
    public int Quantity { get; set; } = 1;

    [BindProperty]
    public string CustomerName { get; set; } = "Nguyen Van A";

    [BindProperty]
    public string Email { get; set; } = "a@dthu.edu.vn";

    [BindProperty]
    public string Phone { get; set; } = "0909123456";

    [BindProperty]
    public NotificationChannel Channel { get; set; } = NotificationChannel.Email;

    public void OnGet() => Products = _products.GetAll();

    public IActionResult OnPost()
    {
        Products = _products.GetAll();

        try
        {
            var customer = Customer.Create(CustomerName, Email, Phone);
            var order = _orders.PlaceOrder(customer, ProductId, Quantity);

            // Factory: nguoi goi chi noi kenh can, khong new class cu the.
            var notifier = _factory.Create(Channel);
            notifier.Send(customer.Email, $"Don hang {order.Id.ToString()[..8]} da duoc tao");

            Message = $"Da dat hang {order.Id.ToString()[..8]} — {order.TotalAmount:N0} d — kenh {Channel}";
            _logger.Info($"[WEB] {Message}");
        }
        catch (Exception ex)
        {
            Message = "Loi: " + ex.Message;
            _logger.Info("[WEB] " + Message);
        }

        return RedirectToPage();
    }
}
