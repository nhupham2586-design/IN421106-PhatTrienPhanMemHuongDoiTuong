using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ShopOnline.Ch05.Application.Orders;
using ShopOnline.Ch05.Domain.Entities;
using ShopOnline.Ch05.Domain.Exceptions;
using ShopOnline.Ch05.Domain.Interfaces;

namespace ShopOnline.Ch05.Tests;

/// <summary>Luat nghiep vu cua handler test bang Moq - khong can database.</summary>
public class OrderHandlerTests
{
    private static (Mock<ICustomerRepository> Customers, Mock<IProductRepository> Products,
        Mock<IOrderRepository> Orders, Mock<IUnitOfWork> Uow, CreateOrderCommandHandler Handler)
    Setup(Customer customer, Product product, int activeOrders = 0)
    {
        var customers = new Mock<ICustomerRepository>();
        var products = new Mock<IProductRepository>();
        var orders = new Mock<IOrderRepository>();
        var uow = new Mock<IUnitOfWork>();

        customers.Setup(r => r.GetByIdAsync(customer.Id, default)).ReturnsAsync(customer);
        products.Setup(r => r.GetByIdAsync(product.Id, default)).ReturnsAsync(product);
        orders.Setup(r => r.CountActiveAsync(customer.Id, product.Id, default))
            .ReturnsAsync(activeOrders);

        var handler = new CreateOrderCommandHandler(
            customers.Object, products.Object, orders.Object, uow.Object,
            NullLogger<CreateOrderCommandHandler>.Instance);
        return (customers, products, orders, uow, handler);
    }

    private static Customer NewCustomer() =>
        Customer.Create("Nguyen Van A", "a@dthu.edu.vn", "0909123456");

    private static Product NewProduct(int stock = 5) =>
        Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, stock);

    [Fact]
    public async Task CreateOrder_WithValidData_ReturnsPendingOrderAndSavesOnce()
    {
        // Arrange
        var customer = NewCustomer();
        var product = NewProduct();
        var (_, _, _, uow, handler) = Setup(customer, product);

        // Act
        var result = await handler.HandleAsync(
            new CreateOrderCommand(customer.Id, product.Id, 2));

        // Assert
        Assert.Equal("Pending", result.Status);
        Assert.Equal(500_000m, result.TotalAmount);
        Assert.Equal(3, product.Stock);
        uow.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_WhenAlreadyOrdered_ThrowsConflictAndNeverSaves()
    {
        // Arrange - license dieu kiem tra thu tu: 404 -> 409 -> 400
        var customer = NewCustomer();
        var product = NewProduct();
        var (_, _, _, uow, handler) = Setup(customer, product, activeOrders: 1);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new CreateOrderCommand(customer.Id, product.Id, 1)));
        uow.Verify(x => x.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateOrder_WhenOutOfStock_ThrowsBusinessRuleException()
    {
        // Arrange
        var customer = NewCustomer();
        var product = NewProduct(stock: 1);
        var (_, _, _, uow, handler) = Setup(customer, product);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.HandleAsync(new CreateOrderCommand(customer.Id, product.Id, 9)));
        uow.Verify(x => x.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateOrder_WhenCustomerMissing_ThrowsNotFoundException()
    {
        // Arrange
        var customer = NewCustomer();
        var product = NewProduct();
        var (customers, _, _, _, _) = Setup(customer, product);
        customers.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Customer?)null);
        var handler = new CreateOrderCommandHandler(customers.Object,
            new Mock<IProductRepository>().Object, new Mock<IOrderRepository>().Object,
            new Mock<IUnitOfWork>().Object, NullLogger<CreateOrderCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new CreateOrderCommand(Guid.NewGuid(), product.Id, 1)));
    }

    [Fact]
    public async Task CancelOrder_WhenCompleted_ThrowsBusinessRuleException()
    {
        // Arrange
        var order = Order.Create(Guid.NewGuid(), CartWithOneProduct());
        order.MarkPaid();
        order.Ship();
        order.Complete();
        var orders = new Mock<IOrderRepository>();
        orders.Setup(r => r.GetByIdAsync(order.Id, default)).ReturnsAsync(order);
        var handler = new CancelOrderCommandHandler(
            orders.Object, new Mock<IUnitOfWork>().Object,
            NullLogger<CancelOrderCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.HandleAsync(new CancelOrderCommand(order.Id)));
    }

    private static Cart CartWithOneProduct()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(NewProduct(), 1);
        return cart;
    }
}
