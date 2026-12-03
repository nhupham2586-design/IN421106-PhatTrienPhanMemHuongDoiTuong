# Bài tập Ch05 — API & kịch bản demo

API chạy tại **http://localhost:5008**, Swagger: **http://localhost:5008/swagger**.

![Swagger UI](swagger-ui.png)

## 1. Endpoint & status code

| Nhóm | Method | Route | Yêu cầu | Kết quả |
|------|--------|-------|---------|---------|
| Auth | POST | `/api/auth/register` | — | 200 TokenResponse / 400 |
| Auth | POST | `/api/auth/login` | — (rate limit `auth`) | 200 / **401** |
| Auth | POST | `/api/auth/refresh` | refresh token | 200 / **401** (dùng lại → thu hồi phiên) |
| Auth | GET | `/api/auth/me` | Bearer | 200 (id, email, roles, claims) |
| Products | GET | `/api/products` | Bearer | 200 / 401 |
| Products | DELETE | `/api/products/{id}` | Bearer + `AdminOnly` | 204 / **403** / 404 |
| Orders | POST | `/api/orders` | Bearer | 201 / 404 / 409 / 400 |
| QR | POST | `/api/orders/{id}/generate-qr` | Bearer + `CanIssueQr` | 200 / 401 / **403** |
| QR | POST | `/api/orders/{id}/checkin` | Bearer + body `{qrPayload}` | 200 / 400 / 403 / 409 |
| Reports | GET | `/api/reports/orders?minItems=1` | Bearer | 200 |

Error format: `application/problem+json` (`title`, `status`, `detail`, `instance`, `traceId`).

## 2. Kịch bản demo (đã chạy thật)

| # | Gọi API | Kết quả |
|---|---------|---------|
| 1 | `GET /api/products` (không token) | **401** |
| 2 | `POST /api/auth/login` sai mật khẩu | **401** (cùng thông báo như sai email) |
| 3 | `POST /api/auth/login` member@shop.local / Member@12345 | **200**, `expiresIn=3600`, có refreshToken |
| 4 | `GET /api/products` + Bearer member | **200** |
| 5 | `DELETE /api/products/{id}` + Bearer member | **403** |
| 6 | `POST /api/orders/{id}/generate-qr` + Bearer member | **403** (policy `CanIssueQr`) |
| 7 | `POST /api/orders/{id}/generate-qr` + Bearer organizer | **200** payload QR |
| 8 | `GET /api/auth/me` → lấy `id` (sub) | **200** |
| 9 | `POST /api/orders` (customerId = sub, productId, qty 1) | **201** |
| 10 | `POST /api/orders/{id}/checkin` qrPayload=`abc.def` | **400** |
| 11 | `POST /api/orders/{id}/checkin` QR đúng | **200** |
| 12 | `POST /api/orders/{id}/checkin` lại | **409** |
| 13 | `POST /api/auth/refresh` lần 1 | **200** cặp token mới |
| 14 | `POST /api/auth/refresh` dùng lại token cũ | **401** + thu hồi phiên |

3 tài khoản seed: `admin@shop.local / Admin@12345`, `organizer@shop.local / Organizer@12345`, `member@shop.local / Member@12345`.

## 3. Test

![dotnet test](dotnet-test.png)

| Nhóm test | Số | Kỹ thuật |
|-----------|----|----------|
| Argon2id hash/verify/salt ngẫu nhiên/chuỗi sai | 3 | `Argon2PasswordHasher` thật |
| JWT claims sub/role/permission/HS256/hạn 1h | 1 | `JwtSecurityTokenHandler` đọc lại token |
| QR valid/tampered/expired | 3 | `FakeClock` (không sleep) |
| CheckIn 5 bước | 6 | Moq `ICheckInRepository`, `IQrTokenService` |
| Kế thừa Ch04 (repository/EF SQLite/Dapper/Moq/ProblemDetails) | 11 | SQLite in-memory + Moq |

```powershell
dotnet test ShopOnline.Ch05.slnx
# Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24
```

## 4. Chạy

```powershell
dotnet build ShopOnline.Ch05.slnx
dotnet run --project src/ShopOnline.Ch05.API --launch-profile http
```

Mặc định SQLite `shoponline-ch05.db`. Đổi sang PostgreSQL: đặt `ConnectionStrings__DefaultConnection` tới `Host=...` rồi chạy `dotnet ef database update` (migration `Init` đã sinh, gồm cả bảng Identity/refresh_tokens/check_ins). Secret đặt qua user-secrets:

```powershell
dotnet user-secrets set "JwtSettings:Secret" "<chuoi-32-byte+" --project src/ShopOnline.Ch05.API
```
