# Bài tập Ch05 — Bảo mật & xác thực (ShopOnline)

Phát triển tiếp từ Ch01 (web bán hoa) → Ch02 (SOLID/pattern) → Ch03 (Clean Architecture/API) → Ch04 (EF Core/PostgreSQL). Đề bài: `IN4211-ch05-security.pdf`.

## 1. Argon2id (15đ)

- **Không lưu mật khẩu nguyên văn**; băm 1 chiều (hash), không phải mã hoá 2 chiều.
- MD5/SHA-1/SHA-256 tính quá nhanh → GPU thử hàng tỷ lần/giây; LinkedIn 2016 dùng SHA-1 không salt bị bẻ 117 triệu tài khoản.
- **Salt** 16 byte ngẫu nhiên cho mỗi lần băm, lưu kèm hash dạng `base64(salt):base64(hash)`.
- Tham số: **64 MB RAM**, **4 vòng**, **2 luồng**, 32 byte output (OWASP tối thiểu 19 MB/2 vòng/1 luồng).
- `Verify` băm lại với CÙNG salt rồi so sánh bằng `CryptographicOperations.FixedTimeEquals` (chống timing attack).
- Identity dùng `IdentityArgon2Hasher` đăng ký **sau** `AddIdentityCore` để thay PBKDF2 mặc định.

## 2. JWT access + refresh (25đ)

| | Access token | Refresh token |
|---|---|---|
| Thời hạn | 60 phút | 7 ngày |
| Nơi gửi | Header `Authorization: Bearer` mọi request | Chỉ `POST /api/auth/refresh` |
| Lưu ở server | Không | **Chỉ lưu hash SHA-256** trong bảng `refresh_tokens` |

- Payload claims: `sub` (UserId — dùng làm định danh, KHÔNG dùng email), `email`, `role`, `permission`, `jti`, `exp`. Header/payload chỉ Base64, **ai cũng đọc được** → không cho secret/mật khẩu vào.
- Ký HMAC-SHA256 (`HS256`) với secret **≥ 32 byte**, lấy từ user-secrets/biến môi trường.
- `AddJwtBearer`: `ValidateIssuer/Audience/Lifetime/IssuerSigningKey = true`, `ClockSkew = 0`, `RoleClaimType = "role"`, `MapInboundClaims = false`.
- Middleware: `UseAuthentication()` (bạn là ai?) **trước** `UseAuthorization()` (bạn được phép?).
- **Rotation**: refresh lần 1 → token A bị revoke, phát cặp mới B; nếu A bị dùng lại → coi như đã bị trộm → `RevokeAllForUser` (toàn bộ phiên) + **401**.
- Đăng nhập sai email hay sai mật khẩu **cùng một thông báo** → chống dò tài khoản.

## 3. Identity, role, claim, policy (20đ)

- `AppUser : IdentityUser<Guid>` (thêm `DisplayName`), `AppRole : IdentityRole<Guid>`; `ShopOnlineDbContext : IdentityDbContext<AppUser, AppRole, Guid>`.
- 3 role: `Admin`, `Organizer`, `Member`. Claim `permission = qr.issue` cho Organizer/Admin.
- Policy định nghĩa 1 chỗ:

```csharp
options.AddPolicy(Policies.AdminOnly, p => p.RequireRole(Roles.Admin));
options.AddPolicy(Policies.CanIssueQr, p => p.RequireAssertion(ctx =>
    ctx.User.IsInRole(Roles.Admin) || ctx.User.HasClaim(Permissions.QrIssue, "true")));
```

| Hành động | Member | Organizer (qr.issue) | Admin |
|-----------|:------:|:--------------------:|:-----:|
| Xem products, đặt hàng, check-in QR | ✓ | ✓ | ✓ |
| Tạo QR | ✗ | ✓ | ✓ |
| Xoá product | ✗ | ✗ | ✓ |

**401** = chưa đăng nhập/token sai/hết hạn; **403** = đã đăng nhập nhưng không đủ quyền.

## 4. QR check-in có chữ ký (20đ)

`QR = base64url({orderId, issuedAt}) + "." + base64url(HMAC-SHA256(body, secret))`.
Hạn 15 phút nằm **trong nội dung đã ký** → kẻ xấu không sửa được giờ phát hành để kéo dài hạn. QR **không lưu database**.

Thứ tự 5 kiểm tra (slide 5.6):

| # | Kiểm tra | Nếu sai |
|---|----------|---------|
| 1 | Đơn hàng tồn tại | 400 |
| 2 | Chữ ký QR đúng (`FixedTimeEquals`) | 400 |
| 3 | QR còn hạn + đúng đơn đang check-in | 400 |
| 4 | Người này có đơn hợp lệ (chưa huỷ) — so `sub` với `Order.CustomerId` | 403 |
| 5 | Chưa check-in lần nào | 409 |

Qua đủ 5 bước → lưu `CheckIn` + **200**. DB có **unique index trên `OrderId`** → chặn quét 2 lần dù bypass API.

## 5. OWASP, HTTPS, CORS, CSRF, secret (10đ)

- **A01 Broken Access Control / IDOR**: sau khi đăng nhập vẫn kiểm tra dữ liệu có phải của mình (`sub` vs `CustomerId`) → 403.
- **A03 Injection**: EF Core tham số hoá sẵn; Dapper dùng `@minItems`, không nối chuỗi SQL.
- **A06**: `dotnet list package --vulnerable` định kỳ/CI.
- **A07**: rate limit `auth` 10 lần/phút/IP (login/refresh), `checkin` 20 lần/phút/người → **429**.
- **HTTPS**: `UseHttpsRedirection()`, `UseHsts()` chỉ khi không phải Development.
- **CORS**: policy `ShopOnlineWeb` chỉ `http://localhost:5173` + methods/headers cụ thể, **không** `AllowAnyOrigin` cho API có đăng nhập.
- **CSRF**: JWT nằm ở header do JS gắn (không phải cookie) → trang lạ không tự gửi được; nếu dùng cookie thì cần `SameSite` + anti-forgery.
- **Secret**: JWT/QR secret và mật khẩu seed đọc từ config/user-secrets, không hardcode trong logic (appsettings chỉ là giá trị dev).

## 6. Kiểm thử & PR (10đ)

24 test xUnit: Argon2id (3), JWT claims (1), QR ký/hết hạn/sửa payload (3), CheckInService 5 bước (6), cộng 11 test repository/Moq/ProblemDetails kế thừa từ Ch04 — chạy bằng `dotnet test`, không cần PostgreSQL.
Mỗi thay đổi một commit `type(scope): subject`, nhánh riêng, PR mô tả what/why/how-to-test.
