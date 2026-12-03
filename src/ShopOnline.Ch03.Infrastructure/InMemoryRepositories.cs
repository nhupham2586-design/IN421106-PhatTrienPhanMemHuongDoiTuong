using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;

namespace ShopOnline.Ch03.Infrastructure;

/// <summary>
/// Cài đặt IProductRepository bằng bộ nhớ (slide 3.2.6).
/// Repository đăng ký Scoped nhưng dữ liệu dùng static + lock để vẫn còn giữa các request.
/// Sang Chương 4 chỉ đổi một dòng đăng ký DI sang EfProductRepository.
/// </summary>
public sealed class InMemoryProductRepository : IProductRepository
{
    private static readonly List<Product> _products = new();
    private static readonly object _lock = new();

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Product>>(_products.ToList().AsReadOnly());
        }
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
        }
    }

    public Task AddAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        lock (_lock)
        {
            _products.Add(product);
        }
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        lock (_lock)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm {product.Id}");
            _products[index] = product;
        }
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
                return Task.FromResult(false);
            _products.Remove(product);
            return Task.FromResult(true);
        }
    }
}

/// <summary>Kho đơn hàng trong bộ nhớ, cùng cơ chế static + lock.</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private static readonly List<Order> _orders = new();
    private static readonly object _lock = new();

    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Order>>(_orders.ToList().AsReadOnly());
        }
    }

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_orders.FirstOrDefault(o => o.Id == id));
        }
    }

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        lock (_lock)
        {
            _orders.Add(order);
        }
        return Task.CompletedTask;
    }
}
