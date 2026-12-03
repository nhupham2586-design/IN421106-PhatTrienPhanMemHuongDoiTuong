using ShopOnline.Ch03.Domain.Entities;

namespace ShopOnline.Ch03.Domain.Interfaces;

/// <summary>
/// Hợp đồng kho sản phẩm do DOMAIN khai báo.
/// Infrastructure cài đặt; Application chỉ biết interface này (Dependency Inversion).
/// Domain KHÔNG using ASP.NET Core, EF Core hay bất kỳ lớp ngoài nào.
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Product product, CancellationToken ct = default);

    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>Trả false nếu không tìm thấy id (để handler đổi thành 404).</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

/// <summary>Hợp đồng kho đơn hàng - cùng nằm trong Domain.</summary>
public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default);

    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
}
