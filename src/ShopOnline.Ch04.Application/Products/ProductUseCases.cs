using Microsoft.Extensions.Logging;
using ShopOnline.Ch04.Application.Dtos;
using ShopOnline.Ch04.Domain.Entities;
using ShopOnline.Ch04.Domain.Exceptions;
using ShopOnline.Ch04.Domain.Interfaces;

namespace ShopOnline.Ch04.Application.Products;

public record GetProductsQuery(string? Search, int Page, int PageSize);
public record GetProductByIdQuery(Guid Id);
public record CreateProductCommand(string Name, string Description, decimal Price, int Stock);
public record UpdateProductCommand(
    Guid Id, string Name, string Description, decimal Price, int Stock, bool IsActive);
public record DeleteProductCommand(Guid Id);

public sealed class GetProductsQueryHandler(
    IProductRepository products)
{
    public async Task<PagedResult<ProductDto>> HandleAsync(
        GetProductsQuery query, CancellationToken ct = default)
    {
        // Chuan hoa phan trang o mot cho (slide 4.4)
        var page = PageRequest.Of(query.Page, query.PageSize);
        var (items, total) = await products.SearchAsync(
            query.Search, page.Skip, page.PageSize, ct);

        return new PagedResult<ProductDto>(
            items.Select(p => p.ToDto()).ToList().AsReadOnly(),
            total, page.Page, page.PageSize);
    }
}

public sealed class GetProductByIdQueryHandler(IProductRepository products)
{
    public async Task<ProductDto> HandleAsync(
        GetProductByIdQuery query, CancellationToken ct = default)
    {
        var product = await products.GetByIdAsync(query.Id, ct)
            ?? throw new NotFoundException("Sản phẩm không tồn tại.");
        return product.ToDto();
    }
}

public sealed class CreateProductCommandHandler(
    IProductRepository products,
    IUnitOfWork uow,
    ILogger<CreateProductCommandHandler> logger)
{
    public async Task<ProductDto> HandleAsync(
        CreateProductCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length > 150)
            throw new BusinessRuleException("Tên sản phẩm không hợp lệ.");
        if (command.Price <= 0)
            throw new BusinessRuleException("Giá phải lớn hơn 0.");
        if (command.Stock < 0)
            throw new BusinessRuleException("Tồn kho không được âm.");

        var product = Product.Create(
            command.Name.Trim(), command.Description?.Trim() ?? string.Empty,
            command.Price, command.Stock);

        products.Add(product);                 // chi ghi nho
        await uow.SaveChangesAsync(ct);         // luu MOT LAN
        logger.LogInformation("Da tao san pham {ProductId} ten {ProductName}",
            product.Id, product.Name);          // message template, khong noi chuoi

        return product.ToDto();
    }
}

public sealed class UpdateProductCommandHandler(
    IProductRepository products,
    IUnitOfWork uow,
    ILogger<UpdateProductCommandHandler> logger)
{
    public async Task<ProductDto> HandleAsync(
        UpdateProductCommand command, CancellationToken ct = default)
    {
        var product = await products.GetByIdAsync(command.Id, ct)
            ?? throw new NotFoundException("Sản phẩm không tồn tại.");

        product.UpdateDetails(command.Name, command.Description, command.Price);
        product.SetActive(command.IsActive);
        products.Update(product);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Da cap nhat san pham {ProductId}", product.Id);
        return product.ToDto();
    }
}

public sealed class DeleteProductCommandHandler(
    IProductRepository products,
    IUnitOfWork uow,
    ILogger<DeleteProductCommandHandler> logger)
{
    public async Task HandleAsync(DeleteProductCommand command, CancellationToken ct = default)
    {
        var product = await products.GetByIdAsync(command.Id, ct)
            ?? throw new NotFoundException("Sản phẩm không tồn tại.");

        products.Remove(product);
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Da xoa san pham {ProductId}", product.Id);
    }
}
