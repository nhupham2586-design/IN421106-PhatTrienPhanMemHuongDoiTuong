using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;

namespace ShopOnline.Ch03.Application.Orders;

// Nhom endpoint bonus: OrdersController (slide 3.11 cong them 10 diem).
public record CreateOrderCommand(
    string CustomerName, string Email, string Phone, Guid ProductId, int Quantity);
public record GetOrdersQuery();
public record GetOrderByIdQuery(Guid Id);

public sealed class CreateOrderCommandHandler
{
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;

    public CreateOrderCommandHandler(IProductRepository products, IOrderRepository orders)
    {
        _products = products;
        _orders = orders;
    }

    public async Task<Order> HandleAsync(
        CreateOrderCommand command, CancellationToken ct = default)
    {
        // Domain tu kiem tra ten/email/phone (Customer.Create)
        var customer = Customer.Create(command.CustomerName, command.Email, command.Phone);

        var product = await _products.GetByIdAsync(command.ProductId, ct)
            ?? throw new KeyNotFoundException("Sản phẩm không tồn tại");

        // Luat nghiep van nam o Domain: Cart.AddItem, Product.ReduceStock, Order.Create.
        var cart = Cart.Create(customer.Id);
        cart.AddItem(product, command.Quantity);
        product.ReduceStock(command.Quantity);
        await _products.UpdateAsync(product, ct);

        var order = Order.Create(customer.Id, cart);
        await _orders.AddAsync(order, ct);
        return order;
    }
}

public sealed class GetOrdersQueryHandler
{
    private readonly IOrderRepository _repository;

    public GetOrdersQueryHandler(IOrderRepository repository) => _repository = repository;

    public Task<IReadOnlyList<Order>> HandleAsync(
        GetOrdersQuery query, CancellationToken ct = default) =>
        _repository.GetAllAsync(ct);
}

public sealed class GetOrderByIdQueryHandler
{
    private readonly IOrderRepository _repository;

    public GetOrderByIdQueryHandler(IOrderRepository repository) => _repository = repository;

    public Task<Order?> HandleAsync(
        GetOrderByIdQuery query, CancellationToken ct = default) =>
        _repository.GetByIdAsync(query.Id, ct);
}
