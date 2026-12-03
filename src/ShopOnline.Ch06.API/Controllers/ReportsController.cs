using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch06.Application.Dtos;
using ShopOnline.Ch06.Application.Orders;

namespace ShopOnline.Ch06.API.Controllers;

/// <summary>Bao cao Dapper: SQL thuần voi LEFT JOIN / GROUP BY / tham so.</summary>
[ApiController]
[Authorize]
[Route("api/reports")]
public sealed class ReportsController(GetOrderReportQueryHandler handler) : ControllerBase
{
    [HttpGet("orders")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderReportRow>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int minItems = 1, CancellationToken ct = default) =>
        Ok(await handler.HandleAsync(minItems, ct));
}
