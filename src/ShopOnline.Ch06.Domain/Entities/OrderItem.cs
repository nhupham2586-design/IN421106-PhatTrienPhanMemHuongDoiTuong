namespace ShopOnline.Ch06.Domain.Entities;

/// <summary>Chi tiết đơn hàng — FK đến Order và Product.</summary>
public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }   // FK → Order
    public Guid ProductId { get; private set; } // FK → Product
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    private OrderItem() { }

    public static OrderItem Create(Guid orderId, Guid productId, string productName, decimal unitPrice, int quantity)
    {
        if (orderId == Guid.Empty) throw new ArgumentException("OrderId không hợp lệ", nameof(orderId));
        if (productId == Guid.Empty) throw new ArgumentException("ProductId không hợp lệ", nameof(productId));
        if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentException("Tên sản phẩm trống", nameof(productName));
        if (unitPrice <= 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            ProductId = productId,
            ProductName = productName.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity
        };
    }
}
