using ShopOnline.Ch02.Domain.Entities;
using Xunit;

namespace ShopOnline.Ch02.Tests;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ReturnsActiveProductWithNewId()
    {
        // Arrange
        const string name = "Hoa hong do";

        // Act
        var product = Product.Create(name, "Bo 12 bong", 250_000m, 20);

        // Assert
        Assert.Equal(name, product.Name);
        Assert.True(product.IsActive);
        Assert.NotEqual(Guid.Empty, product.Id);
    }

    [Fact]
    public void Create_WithZeroPrice_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var act = () => Product.Create("San pham X", "", 0m, 5);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(20, true)]   // bien: dung ton kho
    [InlineData(21, false)]  // bien: vuot ton kho
    public void CanSell_AtStockBoundary_ReturnsExpected(int quantity, bool expected)
    {
        // Arrange
        var product = Product.Create("San pham X", "", 1_000m, 20);

        // Act
        var result = product.CanSell(quantity);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReduceStock_BeyondStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = Product.Create("San pham X", "", 1_000m, 2);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => product.ReduceStock(3));
    }
}
