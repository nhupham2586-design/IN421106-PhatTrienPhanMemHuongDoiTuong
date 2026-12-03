# Bài tập Ch04 — API, DTO, lỗi & test

## 1. Bản đồ endpoint

| Nhóm | Method | Route | Kết quả |
|------|--------|-------|---------|
| Products | GET | `/api/products?search=&page=&pageSize=` | **200** `PagedResult<ProductDto>` |
| Products | GET | `/api/products/{id:guid}` | **200 / 404** |
| Products | POST | `/api/products` | **201** + Location / **400** validation |
| Products | PUT | `/api/products/{id:guid}` | **200 / 404** |
| Products | DELETE | `/api/products/{id:guid}` | **204 / 404** |
| Customers | POST | `/api/customers` | **201 / 400** |
| Orders | GET | `/api/orders?customerId=&page=&pageSize=` | **200** |
| Orders | GET | `/api/orders/{id:guid}` | **200 / 404** |
| Orders | POST | `/api/orders` | **201 / 404 / 409 / 400** |
| Orders | DELETE | `/api/orders/{id:guid}` | **200** (hủy) / **404** |
| Reports | GET | `/api/reports/orders?minItems=1` | **200** (Dapper) |

Swagger UI: **http://localhost:5008/swagger**.

![Swagger UI](swagger-ui.png)

## 2. DTO, validation, phân trang

- **Entity không bao giờ ra khỏi Application**: controller nhận request DTO → command → handler → response DTO (`ToDto()` mapping viết tay).
- Request DTO dùng DataAnnotations (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range]`); `[ApiController]` tự trả **400 ValidationProblemDetails**.
- 3 tầng validation: Request (hình dạng) → Handler (luật nghiệp vụ) → Database (unique index/khóa ngoại).
- Phân trang chuẩn hóa ở `PageRequest.Of(page, pageSize)` (`page ≥ 1`, `pageSize ≤ 100`);
  repository ghép `Where → CountAsync → OrderBy → ThenBy(Id) → Skip/Take → ToListAsync` trên `IQueryable`
  (một câu COUNT + một câu SELECT trong SQL). `ThenBy(Id)` giữ thứ tự ổn định giữa các trang.

## 3. Lỗi toàn cục & logging

`GlobalExceptionHandler : IExceptionHandler` (không try/catch trong controller):

| Exception (Application) | HTTP | ProblemDetails.title |
|-------------------------|------|----------------------|
| `NotFoundException` | 404 | Không tìm thấy tài nguyên |
| `ConflictException` | 409 | Xung đột dữ liệu |
| `BusinessRuleException` | 400 | Vi phạm quy tắc nghiệp vụ |
| Exception khác | 500 | Lỗi hệ thống (giấu chi tiết ngoài Development) |

Mọi lỗi cùng hình dạng `application/problem+json` với `status`, `title`, `detail`, `instance`, `traceId`.
Pipeline: `UseSerilogRequestLogging()` → `UseExceptionHandler()` → `UseStatusCodePages()` → `MapControllers()`.

Serilog cấu hình trong `appsettings.json`; handler dùng **message template**
`LogInformation("Da tao don {OrderId} ...", order.Id, ...)` để lọc theo thuộc tính,
không nối chuỗi. Mức log: Information (thao tác OK), Warning (từ chối nghiệp vụ), Error (lỗi 500).

## 4. Kiểm thử (11 test, không cần PostgreSQL)

| Nhóm | Test | Kỹ thuật |
|------|------|----------|
| Handler (Moq) | tạo đơn thành công, `Verify(SaveChangesAsync, Once)` | mock 3 repo + UoW |
| Handler (Moq) | trùng đơn → `ConflictException`, không lưu | thứ tự 404→409→400 |
| Handler (Moq) | hết hàng → `BusinessRuleException`, không lưu | `Verify(..., Never)` |
| Handler (Moq) | thiếu khách → `NotFoundException` | mock `GetByIdAsync` null |
| Handler (Moq) | hủy đơn Completed → `BusinessRuleException` | domain state |
| Repository | phân trang + lọc đúng tổng/trang | **SQLite in-memory** + DbContext thật |
| Repository | `SeedAsync` chạy 2 lần không nhân đôi | SQLite in-memory |
| Repository | unique index chặn tên trùng | `DbUpdateException` |
| Dapper | LEFT JOIN + GROUP BY, doanh thu đúng | SQLite in-memory |
| ExceptionHandler | NotFound → 404 problem+json | `DefaultHttpContext` |
| ExceptionHandler | Conflict → 409 problem+json | `DefaultHttpContext` |

![dotnet test](dotnet-test.png)

```powershell
dotnet test ShopOnline.Ch04.slnx
# Passed! - Failed: 0, Passed: 11, Skipped: 0, Total: 11
```

## 5. Kịch bản demo trên Swagger

1. `POST /api/customers` → lấy `id` khách.
2. `GET /api/products?page=1&pageSize=2` → lấy `id` sản phẩm.
3. `POST /api/orders` (khách + sản phẩm + qty 2) → **201**.
4. `POST /api/orders` lại (cùng khách + sản phẩm) → **409** ProblemDetails.
5. `POST /api/orders` với qty 9999 (khách khác) → **400** "hết hàng".
6. `GET /api/reports/orders?minItems=1` → dòng báo cáo Dapper.
7. Xem console: log `[INF]` tạo đơn, `[WRN]` từ chối, traceId trùng với ProblemDetails.
