using Microsoft.EntityFrameworkCore;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Domain.Interfaces;

namespace ShopOnline.Ch06.Infrastructure;

/// <summary>Repository chi them/xoa/sua trong bo nho; khong tu SaveChanges.</summary>
public sealed class EfProductRepository(ShopOnlineDbContext db) : IProductRepository
{
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchAsync(
        string? search, int skip, int take, CancellationToken ct = default)
    {
        // Ghap IQueryable truoc, ToListAsync moi gui SQL (slide 4.4)
        IQueryable<Product> query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Skip(skip).Take(take).ToListAsync(ct);
        return (items.AsReadOnly(), total);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);   // tracked: de Update hoat dong

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        db.Products.AnyAsync(p => p.Id == id, ct);

    public void Add(Product product) => db.Products.Add(product);
    public void Update(Product product) => db.Products.Update(product);
    public void Remove(Product product) => db.Products.Remove(product);
}

public sealed class EfCustomerRepository(ShopOnlineDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        db.Customers.AnyAsync(c => c.Id == id, ct);

    public void Add(Customer customer) => db.Customers.Add(customer);
}

public sealed class EfOrderRepository(ShopOnlineDbContext db) : IOrderRepository
{
    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(
        Guid? customerId, int skip, int take, CancellationToken ct = default)
    {
        IQueryable<Order> query = db.Orders.AsNoTracking().Include(o => o.Items);
        if (customerId is not null)
            query = query.Where(o => o.CustomerId == customerId);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(o => o.OrderDate).ThenBy(o => o.Id)
            .Skip(skip).Take(take).ToListAsync(ct);
        return (items.AsReadOnly(), total);
    }

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<int> CountActiveAsync(
        Guid customerId, Guid productId, CancellationToken ct = default) =>
        (from item in db.OrderItems
         join order in db.Orders on item.OrderId equals order.Id
         where order.CustomerId == customerId
               && order.Status != OrderStatus.Cancelled
               && item.ProductId == productId
         select item).CountAsync(ct);

    public void Add(Order order) => db.Orders.Add(order);
    public void Remove(Order order) => db.Orders.Remove(order);
}

/// <summary>DbContext da la Unit of Work; chi che sau interface cho Application.</summary>
public sealed class EfUnitOfWork(ShopOnlineDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
