using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Services;

/// <summary>
/// STRATEGY: ReportService không biết định dạng; đổi strategy là đổi cách render.
/// Thêm định dạng mới không phải sửa class này (OCP).
/// </summary>
public sealed class ReportService
{
    public string Generate(IReadOnlyList<Order> orders, IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        return strategy.Render(orders);
    }
}
