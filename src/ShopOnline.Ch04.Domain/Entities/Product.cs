namespace ShopOnline.Ch04.Domain.Entities;

/// <summary>Sản phẩm — mọi thay đổi tồn kho phải đi qua method của entity.</summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Product() { }

    public static Product Create(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên sản phẩm không được trống", nameof(name));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Giá phải lớn hơn 0");
        if (stock < 0)
            throw new ArgumentOutOfRangeException(nameof(stock), "Tồn kho không âm");

        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description.Trim(),
            Price = price,
            Stock = stock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool CanSell(int quantity) => IsActive && quantity > 0 && quantity <= Stock;

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (quantity > Stock)
            throw new InvalidOperationException($"Tồn kho không đủ: {Name} còn {Stock}");
        Stock -= quantity;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        Stock += quantity;
    }

    public void StopSelling() => IsActive = false;

    /// <summary>Cập nhật thông tin sản phẩm (dùng cho PUT /api/products/{id}).</summary>
    public void UpdateDetails(string name, string description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên sản phẩm không được trống", nameof(name));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Giá phải lớn hơn 0");

        Name = name.Trim();
        Description = description.Trim();
        Price = price;
    }

    public void SetActive(bool active) => IsActive = active;

    public override string ToString() => $"{Name} ({Price:N0} đ)";
}
