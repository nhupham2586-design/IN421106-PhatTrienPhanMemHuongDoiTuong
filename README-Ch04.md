# Chương 4 — ShopOnline: EF Core, PostgreSQL & Full API

Bài tập cuối Chương 4 môn **IN4211** (HĐ1.3). Đề bài: `IN4211-ch04-ung-dung-dotnet.pdf`.
Phát triển tiếp chủ đề **ShopOnline** từ Ch01 (web), Ch02 (SOLID/pattern) và Ch03 (Clean Architecture + API).

Nhánh `Chương-4` tách từ `main`; solution riêng, không ảnh hưởng PR #1–#4.

## 1. Rubric

| Nhiệm vụ | Điểm | Vị trí |
|----------|------|--------|
| EF Core, PostgreSQL: Fluent API, migration `Init`, `SeedAsync`, docker-compose | 20 | `Infrastructure/ShopOnlineDbContext.cs`, `Migrations/`, `docker-compose.yml` |
| Repository, Unit of Work, async + CancellationToken, 2 câu trả lời thiết kế | 15 | `docs/ch04/01-ef-core-and-db.md`, `EfRepositories.cs` |
| CRUD, DTO, validation, phân trang | 25 | `Controllers/`, `Application/Dtos/`, `Application/Products/` |
| Đặt hàng: 404 → 409 → 400, hủy, 4+ test Moq | 15 | `Application/Orders/`, `Tests/OrderHandlerTests.cs` |
| Dapper báo cáo SQL thuần, LEFT JOIN/GROUP BY, tham số | 10 | `Infrastructure/DapperOrderReportQuery.cs` |
| Lỗi toàn cục, ProblemDetails, Serilog log có cấu trúc | 15 | `API/GlobalExceptionHandler.cs`, `appsettings.json` |

### Cấu trúc 5 project

```text
ShopOnline.Ch04.slnx
├── src/ShopOnline.Ch04.Domain/         # entity, IRepository, IUnitOfWork, exception
├── src/ShopOnline.Ch04.Application/    # command/query/handler, DTO, mapping
├── src/ShopOnline.Ch04.Infrastructure/ # DbContext, EF repositories, UoW, Dapper, Migrations/
├── src/ShopOnline.Ch04.API/            # controller mỏng, DI, Swagger, GlobalExceptionHandler
└── src/ShopOnline.Ch04.Tests/          # xUnit + Moq + SQLite in-memory
docs/ch04/{01-ef-core-and-db.md,02-api-and-tests.md,swagger-ui.png,dotnet-test.png}
docker-compose.yml
```

## 2. Chạy

Visual Studio: mở `ShopOnline.Ch04.slnx` → startup `ShopOnline.Ch04.API` → **F5**.

```powershell
dotnet build ShopOnline.Ch04.slnx
dotnet test  ShopOnline.Ch04.slnx       # Passed 11/11
dotnet run --project src/ShopOnline.Ch04.API --launch-profile http
```

API: **http://localhost:5008**, Swagger: **http://localhost:5008/swagger**.

Mặc định dùng **SQLite** (`shoponline-ch04.db`) để demo không cần DB server. Đổi sang PostgreSQL thật:

```powershell
docker compose up -d postgres
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=shoponline;Username=postgres;Password=secret'
dotnet run --project src/ShopOnline.Ch04.API    # tu MigrateAsync() + SeedAsync()
```

Chi tiết endpoint/status code, DTO, validation, ProblemDetails, test: [`docs/ch04/02-api-and-tests.md`](docs/ch04/02-api-and-tests.md).

![Swagger UI](docs/ch04/swagger-ui.png)
![Kết quả dotnet test](docs/ch04/dotnet-test.png)

## 3. Git

Nhánh `Chương-4`, commit theo `type(scope): subject`, `git rebase origin/main`, push, mở PR
tiêu đề **"Chương 4"** về `main`, mô tả what/why/how to test kèm ảnh Swagger + test.
Giữ PR mở chờ review; các PR #1–#4 giữ nguyên.

> Git không cho dấu cách trong tên nhánh nên dùng `Chương-4`; tiêu đề PR là `Chương 4`.
