# Bài tập Ch06 — Kiểm thử (ShopOnline)

Tiếp nối ShopOnline từ Ch01–Ch05. Đề bài: `IN4211-ch06-testing-devops.pdf`.

## 1. Kim tự tháp test & nguyên tắc

```
        E2E        ← ít, chậm, dễ hỏng (bỏ qua trong môn)
     Integration   ← vài endpoint quan trọng: API + DB thật (SQLite)
   Unit (nhiều)    ← nhanh, rẻ: luật nghiệp vụ, handler, hash/ký token
```

- Test **hành vi**, không chạy theo số lượng: bắt regression (sửa A hỏng B), làm tài liệu sống, dám refactor.
- AAA = **Arrange – Act – Assert**; tên test `Method_TinhHuong_KetQua`.
- TDD: RED (viết test, chạy fail) → GREEN (code vừa đủ) → REFACTOR (test vẫn xanh).
- Moq: `Setup` dặn mock trả gì, `Verify` kiểm tra đã gọi đúng cách (Times.Once/Never).
- Coverage mục tiêu **≥ 50%**, không cần 100% (các đoạn bootstrap/logging không đáng test).

## 2. Bộ test hiện có (29 test)

| Nhóm | Số | Loại | Nội dung |
|------|----|------|----------|
| SecurityTests (Argon2/JWT/QR) | 7 | Unit | hash/verify, salt ngẫu nhiên, claims `sub/role/permission`, QR valid/tampered/expired |
| CheckInServiceTests | 6 | Unit | 5 bước 400/400/400/403/409 + thiếu đơn |
| OrderHandlerTests | 5 | Unit | 201/404/409/400 + hủy đơn (Moq repo/UoW) |
| ProductHandlerTests, CustomerTests, CartTests, OrderTests | 6 | Unit | CRUD handler, domain rules, boundary |
| RepositoryTests | 4 | Unit+SQLite in-memory | phân trang, seed không trùng, unique index, Dapper report |
| ExceptionHandlerTests | 2 | Unit | 404/409 `problem+json` |
| **ApiIntegrationTests** | **5** | **Integration** | `GET /healthz` **200**, `POST /api/products` **201 + Location**, `GET /api/products/{id}` **404**, không token **401**, login sai **401** |

### Integration test chạy thật API

```csharp
public sealed class ShopOnlineFactory : WebApplicationFactory<Program> { ... }
```

- Dùng **SQLite file tạm** + biến môi trường `ConnectionStrings__DefaultConnection` đặt **trước** khi host khởi tạo (Program đọc connection string trước `Build()`).
- Seed 3 tài khoản; test login lấy access token rồi gọi endpoint được bảo vệ.
- Không cần PostgreSQL/Docker → `dotnet test` chạy mọi nơi.

![dotnet test](dotnet-test.png)

## 3. Coverage

```powershell
dotnet test ShopOnline.Ch06.slnx --settings coverlet.runsettings `
  --collect:"XPlat Code Coverage" --results-directory ./coverage
```

`coverlet.runsettings` loại `**/Migration/*.cs` (file sinh bởi `dotnet-ef`, không viết tay).

| Assembly | Line rate |
|----------|-----------|
| ShopOnline.Ch06.API | 73.6% |
| ShopOnline.Ch06.Application | 55.5% |
| ShopOnline.Ch06.Domain | 71.9% |
| ShopOnline.Ch06.Infrastructure | 74.5% |
| **Tổng** | **68.6%** ✅ (yêu cầu ≥ 50%) |

![coverage](coverage.png)

Báo cáo gốc: [`coverage.cobertura.xml`](coverage.cobertura.xml) (`line-rate=0.6858`).
`branch-rate` thấp hơn vì nhiều nhánh guard/validation chưa test hết — chấp nhận được.
