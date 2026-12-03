# IN421106-PhatTrienPhanMemHuongDoiTuong

Web bÃ¡n hÃ ng hoa tÆ°Æ¡i viáº¿t báº±ng C# / .NET 10, má»Ÿ vÃ  cháº¡y Ä‘Æ°á»£c trong **Visual Studio 2022/2026**.
ÄÃ¢y lÃ  bÃ i táº­p cuá»‘i cá»§a ChÆ°Æ¡ng 1 (PhÃ¢n tÃ­ch yÃªu cáº§u & Domain Modeling) Ä‘Æ°á»£c chuyá»ƒn Ä‘á» sang **web bÃ¡n hÃ ng** theo yÃªu cáº§u.

> Nguá»“n Ä‘á»: `IN4211-ch01-gioi-thieu.pdf` â€” BÃ i táº­p Ch01, 100 Ä‘iá»ƒm (User Stories 20 Â· SÆ¡ Ä‘á»“ lá»›p 15 Â· Domain classes 35 Â· Demo 20 Â· Git/PR 10).

## Cáº¥u trÃºc

```
ShopOnline.slnx
â”œâ”€â”€ docs/
â”‚   â”œâ”€â”€ 01-user-stories.md        # 8 story, 3 vai trÃ², má»—i story â‰¥ 2 AC
â”‚   â””â”€â”€ 02-class-diagram.md       # Mermaid class diagram + vÃ²ng Ä‘á»i Ä‘Æ¡n hÃ ng
â””â”€â”€ src/
    â”œâ”€â”€ ShopOnline.Domain/        # thÆ° viá»‡n class: 5 entity + enum
    â”‚   â””â”€â”€ Entities/
    â”‚       â”œâ”€â”€ Customer.cs
    â”‚       â”œâ”€â”€ Product.cs
    â”‚       â”œâ”€â”€ Cart.cs           # Cart + CartItem
    â”‚       â”œâ”€â”€ Order.cs          # Order + OrderStatus
    â”‚       â””â”€â”€ OrderItem.cs
    â””â”€â”€ ShopOnline.Web/           # ASP.NET Core Razor Pages
        â”œâ”€â”€ Pages/                # Index, Cart, Checkout, OrderDetails, Orders
        â”œâ”€â”€ Services/ShopService.cs
        â””â”€â”€ wwwroot/
```

## Má»Ÿ trong Visual Studio

1. Má»Ÿ Visual Studio â†’ **Open a project or solution** â†’ chá»n `ShopOnline.slnx`.
2. Chá»n project `ShopOnline.Web` lÃ m startup project â†’ nháº¥n **F5** (IIS Express hoáº·c Kestrel).
3. TrÃ¬nh duyá»‡t má»Ÿ `https://localhost:<port>/`.
4. Thay vÃ¬ Visual Studio cÃ³ thá»ƒ cháº¡y: `dotnet run --project src/ShopOnline.Web`.

> Ch01 chá»‰ dÃ¹ng dá»¯ liá»‡u in-memory (`ShopService`), chÆ°a cáº§n PostgreSQL/EF Core â€” Ä‘Ãºng pháº¡m vi chÆ°Æ¡ng nÃ y.

## Luá»“ng demo (7 bÆ°á»›c)

1. Trang chá»§ `/Index` â€” xem 5 sáº£n pháº©m, giÃ¡ vÃ  tá»“n kho.
2. Báº¥m **ThÃªm vÃ o giá»** á»Ÿ má»™t sáº£n pháº©m.
3. VÃ o `/Cart` â€” kiá»ƒm tra sá»‘ lÆ°á»£ng, tá»•ng tiá»n; thá»­ xoÃ¡ má»™t dÃ²ng.
4. VÃ o `/Checkout` â€” Ä‘iá»n há» tÃªn, email, Ä‘iá»‡n thoáº¡i.
5. Báº¥m **XÃ¡c nháº­n Ä‘áº·t hÃ ng** â€” xem chi tiáº¿t Ä‘Æ¡n `/OrderDetails`.
6. VÃ o `/Orders` (nhÃ¢n viÃªn) â€” xÃ¡c nháº­n thanh toÃ¡n â†’ giao hÃ ng â†’ hoÃ n táº¥t.
7. Thá»­ vi pháº¡m luáº­t: huá»· Ä‘Æ¡n Ä‘Ã£ `Completed` hoáº·c thÃªm hÃ ng vÆ°á»£t tá»“n â†’ há»‡ thá»‘ng tá»« chá»‘i vÃ  bÃ¡o lá»—i.

Kiá»ƒm tra nhanh báº±ng lá»‡nh (khÃ´ng cáº§n trÃ¬nh duyá»‡t):

```powershell
dotnet build ShopOnline.slnx
dotnet run --project src/ShopOnline.Web
```

## Ná»™p bÃ i (Git / Pull Request)

```bash
git clone https://github.com/nhupham2586-design/IN421106-PhatTrienPhanMemHuongDoiObject.git
cd IN421106-PhatTrienPhanMemHuongDoiObject
git switch -c ch01/web-ban-hang
git add .
git commit -m "feat(...): ..."
git push -u origin ch01/web-ban-hang
```

Sau Ä‘Ã³ má»Ÿ Pull Request `ch01/web-ban-hang â†’ main`, tag giáº£ng viÃªn, mÃ´ táº£:

- **What:** BÃ i táº­p Ch01 chuyá»ƒn Ä‘á» sang web bÃ¡n hÃ ng ShopOnline: 8 user story, sÆ¡ Ä‘á»“ lá»›p Mermaid, 5 entity OOP vÃ  web Razor Pages cháº¡y Ä‘á»§ luá»“ng Ä‘áº·t hÃ ng.
- **Why:** HoÃ n thÃ nh HÄ1.3 â€” phÃ¢n tÃ­ch yÃªu cáº§u vÃ  domain modeling (CLO1, CLO4, CLO5).
- **How to test:** Má»Ÿ `ShopOnline.slnx` trong Visual Studio, F5 project `ShopOnline.Web`, lÃ m theo 7 bÆ°á»›c demo á»Ÿ trÃªn; `dotnet build` khÃ´ng lá»—i.

## Quy Æ°á»›c commit (Conventional Commits)

`type(scope): subject` â€” vÃ­ dá»¥: `feat(domain): add Product entity with stock validation`.
CÃ¡c type: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`. Subject viáº¿t ngáº¯n báº±ng tiáº¿ng Anh.
