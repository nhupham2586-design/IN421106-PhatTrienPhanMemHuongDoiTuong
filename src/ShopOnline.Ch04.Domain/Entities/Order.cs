namespace ShopOnline.Ch04.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Completed,
    Cancelled
}

/// <summary>Đơn hàng — vòng đời được kiểm soát bằng method, không gán Status tuỳ ý.</summary>
public class Order
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; } // FK → Customer
    public DateTime OrderDate { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(i => i.LineTotal);
    public bool IsCancellable => Status is OrderStatus.Pending or OrderStatus.Paid or OrderStatus.Shipped;

    private Order() { }

    public static Order Create(Guid customerId, Cart cart)
    {
        ArgumentNullException.ThrowIfNull(cart);
        if (customerId == Guid.Empty)
            throw new ArgumentException("Cần khách hàng hợp lệ", nameof(customerId));
        if (cart.Items.Count == 0)
            throw new InvalidOperationException("Không thể đặt hàng khi giỏ trống");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };

        foreach (var item in cart.Items)
            order._items.Add(OrderItem.Create(order.Id, item.ProductId, item.ProductName, item.UnitPrice, item.Quantity));

        return order;
    }

    public void MarkPaid()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException($"Chỉ đơn Pending mới thanh toán được (hiện tại: {Status})");
        Status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Chỉ đơn Paid mới giao được (hiện tại: {Status})");
        Status = OrderStatus.Shipped;
    }

    public void Complete()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"Chỉ đơn Shipped mới hoàn tất được (hiện tại: {Status})");
        Status = OrderStatus.Completed;
    }

    public void Cancel()
    {
        if (!IsCancellable)
            throw new InvalidOperationException($"Không thể huỷ đơn ở trạng thái {Status}");
        Status = OrderStatus.Cancelled;
    }

    public override string ToString() => $"#{Id.ToString()[..8]} — {Status} — {TotalAmount:N0} đ";
}
