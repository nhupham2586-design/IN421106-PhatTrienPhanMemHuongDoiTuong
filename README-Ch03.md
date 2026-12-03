# Chương 3 — ShopOnline: Clean Architecture & REST API

Bài tập cuối Chương 3 môn **IN4211** (HĐ1.3). Đề bài: `IN4211-ch03-clean-arch-api.pdf`.
Chủ đề phát triển tiếp từ **Ch01** (web ShopOnline) và **Ch02** (refactor SOLID + pattern).

Nhánh `Chương-3` tách từ `main`; solution riêng, không làm ảnh hưởng PR #1/#2/#3.

## 1. Đối chiếu rubric

| Nhiệm vụ | Điểm | Vị trí |
|----------|------|--------|
| Kiến trúc 4 lớp, đúng chiều tham chiếu | 10 | [`docs/ch03/01-architecture.md`](docs/ch03/01-architecture.md) |
| Infrastructure: `InMemoryProductRepository` | 15 | `src/ShopOnline.Ch03.Infrastructure` |
| Application: 4 handler + kiểm tra đầu vào | 20 | `src/ShopOnline.Ch03.Application/Products` |
| DI, `ProductsController`, Swagger | 30 | `src/ShopOnline.Ch03.API` |
| Unit test Moq: 4 mẫu + 1 tự viết | 15 | `src/ShopOnline.Ch03.Tests` (**7 test**) |
| Pull Request + Conventional Commits | 10 | lịch sử nhánh `Chương-3` |
| **Bonus:** `OrdersController` | +10 | `Controllers/OrdersController.cs` |

### Cấu trúc 5 project

```text
ShopOnline.Ch03.slnx
├── src/ShopOnline.Ch03.Domain/         # entity + IRepository (không biết lớp nào)
├── src/ShopOnline.Ch03.Application/    # Product/Order command, query, handler
├── src/ShopOnline.Ch03.Infrastructure/ # InMemory repositories (static + lock)
├── src/ShopOnline.Ch03.API/            # Controller mỏng + Swagger + DI
└── src/ShopOnline.Ch03.Tests/          # xUnit + Moq
docs/ch03/{01-architecture.md,02-api-tests.md,swagger-ui.png,dotnet-test.png}
```

## 2. Chạy trong Visual Studio / CLI

1. Mở `ShopOnline.Ch03.slnx` → chọn `ShopOnline.Ch03.API` → **F5**.

```powershell
dotnet build ShopOnline.Ch03.slnx
dotnet test  ShopOnline.Ch03.slnx        # 7/7 xanh
dotnet run --project src/ShopOnline.Ch03.API --launch-profile http
```

API chạy tại **http://localhost:5210**, Swagger UI: **http://localhost:5210/swagger**.

Thử nhanh:

```powershell
Invoke-RestMethod http://localhost:5210/api/products
Invoke-RestMethod http://localhost:5210/api/orders
```

![Swagger UI](docs/ch03/swagger-ui.png)
![Kết quả dotnet test](docs/ch03/dotnet-test.png)

Chi tiết route/status code và bảng test: [`docs/ch03/02-api-tests.md`](docs/ch03/02-api-tests.md).

## 3. Quy trình Git

```bash
git switch main && git pull --ff-only
git switch -c "Chương-3"
# ... commit theo Conventional Commits ...
git fetch origin
git rebase origin/main
git push -u origin "Chương-3"
```

PR `Chương-3 → main`, tiêu đề **"Chương 3"**, mô tả what / why / how to test, kèm ảnh
Swagger UI và `dotnet test`. Để PR mở chờ giảng viên review.

> Git không cho dấu cách trong tên nhánh nên dùng `Chương-3`; tiêu đề PR là `Chương 3`.
