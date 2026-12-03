using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch05.Application.Dtos;
using ShopOnline.Ch05.Application.Orders;

namespace ShopOnline.Ch05.API.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public sealed class OrdersController(
    GetOrdersQueryHandler getOrders,
    GetOrderByIdQueryHandler getById,
    CreateOrderCommandHandler create,
    CancelOrderCommandHandler cancel) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? customerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default) =>
        Ok(await getOrders.HandleAsync(new GetOrdersQuery(customerId, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await getById.HandleAsync(new GetOrderByIdQuery(id), ct));

    /// <summary>POST api/orders → 201 / 404 / 409 / 400 (deu ra ProblemDetails).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var dto = await create.HandleAsync(new CreateOrderCommand(
            request.CustomerId, request.ProductId, request.Quantity), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>Huy don: chi doi Status thanh Cancelled roi SaveChanges mot lan.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct) =>
        Ok(await cancel.HandleAsync(new CancelOrderCommand(id), ct));
}

public sealed class CreateOrderRequest
{
    [Required] public Guid CustomerId { get; init; }
    [Required] public Guid ProductId { get; init; }

    [Range(1, 10000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public int Quantity { get; init; }
}
