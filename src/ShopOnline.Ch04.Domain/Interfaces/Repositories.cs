using ShopOnline.Ch04.Domain.Entities;

namespace ShopOnline.Ch04.Domain.Interfaces;

/// <summary>Hợp đồng do Domain khai báo; Infrastructure cài đặt bằng EF Core.</summary>
public interface IProductRepository
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchAsync(
        string? search, int skip, int take, CancellationToken ct = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);

    // Chỉ ghi nhớ vào DbContext; không tự lưu (Unit of Work mới lưu).
    void Add(Product product);
    void Update(Product product);
    void Remove(Product product);
}

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    void Add(Customer customer);
}

public interface IOrderRepository
{
    Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(
        Guid? customerId, int skip, int take, CancellationToken ct = default);

    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Kiểm tra đơn trùng (cùng khách, cùng sản phẩm, còn hiệu lực).</summary>
    Task<int> CountActiveAsync(Guid customerId, Guid productId, CancellationToken ct = default);

    void Add(Order order);
    void Remove(Order order);
}

/// <summary>DbContext đóng vai trò Unit of Work; che sau interface để Application không biết EF.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
