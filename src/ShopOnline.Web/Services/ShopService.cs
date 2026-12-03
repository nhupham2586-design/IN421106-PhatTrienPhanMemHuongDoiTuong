using System.Collections.Concurrent;
using ShopOnline.Domain.Entities;

namespace ShopOnline.Web.Services;

/// <summary>Dữ liệu in-memory cho demo web (chưa dùng database — đúng phạm vi Ch01).</summary>
public sealed class ShopService
{
    private readonly List<Product> _products;
    private readonly ConcurrentDictionary<Guid, Cart> _carts = new();
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

    public ShopService()
    {
        _products = new List<Product>
        {
            Product.Create("Hoa hồng đỏ", "Bó 12 bông, ý nghĩa yêu thương", 250_000m, 20),
            Product.Create("Hoa tulip vàng", "Bó 10 bông, tươi mới mỗi ngày", 320_000m, 15),
            Product.Create("Hoa cẩm tú cầu", "Chậu nhỏ, để bàn làm việc", 180_000m, 8),
            Product.Create("Hoa hướng dương", "Bó 7 bông, mang lại may mắn", 210_000m, 12),
            Product.Create("Hoa lan trắng", "Giỏ quà tặng cao cấp", 750_000m, 5)
        };
    }

    public IReadOnlyList<Product> Products => _products;
    public IReadOnlyList<Order> Orders => _orders.Values.OrderByDescending(o => o.OrderDate).ToList();

    public Product? FindProduct(Guid id) => _products.FirstOrDefault(p => p.Id == id);
    public Order? GetOrder(Guid id) => _orders.TryGetValue(id, out var order) ? order : null;
    public Cart? GetCart(Guid cartId) => _carts.TryGetValue(cartId, out var cart) ? cart : null;

    public Cart GetOrCreateCart(Guid cartId) =>
        _carts.GetOrAdd(cartId, _ => Cart.Create(Guid.Empty));

    public void AddToCart(Guid cartId, Guid productId, int quantity = 1)
    {
        var product = FindProduct(productId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");
        GetOrCreateCart(cartId).AddItem(product, quantity);
    }

    public void RemoveFromCart(Guid cartId, Guid productId)
    {
        GetOrCreateCart(cartId).RemoveItem(productId);
    }

    public Order PlaceOrder(Guid cartId, string fullName, string email, string phone)
    {
        var cart = GetCart(cartId) ?? throw new InvalidOperationException("Giỏ hàng trống");
        var customer = Customer.Create(fullName, email, phone);
        var order = Order.Create(customer.Id, cart);

        // Trừ tồn kho sau khi đơn hợp lệ được tạo.
        foreach (var item in cart.Items)
            FindProduct(item.ProductId)?.ReduceStock(item.Quantity);

        _customers[customer.Id] = customer;
        _orders[order.Id] = order;
        _carts.TryRemove(cartId, out _);
        return order;
    }

    public void ConfirmOrder(Guid orderId) => GetOrderOrThrow(orderId).MarkPaid();

    public void CancelOrder(Guid orderId) => GetOrderOrThrow(orderId).Cancel();

    public void ShipOrder(Guid orderId) => GetOrderOrThrow(orderId).Ship();

    public void CompleteOrder(Guid orderId) => GetOrderOrThrow(orderId).Complete();

    private Order GetOrderOrThrow(Guid id) =>
        GetOrder(id) ?? throw new InvalidOperationException("Đơn hàng không tồn tại");
}
