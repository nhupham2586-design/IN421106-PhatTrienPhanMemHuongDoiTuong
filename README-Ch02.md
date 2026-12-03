# Chương 2 — Refactoring ShopOnline: SOLID, 4 patterns & xUnit

Bài tập cuối Chương 2 môn **IN4211 — Phát triển phần mềm hướng đối tượng** (HĐ1.3).
Đề bài: `IN4211-ch02-solid-patterns-git.pdf` → mục 6 "Bài tập Ch02 — Refactoring ..." (100 điểm).

Chủ đề **ShopOnline** (web bán hoa đã làm ở Chương 1) được dùng thay cho EduHub.
Bài này nằm trên nhánh riêng `Chương-2`, tách biệt với:

| Nhánh | Nội dung |
|-------|----------|
| `main` | bản gốc (docx + README) |
| `ch01/web-ban-hang` | web ShopOnline Ch01 |
| `Chương-1` | console EduHub Ch01 (PR #2) |
| `Chương-2` | **bài Ch02 này** (PR tiêu đề "Chương 2") |

`README.md` gốc được giữ nguyên; file này mô tả riêng bài Ch02.

---

## 1. Nhiệm vụ & điểm

| Nhiệm vụ | Điểm | Vị trí trong repo |
|----------|------|-------------------|
| Phân tích ≥ 4 vi phạm SOLID trong `ShopOnlineManager` | 15 | [`docs/ch02/01-solid-analysis.md`](docs/ch02/01-solid-analysis.md) (6 vi phạm) |
| Refactor thành ≥ 4 class, phụ thuộc qua interface | 30 | `src/ShopOnline.Ch02.App/{Abstractions,Services,Infrastructure}` |
| Factory, Decorator, Strategy, Observer | 25 | [`docs/ch02/02-patterns.md`](docs/ch02/02-patterns.md) + code |
| ≥ 6 unit test xUnit theo Arrange–Act–Assert | 15 | `src/ShopOnline.Ch02.Tests` (**15 test**) |
| Nhánh, ≥ 5 commit, rebase, PR có mô tả + review | 15 | lịch sử nhánh `Chương-2` (6 commit) |

### Cấu trúc

```text
ShopOnline.Ch02.slnx
├── docs/ch02/
│   ├── 01-solid-analysis.md
│   ├── 02-patterns.md
│   └── demo-output.png
├── src/
│   ├── ShopOnline.Ch02.Domain/     # Customer, Product, Cart, Order, OrderItem (thuần)
│   ├── ShopOnline.Ch02.App/
│   │   ├── Legacy/ShopOnlineManager.cs   # God class TRƯỚC refactor (để đối chiếu)
│   │   ├── Abstractions/                 # IAppLogger, IProductReader, ... (ISP/LSP/DIP)
│   │   ├── Infrastructure/               # repo in-memory + LoggingProductRepository (Decorator)
│   │   ├── Services/                     # OrderService, ReportService (SRP)
│   │   ├── Notifications/                # Email/Sms/Slack
│   │   ├── Factories/NotificationServiceFactory.cs
│   │   ├── Observers/OrderObservers.cs
│   │   ├── Strategies/ReportStrategies.cs
│   │   └── Program.cs                    # composition root: nơi DUY NHẤT dùng new
│   ├── ShopOnline.Ch02.Tests/       # xUnit, AAA
│   └── ShopOnline.Ch02.Web/         # ASP.NET Core Razor Pages (demo web)
└── README-Ch02.md
```

---

## 2. Mở & chạy trong Visual Studio

1. Visual Studio → **Open a project or solution** → chọn `ShopOnline.Ch02.slnx`.
2. Chọn `ShopOnline.Ch02.App` làm startup project → **F5**.

Hoặc dùng CLI:

```powershell
dotnet build ShopOnline.Ch02.slnx
dotnet test  ShopOnline.Ch02.slnx      # Passed: 15, Failed: 0
dotnet run --project src/ShopOnline.Ch02.App/ShopOnline.Ch02.App.csproj   # demo console
dotnet run --project src/ShopOnline.Ch02.Web --launch-profile http        # demo web
```

### Demo web (Razor Pages)

Chạy lệnh trên rồi mở `http://localhost:5070`:

- **Cửa hàng** (`/Index`): sản phẩm + form đặt hàng. `Program.cs` là composition root đăng ký
  `IProductRepository` (bọc bởi **Decorator** `LoggingProductRepository`), `OrderService`
  với 2 **Observer**, `IAppLogger` ghi vào bộ nhớ để hiện log ngay trên trang.
- Chọn kênh Email / Sms / Slack → **Factory** trả về `INotificationService` tương ứng.
- **Đơn hàng / Báo cáo** (`/Orders`): đổi strategy Console ↔ CSV, `ReportService` không đổi.

> Web dùng lại nguyên service/pattern của bài Ch02, không viết lại luật nghiệp vụ.

> Lớp Domain thuần (không dính File/Console/DB) nên test chạy nhanh, độc lập,
> chạy thứ tự nào cũng được — đúng mục 2.4 của PDF.

### Kết quả demo (5 khối)

![Demo Ch02](docs/ch02/demo-output.png)

1. **Đặt hàng qua `OrderService`** đã refactor — log từ Decorator + service.
2. **Observer**: 2 bên (`LogNotifier`, `EmailNotifier`) được báo khi có đơn mới.
3. **Strategy**: cùng một danh sách đơn, xuất `Console` và `CSV`.
4. **Factory**: gửi thử 3 kênh Email / Sms / Slack; muốn thêm kênh chỉ thêm class.
5. **Thử vi phạm luật Domain**: đặt 9999 sản phẩm khi tồn 18 → bị từ chối có thông báo.

---

## 3. Quy trình Git đã làm

```bash
git switch main
git pull --ff-only
git switch -c "Chương-2"
# ... 6 commit theo Conventional Commits ...
git fetch origin
git rebase origin/main          # lịch sử thẳng, không conflict
git push -u origin "Chương-2"
```

Commit messages (đúng `type(scope): subject`):

```
docs(ch02): add SOLID violation analysis
feat(domain): port ShopOnline entities for Ch02
refactor(app): split God class into services with DI
feat(patterns): add factory decorator strategy observer
test(domain): add xUnit tests with AAA
docs(ch02): add patterns guide README and demo output
```

Pull Request `Chương-2 → main`, tiêu đề **"Chương 2"**, mô tả đủ **what / why / how to test**,
kèm 2 nhận xét review ngay trên PR. Để PR **mở** chờ giảng viên review (không tự merge).

> Git không cho dấu cách trong tên nhánh nên dùng `Chương-2`; tiêu đề PR vẫn là `Chương 2`.
