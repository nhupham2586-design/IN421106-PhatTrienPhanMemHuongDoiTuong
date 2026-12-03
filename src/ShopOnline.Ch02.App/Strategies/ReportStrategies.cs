using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Strategies;

/// <summary>STRATEGY 1: in báo cáo dạng bảng cho console.</summary>
public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<Order> orders) =>
        "Id        | Trang thai | Tong tien\n" +
        string.Join("\n", orders.Select(o =>
            $"{o.Id.ToString()[..8]} | {o.Status,-10} | {o.TotalAmount:N0} d"));
}

/// <summary>STRATEGY 2: cùng một dữ liệu, xuất CSV.</summary>
public sealed class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<Order> orders) =>
        "Id,Status,Total\n" +
        string.Join("\n", orders.Select(o => $"{o.Id},{o.Status},{o.TotalAmount}"));
}
