using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch03.Application.Orders;
using ShopOnline.Ch03.Domain.Entities;

namespace ShopOnline.Ch03.API.Controllers;

/// <summary>Nhom endpoint BONUS (+10 diem) — tuong tu MembersController cua EduHub.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly GetOrdersQueryHandler _getOrders;
    private readonly GetOrderByIdQueryHandler _getOrderById;
    private readonly CreateOrderCommandHandler _createOrder;

    public OrdersController(
        GetOrdersQueryHandler getOrders,
        GetOrderByIdQueryHandler getOrderById,
        CreateOrderCommandHandler createOrder)
    {
        _getOrders = getOrders;
        _getOrderById = getOrderById;
        _createOrder = createOrder;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Order>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _getOrders.HandleAsync(new GetOrdersQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await _getOrderById.HandleAsync(new GetOrderByIdQuery(id), ct);
        return order is null ? NotFound() : Ok(order);
    }

    /// <summary>POST api/orders → 201 / 400 (sai du lieu) / 404 (khong co san pham) / 409 (het hang).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        try
        {
            var command = new CreateOrderCommand(
                request.CustomerName, request.Email, request.Phone,
                request.ProductId, request.Quantity);
            var order = await _createOrder.HandleAsync(command, ct);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}

public sealed record CreateOrderRequest(
    string CustomerName, string Email, string Phone, Guid ProductId, int Quantity);
