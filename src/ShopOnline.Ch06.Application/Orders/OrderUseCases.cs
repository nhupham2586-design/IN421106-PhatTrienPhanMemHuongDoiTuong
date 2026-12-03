using Microsoft.Extensions.Logging;
using ShopOnline.Ch06.Application.Dtos;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Domain.Exceptions;
using ShopOnline.Ch06.Domain.Interfaces;

namespace ShopOnline.Ch06.Application.Orders;

public record GetOrdersQuery(Guid? CustomerId, int Page, int PageSize);
public record GetOrderByIdQuery(Guid Id);
public record CreateOrderCommand(Guid CustomerId, Guid ProductId, int Quantity);
public record CancelOrderCommand(Guid Id);

public sealed class GetOrdersQueryHandler(IOrderRepository orders)
{
    public async Task<PagedResult<OrderDto>> HandleAsync(
        GetOrdersQuery query, CancellationToken ct = default)
    {
        var page = PageRequest.Of(query.Page, query.PageSize);
        var (items, total) = await orders.SearchAsync(
            query.CustomerId, page.Skip, page.PageSize, ct);

        return new PagedResult<OrderDto>(
            items.Select(o => o.ToDto()).ToList().AsReadOnly(),
            total, page.Page, page.PageSize);
    }
}

public sealed class GetOrderByIdQueryHandler(IOrderRepository orders)
{
    public async Task<OrderDto> HandleAsync(
        GetOrderByIdQuery query, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(query.Id, ct)
            ?? throw new NotFoundException("Đơn hàng không tồn tại.");
        return order.ToDto();
    }
}

/// <summary>
/// Luật nghiệp vụ (tương đương RegisterForEvent): 404 → 409 → 400 → 201.
/// Thứ tự kiểm tra quan trọng (slide 4.6).
/// </summary>
public sealed class CreateOrderCommandHandler(
    ICustomerRepository customers,
    IProductRepository products,
    IOrderRepository orders,
    IUnitOfWork uow,
    ILogger<CreateOrderCommandHandler> logger)
{
    public async Task<OrderDto> HandleAsync(
        CreateOrderCommand command, CancellationToken ct = default)
    {
        var customer = await customers.GetByIdAsync(command.CustomerId, ct)
            ?? throw new NotFoundException("Khách hàng không tồn tại.");
        var product = await products.GetByIdAsync(command.ProductId, ct)
            ?? throw new NotFoundException("Sản phẩm không tồn tại.");

        if (await orders.CountActiveAsync(command.CustomerId, command.ProductId, ct) > 0)
            throw new ConflictException("Khách hàng đã đặt sản phẩm này.");

        if (!product.CanSell(command.Quantity))
            throw new BusinessRuleException("Sản phẩm đã hết hàng hoặc ngừng bán.");

        var cart = Cart.Create(customer.Id);
        cart.AddItem(product, command.Quantity);
        product.ReduceStock(command.Quantity);
        products.Update(product);

        var order = Order.Create(customer.Id, cart);
        orders.Add(order);
        await uow.SaveChangesAsync(ct);   // mot giao dich, goi dung MOT LAN

        logger.LogInformation("Da tao don {OrderId} cho khach {CustomerId} san pham {ProductId}",
            order.Id, customer.Id, product.Id);
        return order.ToDto();
    }
}

public sealed class CancelOrderCommandHandler(
    IOrderRepository orders,
    IUnitOfWork uow,
    ILogger<CancelOrderCommandHandler> logger)
{
    public async Task<OrderDto> HandleAsync(
        CancelOrderCommand command, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(command.Id, ct)
            ?? throw new NotFoundException("Đơn hàng không tồn tại.");
        if (!order.IsCancellable)
            throw new BusinessRuleException($"Không thể hủy đơn ở trạng thái {order.Status}.");

        order.Cancel();
        await uow.SaveChangesAsync(ct);
        logger.LogWarning("Da huy don {OrderId}", order.Id);
        return order.ToDto();
    }
}

public sealed class GetOrderReportQueryHandler(IOrderReportQuery reportQuery)
{
    public Task<IReadOnlyList<OrderReportRow>> HandleAsync(
        int minItems, CancellationToken ct = default) =>
        reportQuery.GetSummaryAsync(minItems, ct);
}
