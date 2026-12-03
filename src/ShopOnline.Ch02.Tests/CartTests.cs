using ShopOnline.Ch02.Domain.Entities;
using Xunit;

namespace ShopOnline.Ch02.Tests;

public class CartTests
{
    [Fact]
    public void AddItem_WithValidProduct_AddsItemAndComputesTotal()
    {
        // Arrange
        var cart = Cart.Create(Guid.NewGuid());
        var product = Product.Create("Hoa hong do", "", 250_000m, 10);

        // Act
        cart.AddItem(product, 2);

        // Assert
        Assert.Single(cart.Items);
        Assert.Equal(2, cart.ItemCount);
        Assert.Equal(500_000m, cart.TotalAmount);
    }

    [Fact]
    public void AddItem_ExceedingStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var cart = Cart.Create(Guid.NewGuid());
        var product = Product.Create("Hoa hong do", "", 250_000m, 3);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cart.AddItem(product, 4));
    }

    [Fact]
    public void RemoveItem_WithUnknownProduct_ThrowsInvalidOperationException()
    {
        // Arrange
        var cart = Cart.Create(Guid.NewGuid());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cart.RemoveItem(Guid.NewGuid()));
    }
}
