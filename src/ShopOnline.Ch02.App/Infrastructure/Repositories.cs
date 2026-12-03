using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Infrastructure;

/// <summary>Kho sản phẩm trong bộ nhớ - cài đặt cụ thể của IProductRepository.</summary>
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<Guid, Product> _items = new();

    public IReadOnlyList<Product> GetAll() => _items.Values.ToList().AsReadOnly();

    public Product? GetById(Guid id) => _items.GetValueOrDefault(id);

    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _items.Add(product.Id, product);
    }

    public void Save(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _items[product.Id] = product;
    }
}

/// <summary>
/// LSP/ISP: bản chỉ đọc ký IProductReader, KHÔNG hứa Add/Save rồi ném lỗi.
/// </summary>
public sealed class ReadOnlyProductRepository : IProductReader
{
    private readonly IReadOnlyList<Product> _products;

    public ReadOnlyProductRepository(IReadOnlyList<Product> products) => _products = products;

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetById(Guid id) => _products.FirstOrDefault(p => p.Id == id);
}

/// <summary>Kho đơn hàng trong bộ nhớ.</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();

    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _orders.Add(order);
    }

    public IReadOnlyList<Order> GetAll() => _orders.AsReadOnly();
}

/// <summary>
/// DECORATOR: bọc một IProductRepository khác để thêm ghi log,
/// không sửa class gốc và không cần kế thừa.
/// </summary>
public sealed class LoggingProductRepository : IProductRepository
{
    private readonly IProductRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingProductRepository(IProductRepository inner, IAppLogger logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public IReadOnlyList<Product> GetAll()
    {
        _logger.Info("[repo] GetAll products");
        return _inner.GetAll();
    }

    public Product? GetById(Guid id)
    {
        _logger.Info($"[repo] GetById {id.ToString()[..8]}");
        return _inner.GetById(id);
    }

    public void Add(Product product)
    {
        _logger.Info($"[repo] Add product '{product.Name}'");
        _inner.Add(product);
    }

    public void Save(Product product)
    {
        _logger.Info($"[repo] Save product '{product.Name}' (stock {product.Stock})");
        _inner.Save(product);
    }
}
