using ShopOnline.Ch04.Domain.Entities;

namespace ShopOnline.Ch04.Application.Dtos;

// Entity KHÔNG BAO GIỜ ra khỏi Application — chỉ DTO đi ra ngoài (slide 4.4)
public record ProductDto(
    Guid Id, string Name, string Description, decimal Price, int Stock, bool IsActive);

public record CustomerDto(Guid Id, string FullName, string Email, string Phone);

public record OrderItemDto(
    Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items);

public record PagedResult<T>(
    IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => PageSize == 0 ? 0
        : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public readonly record struct PageRequest(int Page, int PageSize)
{
    public const int MaxPageSize = 100;

    public static PageRequest Of(int page, int pageSize) =>
        new(Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));

    public int Skip => (Page - 1) * PageSize;
}

/// <summary>
/// Dòng kết quả báo cáo Dapper — tên cột SQL phải khớp tên property.
/// Dùng class có setter để Dapper ánh xạ cả kiểu số của SQLite.
/// </summary>
public sealed class OrderReportRow
{
    public string ProductName { get; set; } = string.Empty;
    public int ItemsSold { get; set; }
    public decimal Revenue { get; set; }
}

/// <summary>Hợp đồng query báo cáo nằm ở Application; bản Dapper nằm ở Infrastructure.</summary>
public interface IOrderReportQuery
{
    Task<IReadOnlyList<OrderReportRow>> GetSummaryAsync(
        int minItems, CancellationToken ct = default);
}

public static class DtoMapper
{
    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Stock, p.IsActive);

    public static CustomerDto ToDto(this Customer c) =>
        new(c.Id, c.FullName, c.Email, c.Phone);

    public static OrderDto ToDto(this Order o) =>
        new(o.Id,
            o.CustomerId,
            o.OrderDate,
            o.Status.ToString(),
            o.TotalAmount,
            o.Items.Select(i => new OrderItemDto(
                i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.LineTotal))
             .ToList()
             .AsReadOnly());
}
