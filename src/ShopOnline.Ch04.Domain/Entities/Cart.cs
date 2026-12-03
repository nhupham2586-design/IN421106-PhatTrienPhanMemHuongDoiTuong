namespace ShopOnline.Ch04.Domain.Entities;

/// <summary>Dòng giỏ hàng — value object nằm trong Cart.</summary>
public sealed class CartItem
{
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    internal CartItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void Increase(int quantity) => Quantity += quantity;
}

/// <summary>Giỏ hàng — danh sách chỉ được sửa qua AddItem/RemoveItem.</summary>
public class Cart
{
    private readonly List<CartItem> _items = new();

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; } // FK → Customer (Guid.Empty = khách chưa định danh)
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();
    public int ItemCount => _items.Sum(i => i.Quantity);
    public decimal TotalAmount => _items.Sum(i => i.LineTotal);

    private Cart() { }

    public static Cart Create(Guid customerId)
    {
        return new Cart
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (!product.CanSell(quantity))
            throw new InvalidOperationException($"Không thể thêm {quantity} × {product.Name} (tồn {product.Stock})");

        var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing is null)
            _items.Add(new CartItem(product.Id, product.Name, product.Price, quantity));
        else
        {
            if (existing.Quantity + quantity > product.Stock)
                throw new InvalidOperationException($"Vượt tồn kho: {product.Name} còn {product.Stock}");
            existing.Increase(quantity);
        }
    }

    public void RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new InvalidOperationException("Sản phẩm không có trong giỏ");
        _items.Remove(item);
    }

    public void Clear() => _items.Clear();
}
