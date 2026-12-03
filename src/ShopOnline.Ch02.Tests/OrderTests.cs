using ShopOnline.Ch02.Domain.Entities;
using Xunit;

namespace ShopOnline.Ch02.Tests;

public class OrderTests
{
    private static Cart CartWithOneProduct()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(Product.Create("Hoa hong do", "", 250_000m, 5), 2);
        return cart;
    }

    [Fact]
    public void Create_FromEmptyCart_ThrowsInvalidOperationException()
    {
        // Arrange
        var emptyCart = Cart.Create(Guid.NewGuid());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => Order.Create(Guid.NewGuid(), emptyCart));
    }

    [Fact]
    public void Create_FromCart_SetsPendingStatusAndCopiesItems()
    {
        // Arrange
        var cart = CartWithOneProduct();

        // Act
        var order = Order.Create(Guid.NewGuid(), cart);

        // Assert
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(500_000m, order.TotalAmount);
    }

    [Fact]
    public void MarkPaid_FromPending_ChangesStatusToPaid()
    {
        // Arrange
        var order = Order.Create(Guid.NewGuid(), CartWithOneProduct());

        // Act
        order.MarkPaid();

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Cancel_AfterCompleted_ThrowsInvalidOperationException()
    {
        // Arrange
        var order = Order.Create(Guid.NewGuid(), CartWithOneProduct());
        order.MarkPaid();
        order.Ship();
        order.Complete();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(order.Cancel);
    }
}
