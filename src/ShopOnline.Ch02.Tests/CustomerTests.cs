using ShopOnline.Ch02.Domain.Entities;
using Xunit;

namespace ShopOnline.Ch02.Tests;

public class CustomerTests
{
    [Fact]
    public void Create_WithInvalidEmail_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => Customer.Create("Nguyen Van A", "email-khong-hop-le", "0909123456");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Suspend_ThenIsActiveFalseAndSecondSuspendThrows()
    {
        // Arrange
        var customer = Customer.Create("Nguyen Van A", "a@dthu.edu.vn", "0909123456");
        Assert.True(customer.IsActive());

        // Act
        customer.Suspend();

        // Assert
        Assert.False(customer.IsActive());
        Assert.Throws<InvalidOperationException>(customer.Suspend);
    }
}
