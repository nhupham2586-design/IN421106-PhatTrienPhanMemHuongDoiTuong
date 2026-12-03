# Bài tập Ch02 — Phân tích SOLID trong `ShopOnlineManager`

Đề bài: PDF `IN4211-ch02-solid-patterns-git.pdf`, mục 6 "Bài tập Ch02 — Refactoring ..." (100 điểm).
Chủ đề được đổi từ EduHub sang **ShopOnline** (chủ đề web đã làm ở Chương 1).

Class cần refactor: [`src/ShopOnline.Ch02.App/Legacy/ShopOnlineManager.cs`](../../src/ShopOnline.Ch02.App/Legacy/ShopOnlineManager.cs).
Class này được **giữ lại** để đối chiếu trước/sau, không được dùng trong `Program.cs`.

---

## 1. Các vi phạm (≥ 4; mình liệt kê 6)

| # | Dòng | Nguyên lý | Vi phạm cụ thể | Hậu quả | Cách sửa |
|---|------|-----------|----------------|---------|----------|
| 1 | 19–23, 26–32, 45–46 | **SRP** | `PlaceOrder()` vừa validate khách, vừa tạo giỏ/đơn, vừa trừ tồn kho, vừa in báo cáo | Mỗi thay đổi luật nghiệp vụ hay định dạng in đều phải sửa cùng một method | Tách: `OrderService` điều phối; luật nằm trong `Customer/Product/Cart/Order`; `ReportService` lo báo cáo |
| 2 | 35 | **SRP + DIP** | Ghi log trực tiếp bằng `File.AppendAllText` ngay trong logic đặt hàng | Muốn đổi sang log console/DB phải sửa service; không test được vì dính file hệ thống | Gọi qua `IAppLogger` (`ConsoleLogger`), đưa vào constructor |
| 3 | 38–43 | **OCP** | `if/else` theo `channel` (Email, Sms) để quyết định gửi tin | Thêm kênh Slack / Zalo phải mở method cũ ra sửa, dễ sót nhánh | `INotificationService` + một class cho mỗi kênh + `NotificationServiceFactory` |
| 4 | 39–43 | **DIP** | `Console.WriteLine` nằm thẳng trong service; service tự quyết định kênh cụ thể | Class cấp cao phụ thuộc class/IO cấp thấp, khó mock trong unit test | Service phụ thuộc `INotificationService` / `IOrderObserver`; `Program.cs` là composition root dùng `new` duy nhất |
| 5 | 12–13 + kho dữ liệu | **ISP** | Một kho "ô mọi thao tác" (đọc + thêm + sửa) ép bản chỉ đọc cũng phải có `Add/Save` | Bản `ReadOnlyProductRepository` bị ép cài method không dùng | Tách `IProductReader` (GetAll/GetById) và `IProductRepository : IProductReader` (Add/Save) |
| 6 | (hệ quả của #5) | **LSP** | Nếu `ReadOnlyProductRepository` cài `IProductRepository` rồi `Add() => throw NotSupportedException()`, code gọi `repo.Add()` sẽ sập | Class con không thay thế được class cha | Bản read-only chỉ ký `IProductReader` — đúng quy ước:[file `Repositories.cs`](../../src/ShopOnline.Ch02.App/Infrastructure/Repositories.cs) |

## 2. Đối chiếu trước → sau

| Trước (God class) | Sau (refactor) | File |
|-------------------|----------------|------|
| Validate + tạo đơn + trừ kho | `OrderService.PlaceOrder()` + entity tự kiểm tra | `Services/OrderService.cs`, `Domain/Entities/*` |
| `File.AppendAllText` | `IAppLogger` / `ConsoleLogger` | `Abstractions/Abstractions.cs`, `Infrastructure/ConsoleLogger.cs` |
| `if/else` kênh | `INotificationService` + Factory | `Notifications/`, `Factories/` |
| In báo cáo trong method | `ReportService` + `IReportStrategy` | `Services/ReportService.cs`, `Strategies/` |
| Tự `new` repository trong service | DI qua constructor, ráp ở `Program.cs` | `Program.cs` |
| Kho "ô mọi thao tác" | `IProductReader` / `IProductRepository` + Decorator | `Abstractions/`, `Infrastructure/Repositories.cs` |

## 3. Refactor đúng định nghĩa

Chức năng **giữ nguyên** (vẫn đặt hàng, trừ tồn kho, gửi tin, in báo cáo) — chỉ đổi cấu trúc:
chuyển logic từ một class sang nhiều class nhỏ, giao tiếp qua interface.
Không thêm/bớt luật nghiệp vụ; luật vẫn nằm ở Domain (`Cart.AddItem`, `Product.ReduceStock`, `Order.Create`).

> Ghi nhớ: SOLID không phải luật cứng mà là bộ câu hỏi tự kiểm tra thiết kế.
> Không dùng pattern khi chưa có vấn đề cần giải (tránh cargo cult).
