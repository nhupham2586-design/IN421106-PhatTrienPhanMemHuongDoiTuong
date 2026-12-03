using Moq;
using ShopOnline.Ch03.Application.Orders;
using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;
using Xunit;

namespace ShopOnline.Ch03.Tests;

public class OrderHandlerTests
{
    [Fact]
    public async Task CreateOrder_WhenProductMissing_ThrowsKeyNotFoundExceptionAndNeverSaves()
    {
        // Arrange
        var productRepo = new Mock<IProductRepository>();
        var orderRepo = new Mock<IOrderRepository>();
        productRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Product?)null);
        var handler = new CreateOrderCommandHandler(productRepo.Object, orderRepo.Object);
        var command = new CreateOrderCommand(
            "Nguyen Van A", "a@dthu.edu.vn", "0909123456", Guid.NewGuid(), 1);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(command));
        orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateOrder_WithValidProduct_ReturnsPendingOrderAndSaves()
    {
        // Arrange
        var product = Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, 5);
        var productRepo = new Mock<IProductRepository>();
        var orderRepo = new Mock<IOrderRepository>();
        productRepo.Setup(r => r.GetByIdAsync(product.Id, default)).ReturnsAsync(product);
        var handler = new CreateOrderCommandHandler(productRepo.Object, orderRepo.Object);
        var command = new CreateOrderCommand(
            "Nguyen Van A", "a@dthu.edu.vn", "0909123456", product.Id, 2);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Equal(500_000m, result.TotalAmount);
        Assert.Equal(3, product.Stock);
        orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), default), Times.Once);
        productRepo.Verify(r => r.UpdateAsync(It.IsAny<Product>(), default), Times.Once);
    }
}
