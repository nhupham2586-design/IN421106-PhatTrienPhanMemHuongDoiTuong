using Moq;
using ShopOnline.Ch03.Application.Products;
using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;
using Xunit;

namespace ShopOnline.Ch03.Tests;

/// <summary>
/// Unit test cho l Application - thay repo that bang Mock (slide 3.5).
/// Khong can database, khong can chay web.
/// </summary>
public class ProductHandlerTests
{
    [Fact]
    public async Task CreateProduct_WithValidName_ReturnsCreatedProductAndSavesOnce()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand("Hoa hong do", "Bo 12 bong", 250_000m, 20);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.Equal("Hoa hong do", result.Name);
        Assert.NotEqual(Guid.Empty, result.Id);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Product>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateProduct_WithEmptyName_ThrowsArgumentExceptionAndNeverSaves()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand("", "Mo ta", 100m, 1);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Product>(), default), Times.Never);
    }

    [Fact]
    public async Task GetProductById_WhenIdExists_ReturnsCorrectProduct()
    {
        // Arrange - Setup: dặn mock trả về sản phẩm đã chuẩn bị
        var product = Product.Create("Tech product", "Mo ta", 100m, 5);
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(product.Id, default)).ReturnsAsync(product);
        var handler = new GetProductByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetProductByIdQuery(product.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result!.Id);
    }

    [Fact]
    public async Task GetProductById_WhenIdMissing_ReturnsNull()
    {
        // Arrange - self-written test (slide 3.5.5)
        var id = Guid.NewGuid();
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Product?)null);
        var handler = new GetProductByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetProductByIdQuery(id));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteProduct_WhenIdMissing_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Guid>(), default)).ReturnsAsync(false);
        var handler = new DeleteProductCommandHandler(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(new DeleteProductCommand(Guid.NewGuid())));
    }
}
