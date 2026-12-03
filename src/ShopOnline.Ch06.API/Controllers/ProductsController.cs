using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch06.Application.Dtos;
using ShopOnline.Ch06.Application.Products;

namespace ShopOnline.Ch06.API.Controllers;

[ApiController]
[Authorize]                 // chua dang nhap -> 401
[Route("api/products")]
public sealed class ProductsController(
    GetProductsQueryHandler getProducts,
    GetProductByIdQueryHandler getById,
    CreateProductCommandHandler create,
    UpdateProductCommandHandler update,
    DeleteProductCommandHandler delete) : ControllerBase
{
    /// <summary>GET api/products?search=hoa&amp;page=1&amp;pageSize=10 → 200 (phân trang).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default) =>
        Ok(await getProducts.HandleAsync(new GetProductsQuery(search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await getById.HandleAsync(new GetProductByIdQuery(id), ct));

    /// <summary>POST api/products → 201 kèm Location, 400 nếu sai (ProblemDetails).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var dto = await create.HandleAsync(new CreateProductCommand(
            request.Name, request.Description, request.Price, request.Stock), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct) =>
        Ok(await update.HandleAsync(new UpdateProductCommand(
            id, request.Name, request.Description, request.Price,
            request.Stock, request.IsActive), ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]   // Member -> 403
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await delete.HandleAsync(new DeleteProductCommand(id), ct);
        return NoContent();
    }
}

public class CreateProductRequest
{
    [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(300)]
    public string Description { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0.")]
    public decimal Price { get; init; }

    [Range(0, int.MaxValue)]
    public int Stock { get; init; }
}

public sealed class UpdateProductRequest : CreateProductRequest
{
    public bool IsActive { get; init; } = true;
}
