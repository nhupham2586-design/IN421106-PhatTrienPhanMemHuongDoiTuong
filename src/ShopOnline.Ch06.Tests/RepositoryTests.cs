using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Infrastructure;

namespace ShopOnline.Ch06.Tests;

/// <summary>Repository that chay that voi SQLite in-memory - khong can PostgreSQL.</summary>
public class RepositoryTests
{
    private static ShopOnlineDbContext NewContext(out SqliteConnection connection)
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<ShopOnlineDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new ShopOnlineDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task SearchAsync_WithPaginationAndFilter_ReturnsCorrectPageAndTotal()
    {
        // Arrange
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<ShopOnlineDbContext>()
            .UseSqlite(connection).Options;
        using var db = new ShopOnlineDbContext(options);
        db.Database.EnsureCreated();
        await db.SeedAsync();

        var repo = new EfProductRepository(db);

        // Act
        var all = await repo.SearchAsync(null, 0, 2);
        var filtered = await repo.SearchAsync("tulip", 0, 10);

        // Assert
        Assert.Equal(3, all.TotalCount);
        Assert.Equal(2, all.Items.Count);
        Assert.Single(filtered.Items);
        Assert.Equal("Hoa tulip vang", filtered.Items[0].Name);
    }

    [Fact]
    public async Task SeedAsync_WhenRunTwice_DoesNotDuplicateData()
    {
        using var db = NewContext(out _);
        await db.SeedAsync();
        await db.SeedAsync();
        Assert.Equal(3, await db.Products.CountAsync());
    }

    [Fact]
    public async Task UniqueIndex_RejectsDuplicateProductName()
    {
        using var db = NewContext(out _);
        db.Products.Add(Product.Create("Hoa hong do", "", 100m, 1));
        db.Products.Add(Product.Create("Hoa hong do", "", 200m, 2));

        // Database la chot chan cuoi (slide 4.4)
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task DapperReport_WithLeftJoinAndGroupBy_ReturnsSummary()
    {
        using var db = NewContext(out _);
        var product = Product.Create("Hoa hong do", "", 250_000m, 5);
        var customer = Customer.Create("Nguyen Van A", "a@dthu.edu.vn", "09");
        db.Products.Add(product);
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        var order = Order.Create(customer.Id, CartWith(product));
        db.Orders.Add(order);   // EF se them luon OrderItem qua navigation Items
        await db.SaveChangesAsync();

        var query = new DapperOrderReportQuery(db);
        var rows = await query.GetSummaryAsync(minItems: 1);

        Assert.Single(rows);
        Assert.Equal("Hoa hong do", rows[0].ProductName);
        Assert.Equal(1, rows[0].ItemsSold);
        Assert.Equal(500_000m, rows[0].Revenue);
    }

    private static Cart CartWith(Product product)
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(product, 2);
        return cart;
    }
}
