# Bài tập Ch04 — EF Core, PostgreSQL, Repository & Unit of Work

Chủ đề **ShopOnline** tiếp nối Ch01 (web bán hoa), Ch02 (refactor SOLID) và Ch03 (Clean Architecture + API).

## 1. EF Core & cơ sở dữ liệu

`ShopOnlineDbContext` có 4 `DbSet`: `Products`, `Customers`, `Orders`, `OrderItems`.
Cấu hình bằng **Fluent API** trong `OnModelCreating` để Domain sạch (không dùng DataAnnotations storage).

3 ràng buộc tiêu biểu:

| Entity | Ràng buộc | Mục đích |
|--------|-----------|----------|
| `Product` | `Name` `HasMaxLength(150).IsRequired()` + **unique index** | Tên sản phẩm không trùng, kể cả 2 request cùng lúc |
| `Customer` | `Email` unique index + `Phone` max 20 | Chặn email trùng ở database |
| `Order`/`OrderItem` | FK `OrderId` **Cascade**, index `(OrderId, ProductId)` | Xóa đơn thì xóa dòng; truy vấn nhanh |

```csharp
b.HasIndex(x => x.Name).IsUnique();                       // products
b.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId)
 .OnDelete(DeleteBehavior.Cascade);                       // orders
b.HasIndex(x => new { x.OrderId, x.ProductId });          // order_items
```

### Migration & seeding

- Migration **`Init`** sinh bằng công cụ, **không sửa tay**:
  `dotnet ef migrations add Init --project src/ShopOnline.Ch04.Infrastructure --startup-project src/ShopOnline.Ch04.Infrastructure`
  (dùng `IDesignTimeDbContextFactory`, không cần DB chạy). File migration dùng kiểu PostgreSQL `uuid`, `numeric(18,2)`, `timestamp with time zone`.
- `SeedAsync()` thêm 3 sản phẩm; **kiểm tra `AnyAsync` trước** nên chạy lại nhiều lần không nhân đôi.
- Khi chạy: Development tự `MigrateAsync()` (PostgreSQL) hoặc `EnsureCreatedAsync()` (SQLite demo) rồi `SeedAsync()`.

### PostgreSQL / Docker

`docker-compose.yml` (postgres:16-alpine, healthcheck `pg_isready`):

```bash
docker compose up -d postgres
```

Đổi API sang PostgreSQL chỉ bằng connection string (một dòng/DI):

```powershell
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=shoponline;Username=postgres;Password=secret'
```

> Máy hiện tại không có Docker/PostgreSQL nên bản demo chạy SQLite (`Data Source=shoponline-ch04.db`).
> Code và migration PostgreSQL vẫn đầy đủ để chạy thật khi có DB.

## 2. Repository & Unit of Work

- Domain khai báo `IProductRepository`, `ICustomerRepository`, `IOrderRepository`, `IUnitOfWork`;
  Infrastructure cài bằng EF Core. Application **không có chữ `DbContext`**.
- `Add/Update/Remove` **chỉ ghi nhớ** vào DbContext; `IUnitOfWork.SaveChangesAsync(ct)` mới lưu —
  handler gọi **đúng một lần** ở cuối (một giao dịch: lưu hết hoặc rollback hết).
- `DbContext`, repository, UoW, handler đều đăng ký **Scoped** (một request một bản).
  Không để Singleton giữ DbContext (captive dependency).
- Toàn chuỗi `async`/`await` + `CancellationToken`: Controller → Handler → Repository → EF Core → Npgsql.
  Không dùng `.Result`, `.Wait()`, không quên truyền `ct`.

| Tình huống | Chọn |
|-----------|------|
| Entity có luật, cần test Moq | Repository riêng |
| Lọc + phân trang dùng nhiều nơi | Gói thành `SearchAsync` trên repository |
| Chỉ cần kiểm tra tồn tại | `ExistsAsync`/`AnyAsync`, không tải object |
| Báo cáo JOIN/GROUP BY | Query Dapper riêng, không nhét vào repository |
| generic `IRepository<T>` chỉ bọc DbSet | Thừa — không dùng |

## 3. Dapper cho báo cáo

`DapperOrderReportQuery : IOrderReportQuery` (interface ở Application, cài ở Infrastructure):

```sql
SELECT p."Name" AS "ProductName", COUNT(oi."Id") AS "ItemsSold",
       COALESCE(SUM(oi."UnitPrice" * oi."Quantity"), 0) AS "Revenue"
FROM products p
LEFT JOIN order_items oi ON oi."ProductId" = p."Id"
GROUP BY p."Id", p."Name"
HAVING COUNT(oi."Id") >= @minItems
ORDER BY "ItemsSold" DESC, "ProductName"
```

- `LEFT JOIN` để sản phẩm chưa bán vẫn có dòng; dùng **tham số `@minItems`**, tuyệt đối không nối chuỗi.
- Lấy kết nối từ `db.Database.GetDbConnection()`; `CommandDefinition` nhận `CancellationToken`.
