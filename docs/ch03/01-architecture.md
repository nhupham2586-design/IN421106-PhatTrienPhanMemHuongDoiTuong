# Bài tập Ch03 — Clean Architecture 4 lớp (ShopOnline)

Chủ đề tiếp nối **ShopOnline** từ Ch01 (web bán hoa) và Ch02 (refactor SOLID/pattern).
Đề bài: `IN4211-ch03-clean-arch-api.pdf` → Bài tập Ch03 — Skeleton (HĐ1.3).

## 1. Dependency Rule

```mermaid
flowchart LR
    P[Presentation<br/>ShopOnline.Ch03.API] --> A[Application<br/>Handlers / use cases]
    P --> I[Infrastructure<br/>InMemory repositories]
    A --> D[Domain<br/>Entities + IRepository]
    I --> A
    I --> D
    D -.->|KHÔNG được| A
    D -.->|KHÔNG được| I
    A -.->|KHÔNG được| I
```

> Mũi tên `A → B` = A được phép tham chiếu B. Lớp ngoài biết lớp trong;
> lớp trong **không biết** lớp ngoài. (PDF slide 3.1.4)

| Project | Vai trò | Được biết |
|---------|---------|-----------|
| `ShopOnline.Ch03.Domain` | Entity (`Product`, `Order`…), `IProductRepository`, `IOrderRepository` | **Không lớp nào** |
| `ShopOnline.Ch03.Application` | Command/Query + Handler, validate đầu vào | Domain |
| `ShopOnline.Ch03.Infrastructure` | `InMemoryProductRepository`, `InMemoryOrderRepository` | Application, Domain |
| `ShopOnline.Ch03.API` | Controller, Swagger, `Program.cs` đăng ký DI | Application, Infrastructure |
| `ShopOnline.Ch03.Tests` | xUnit + Moq | Application, Domain |

**3 tham chiếu bị cấm** (PDF slide 3.1.14): `Domain → Application`, `Domain → Infrastructure`,
`Application → Infrastructure`. Cách kiểm tra Domain đúng: copy project Domain sang dự án khác
vẫn build được, không cần thêm thư viện nào.

## 2. Một request đi qua các lớp

`GET /api/products`:

1. Client → `ProductsController.GetAll()` (Presentation)
2. Controller gọi `GetProductsQueryHandler.HandleAsync()` (Application)
3. Handler gọi `IProductRepository.GetAllAsync()` — **interface nằm ở Domain**
4. DI container đưa `InMemoryProductRepository` (Infrastructure) vào lúc chạy
5. Entity `Product` (Domain) đi ngược lại về client.

Controller không có `new`, không SQL, không gửi email — đúng "controller mỏng".

## 3. DIP & DI container

- Domain khai báo hợp đồng; Infrastructure cài đặt; Application chỉ xin interface qua constructor.
- `Program.cs` là nơi **duy nhất** `new` class cụ thể:

```csharp
builder.Services.AddScoped<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<GetProductsQueryHandler>();
```

- **Scoped** = một bản cho mỗi request HTTP (phù hợp handler + repository);
  **Singleton** = cả ứng dụng; **Transient** = mỗi lần xin một bản (slide 3.2.5).
- Repository Scoped nhưng dữ liệu dùng `static readonly List<T> + lock` để vẫn còn giữa các
  request (slide 3.2.6). Sang Chương 4 chỉ đổi **một dòng** đăng ký DI sang `EfProductRepository`.

## 4. God Method → tách lớp

| Trước (God method) | Sau (Clean Architecture) |
|--------------------|--------------------------|
| Validate trong controller | Handler kiểm tra (`CreateProductCommandHandler`) |
| Ghép SQL / gọi DB trong hàm | `IProductRepository` + `InMemoryProductRepository` |
| Tự ghép HTML / trả entity tuỳ tiện | Controller chọn `Ok/CreatedAtAction/NotFound/NoContent` |
| Controller tự `new` repository | DI container cấp qua constructor |

> Ch03 trả thẳng entity (chưa có DTO/mapping) — đúng phạm vi chương này;
> DTO, ProblemDetails, Serilog sẽ làm ở Chương 4.
