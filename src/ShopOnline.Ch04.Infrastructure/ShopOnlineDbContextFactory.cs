using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShopOnline.Ch04.Infrastructure;

/// <summary>
/// Design-time factory: dotnet-ef tao migration PostgreSQL ma Khong can chay API,
/// khong can DB server. Connection string co the ghi de bang bien moi truong.
/// </summary>
public sealed class ShopOnlineDbContextFactory : IDesignTimeDbContextFactory<ShopOnlineDbContext>
{
    public ShopOnlineDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=shoponline;Username=postgres;Password=secret";

        var options = new DbContextOptionsBuilder<ShopOnlineDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new ShopOnlineDbContext(options);
    }
}
