using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Ch05.Domain.Entities;

namespace ShopOnline.Ch05.Infrastructure;

/// <summary>
/// DbContext la cong duy nhat toi database. Cau hinh bang Fluent API
/// de Domain sach (khong co DataAnnotations danh cho storage).
/// </summary>
public sealed class ShopOnlineDbContext(DbContextOptions<ShopOnlineDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity them cac bang AspNetUsers/Roles/Claims...
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RefreshToken>(b =>
        {
            b.ToTable("refresh_tokens");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.TokenHash).IsUnique(); // chi luu hash, khong luu token that
        });

        modelBuilder.Entity<CheckIn>(b =>
        {
            b.ToTable("check_ins");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.OrderId).IsUnique();  // database cung chan check-in trung
        });

        modelBuilder.Entity<Product>(b =>
        {
            b.ToTable("products");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(150).IsRequired();
            b.Property(x => x.Description).HasMaxLength(300);
            b.Property(x => x.Price).HasPrecision(18, 2);
            b.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Customer>(b =>
        {
            b.ToTable("customers");
            b.HasKey(x => x.Id);
            b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            b.Property(x => x.Email).HasMaxLength(200).IsRequired();
            b.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Order>(b =>
        {
            b.ToTable("orders");
            b.HasKey(x => x.Id);
            b.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(b =>
        {
            b.ToTable("order_items");
            b.HasKey(x => x.Id);
            b.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.HasIndex(x => new { x.OrderId, x.ProductId });
        });
    }
}

public static class ShopOnlineSeed
{
    /// <summary>Seed khong nhan doi khi chay lai nhieu lan.</summary>
    public static async Task SeedAsync(
        this ShopOnlineDbContext db, CancellationToken ct = default)
    {
        if (await db.Products.AnyAsync(ct))
            return;

        db.Products.AddRange(
            Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, 20),
            Product.Create("Hoa tulip vang", "Bo 10 bong", 320_000m, 15),
            Product.Create("Hoa cam tu cau", "Chau nho, de ban lam viec", 180_000m, 8));

        await db.SaveChangesAsync(ct);
    }
}
