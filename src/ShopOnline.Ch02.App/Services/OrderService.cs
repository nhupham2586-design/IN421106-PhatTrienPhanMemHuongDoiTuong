using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Services;

/// <summary>
/// SRP: class này chỉ điều phối nghiệp vụ đặt hàng.
/// DIP: mọi thứ cần thiết đều nhận qua constructor, tự new ở Program.cs.
/// </summary>
public sealed class OrderService
{
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;
    private readonly IAppLogger _logger;
    private readonly List<IOrderObserver> _observers = new();

    public OrderService(IProductRepository products, IOrderRepository orders, IAppLogger logger)
    {
        _products = products;
        _orders = orders;
        _logger = logger;
    }

    /// <summary>OBSERVER: đăng ký bên muốn nhận tin khi có đơn mới.</summary>
    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
    }

    public Order PlaceOrder(Customer customer, Guid productId, int quantity)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (!customer.IsActive())
            throw new InvalidOperationException("Khách hàng không hoạt động");

        var product = _products.GetById(productId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

        // Luật nghiệp vụ vẫn nằm ở Domain, service chỉ điều phối.
        var cart = Cart.Create(customer.Id);
        cart.AddItem(product, quantity);
        product.ReduceStock(quantity);
        _products.Save(product);

        var order = Order.Create(customer.Id, cart);
        _orders.Add(order);
        _logger.Info($"Order created: {order.Id.ToString()[..8]}");

        foreach (var observer in _observers.ToList())
            observer.OnOrderCreated(order, customer);

        return order;
    }
}
