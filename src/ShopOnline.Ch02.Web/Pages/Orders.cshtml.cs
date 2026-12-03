using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopOnline.Ch02.App.Abstractions;
using ShopOnline.Ch02.App.Services;
using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.Web.Pages;

public class OrdersModel : PageModel
{
    private readonly IOrderRepository _orders;
    private readonly ReportService _report;

    public OrdersModel(
        IOrderRepository orders,
        ReportService report,
        IEnumerable<IReportStrategy> strategies)
    {
        _orders = orders;
        _report = report;
        Strategies = strategies;
    }

    public IReadOnlyList<Order> Orders => _orders.GetAll();

    public IEnumerable<IReportStrategy> Strategies { get; }

    [BindProperty(SupportsGet = true)]
    public string? Format { get; set; }

    public string? Report { get; private set; }

    public void OnGet()
    {
        var strategy = Strategies.FirstOrDefault(s =>
            s.Name.Equals(Format, StringComparison.OrdinalIgnoreCase)) ?? Strategies.First();

        Format = strategy.Name;
        Report = _report.Generate(Orders, strategy);
    }
}
