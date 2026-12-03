using Microsoft.AspNetCore.Mvc;
using ShopOnline.Ch03.Application.Products;
using ShopOnline.Ch03.Domain.Entities;

namespace ShopOnline.Ch03.API.Controllers;

/// <summary>
/// Controller MONG: nhan request, goi handler, chon status code.
/// Khong kiem tra business, khong gọi DB, khong tự new repository.
/// </summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly GetProductsQueryHandler _getProducts;
    private readonly GetProductByIdQueryHandler _getProductById;
    private readonly CreateProductCommandHandler _createProduct;
    private readonly DeleteProductCommandHandler _deleteProduct;

    public ProductsController(
        GetProductsQueryHandler getProducts,
        GetProductByIdQueryHandler getProductById,
        CreateProductCommandHandler createProduct,
        DeleteProductCommandHandler deleteProduct)
    {
        _getProducts = getProducts;
        _getProductById = getProductById;
        _createProduct = createProduct;
        _deleteProduct = deleteProduct;
    }

    /// <summary>GET api/products → 200 (co the tra mang rong).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Product>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _getProducts.HandleAsync(new GetProductsQuery(), ct));

    /// <summary>GET api/products/{id} → 200 neu co, 404 neu khong.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var product = await _getProductById.HandleAsync(new GetProductByIdQuery(id), ct);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>POST api/products → 201 kem Location, 400 neu du lieu sai.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request, CancellationToken ct)
    {
        try
        {
            var command = new CreateProductCommand(
                request.Name, request.Description, request.Price, request.Stock);
            var product = await _createProduct.HandleAsync(command, ct);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>DELETE api/products/{id} → 204, 404 neu khong co.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await _deleteProduct.HandleAsync(new DeleteProductCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

public sealed record CreateProductRequest(string Name, string Description, decimal Price, int Stock);
