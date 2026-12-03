# Chương 5 — ShopOnline: Security & Authentication

Bài tập cuối Chương 5 môn **IN4211**. Đề bài: `IN4211-ch05-security.pdf`.
Phát triển tiếp **ShopOnline** từ Ch01 (web) → Ch02 (SOLID/pattern) → Ch03 (Clean Architecture/API) → Ch04 (EF Core/PostgreSQL).

Nhánh `Chương-5` tách từ `main`; solution riêng, không ảnh hưởng PR #1–#5.

## 1. Rubric

| Nhiệm vụ | Điểm | Vị trí |
|----------|------|--------|
| Argon2id: hash/verify, salt 16B, 64MB/4 vòng/2 luồng | 15 | `Infrastructure/Security/Argon2PasswordHasher.cs` |
| JWT access (60') + refresh xoay vòng & thu hồi | 25 | `Application/Auth/AuthService.cs`, `JwtTokenService.cs`, `EfRefreshTokenStore.cs` |
| Identity, role, claim, policy (`AdminOnly`, `CanIssueQr`) | 20 | `Domain/Entities/IdentityEntities.cs`, `API/Policies.cs`, `IdentitySeeder.cs` |
| QR check-in có chữ ký HMAC + hạn 15' + 5 bước kiểm tra | 20 | `QrTokenService.cs`, `Application/Qr/CheckInService.cs`, `QrController.cs` |
| CORS, HTTPS, secret, rate limit, OWASP | 10 | `Program.cs`, `appsettings.json`, `docs/ch05/01-security.md` |
| Test + Pull Request | 10 | `src/ShopOnline.Ch05.Tests` (**24 test**) |

### Cấu trúc

```text
ShopOnline.Ch05.slnx
├── src/ShopOnline.Ch05.Domain/         # + AppUser/AppRole, RefreshToken, CheckIn
├── src/ShopOnline.Ch05.Application/    # + Auth/* (JWT, rotation), Qr/CheckInService
├── src/ShopOnline.Ch05.Infrastructure/ # + Argon2id, JwtTokenService, QrTokenService, EF stores, Migrations/
├── src/ShopOnline.Ch05.API/            # + AuthController, QrController, Policies, IdentitySeeder
└── src/ShopOnline.Ch05.Tests/          # xUnit + Moq + FakeClock (24 test)
docs/ch05/{01-security.md,02-api-and-tests.md,swagger-ui.png,dotnet-test.png}
```

## 2. Chạy & demo

```powershell
dotnet build ShopOnline.Ch05.slnx
dotnet test  ShopOnline.Ch05.slnx        # 24/24 xanh
dotnet run --project src/ShopOnline.Ch05.API --launch-profile http
```

Swagger: **http://localhost:5008/swagger**. Tài khoản seed:
`admin@shop.local / Admin@12345`, `organizer@shop.local / Organizer@12345`, `member@shop.local / Member@12345`.

Luồng thử: login → `GET /api/auth/me` lấy `sub` → `POST /api/orders` → organizer `generate-qr` → member `checkin` → gọi lại/check-in lần 2 → refresh token.

![Swagger UI](docs/ch05/swagger-ui.png)
![dotnet test](docs/ch05/dotnet-test.png)

Chi tiết status code & kịch bản: [`docs/ch05/02-api-and-tests.md`](docs/ch05/02-api-and-tests.md).

> Secret JWT/QR lấy từ config/user-secrets (appsettings chỉ là giá trị dev). Máy không có PostgreSQL nên demo dùng SQLite; migration PostgreSQL `Init` đã có đủ bảng Identity/refresh_tokens/check_ins.

## 3. Git

Nhánh `Chương-5`, commit Conventional Commits, `git rebase origin/main`, push, mở PR tiêu đề **"Chương 5"** về `main`, mô tả what/why/how-to-test kèm ảnh Swagger/test. Giữ PR mở chờ review; PR #1–#5 giữ nguyên.

> Git không cho dấu cách trong tên nhánh nên dùng `Chương-5`; tiêu đề PR là `Chương 5`.
