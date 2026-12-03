using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch06.Application.Customers;
using ShopOnline.Ch06.Application.Dtos;

namespace ShopOnline.Ch06.API.Controllers;

[ApiController]
[Authorize]
[Route("api/customers")]
public sealed class CustomersController(
    CreateCustomerCommandHandler create,
    GetCustomerByIdQueryHandler getById) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        var dto = await create.HandleAsync(new CreateCustomerCommand(
            request.FullName, request.Email, request.Phone), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await getById.HandleAsync(new GetCustomerByIdQuery(id), ct));
}

public sealed class CreateCustomerRequest
{
    [Required, StringLength(150)] public string FullName { get; init; } = string.Empty;
    [Required, EmailAddress] public string Email { get; init; } = string.Empty;
    [Required, StringLength(20)] public string Phone { get; init; } = string.Empty;
}
