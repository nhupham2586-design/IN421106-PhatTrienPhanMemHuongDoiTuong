using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;

namespace ShopOnline.Ch03.Application.Products;

// Command = lệnh ghi, Query = câu hỏi đọc (slide 3.1.9)
public record CreateProductCommand(string Name, string Description, decimal Price, int Stock);
public record DeleteProductCommand(Guid Id);
public record GetProductsQuery();
public record GetProductByIdQuery(Guid Id);

/// <summary>Use case tạo sản phẩm: kiểm tra đầu vào → tạo entity → nhờ kho lưu.</summary>
public sealed class CreateProductCommandHandler
{
    private readonly IProductRepository _repository;

    public CreateProductCommandHandler(IProductRepository repository) => _repository = repository;

    public async Task<Product> HandleAsync(
        CreateProductCommand command, CancellationToken ct = default)
    {
        // Kiem tra o Application (slide 3.4.7), khong dat trong controller.
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Tên sản phẩm không được để trống", nameof(command));
        if (command.Name.Trim().Length > 50)
            throw new ArgumentException("Tên sản phẩm tối đa 50 ký tự", nameof(command));
        if (command.Price <= 0)
            throw new ArgumentOutOfRangeException(nameof(command), "Giá phải lớn hơn 0");
        if (command.Stock < 0)
            throw new ArgumentOutOfRangeException(nameof(command), "Tồn kho không được âm");

        var product = Product.Create(
            command.Name.Trim(),
            command.Description?.Trim() ?? string.Empty,
            command.Price,
            command.Stock);

        await _repository.AddAsync(product, ct);
        return product;
    }
}

public sealed class GetProductsQueryHandler
{
    private readonly IProductRepository _repository;

    public GetProductsQueryHandler(IProductRepository repository) => _repository = repository;

    public Task<IReadOnlyList<Product>> HandleAsync(
        GetProductsQuery query, CancellationToken ct = default) =>
        _repository.GetAllAsync(ct);
}

public sealed class GetProductByIdQueryHandler
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository) => _repository = repository;

    public Task<Product?> HandleAsync(
        GetProductByIdQuery query, CancellationToken ct = default) =>
        _repository.GetByIdAsync(query.Id, ct);
}

public sealed class DeleteProductCommandHandler
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository) => _repository = repository;

    public async Task HandleAsync(DeleteProductCommand command, CancellationToken ct = default)
    {
        var deleted = await _repository.DeleteAsync(command.Id, ct);
        if (!deleted)
            throw new KeyNotFoundException($"Không tìm thấy sản phẩm {command.Id}");
    }
}
