# Chương 1 — EduHub: Phân tích yêu cầu & Domain Modeling

Bài tập cuối Chương 1 môn **IN4211 — Phát triển phần mềm hướng đối tượng** (HĐ1.3, 100 điểm).
Đề bài: `IN4211-ch01-gioi-thieu.pdf` → mục 6 "Bài tập Ch01".

Repo này chứa **hai bài tách biệt trên hai nhánh**:

| Nhánh | Nội dung | Trạng thái |
|-------|----------|------------|
| `ch01/web-ban-hang` | Web bán hàng ShopOnline (Razor Pages) | PR #1 (giữ nguyên) |
| `Chương-1` | **Bài Ch01 theo PDF: console EduHub** | PR tiêu đề "Chương 1" → `main` |

File `README.md` gốc mô tả phiên bản web; file này mô tả riêng bài console.

---

## 1. Nội dung bài làm

| Nhiệm vụ | Điểm | File |
|----------|------|------|
| User Stories (≥ 5 story, ≥ 2 AC, đủ 3 vai trò) | 20 | [`docs/ch01/01-user-stories.md`](docs/ch01/01-user-stories.md) |
| Sơ đồ lớp (5 class, quan hệ, khoá ngoại) | 15 | [`docs/ch01/02-class-diagram.md`](docs/ch01/02-class-diagram.md) |
| Domain classes (`private set`, ctor private, `Create()`) | 35 | [`src/EduHub.Domain`](src/EduHub.Domain) |
| Console demo (7 bước + bước thử vi phạm luật) | 20 | [`src/EduHub.Console/Program.cs`](src/EduHub.Console/Program.cs) |
| Git / Pull Request (≥ 3 commit, Conventional Commits) | 10 | lịch sử nhánh `Chương-1` |

### Cấu trúc project

```text
EduHub.slnx
├── docs/ch01/
│   ├── 01-user-stories.md
│   ├── 02-class-diagram.md
│   └── demo-output.png
└── src/
    ├── EduHub.Domain/
    │   ├── Enums/DomainEnums.cs
    │   └── Entities/{Member,Club,Event,Registration,CheckIn}.cs
    └── EduHub.Console/
        └── Program.cs
```

---

## 2. Mở và chạy trong Visual Studio

1. Yêu cầu: **.NET 10 SDK**, Visual Studio 2022/2026 (đã cài sẵn trên máy).
2. Visual Studio → **Open a project or solution** → chọn `EduHub.slnx`.
3. Chọn `EduHub.Console` làm startup project → nhấn **F5**.

Hoặc chạy bằng CLI:

```powershell
dotnet build EduHub.slnx
dotnet run --project src/EduHub.Console/EduHub.Console.csproj
```

---

## 3. Luồng demo (7 bước + bước 8)

1. Tạo CLB `CLB Cong nghe DTHU`.
2. Thêm 3 thành viên **qua `AddMember()`** (không sửa list trực tiếp).
3. Tạo sự kiện với sức chứa `2` (để thử trường hợp hết chỗ).
4. 2 sinh viên đăng ký → phiếu `Pending`.
5. Xác nhận cả 2 phiếu → `Confirmed`.
6. Check-in: một bằng `QR`, một bằng `Manual`.
7. In **báo cáo tham dự**: số đăng ký / sức chứa, số đã check-in, trạng thái từng người.
8. Thử 4 thao tác vi phạm luật: xác nhận phiếu đã huỷ, đăng ký khi hết chỗ,
   check-in phiếu `Pending`, thêm trùng thành viên → đều bị từ chối có thông báo.

### Kết quả chạy `dotnet run`

![Kết quả demo EduHub Ch01](docs/ch01/demo-output.png)

```text
====================================================
 EduHub - Ch01: Domain Modeling + 7-step demo
====================================================

1. Tao CLB: CLB Cong nghe DTHU
2. Them 3 thanh vien: Nguyen Van A, Tran Thi B, Le Van C
3. Tao su kien: Workshop ASP.NET Core | suc chua 2 | Phong A101
4. Nguyen Van A dang ky -> Pending
4. Tran Thi B dang ky -> Pending
5. Da xac nhan 2 phieu
6. Check-in:
   - Check-in ... luc ... bang QR
   - Check-in ... luc ... bang Manual

7. BAO CAO THAM DU
   Su kien        : Workshop ASP.NET Core
   Da dang ky / suc chua : 2/2
   Da check-in    : 2
   - Nguyen Van A    Confirmed  Da check-in
   - Tran Thi B      Confirmed  Da check-in
   - Le Van C        Chua dang ky Chua check-in

8. THU VI PHAM LUAT (mong doi co loi)
   [+] Khong the xac nhan phieu dang o trang thai Cancelled
   [+] Su kien 'Workshop ASP.NET Core' da het cho
   [+] Chi phieu Confirmed moi duoc check-in
   [+] Nguyen Van A da la thanh vien cua CLB

Hoan tat demo Ch01.
```

---

## 4. Cách thiết kế áp dụng

- **Encapsulation:** mọi property dùng `private set`; danh sách thành viên lộ ra dưới dạng
  `IReadOnlyList<Member>`; muốn thay đổi phải đi qua method hành vi (`AddMember`, `Confirm`, ...).
- **Factory `Create()` + constructor private:** không `new Member(...)` từ ngoài;
  dữ liệu sai bị chặn ngay khi tạo (`throw ArgumentException`).
- **Enum thay chuỗi:** `MemberStatus`, `RegistrationStatus`, hằng `CheckInMethod.Manual/QR`.
- **Khoá ngoại:** `Event.ClubId`, `Registration.MemberId/EventId`, `CheckIn.RegistrationId`.
- **Quan hệ:** `Club 1—* Event`, `Member 1—* Registration`, `Event 1—* Registration`,
  `Registration 1—0..1 CheckIn`, `Member *—* Club` (bảng trung gian ở Ch04).
- Chapter này **chưa dùng database/API** — đúng yêu cầu PDF.

---

## 5. Commit & nộp bài

```bash
git switch "Chương-1"
git add .
git commit -m "feat(xxx): ..."      # Conventional Commits
git push -u origin "Chương-1"
```

Pull Request `Chương-1 → main`, tiêu đề **"Chương 1"**, mô tả đủ *what / why / how to test*.
Lịch sử nhánh có 3 commit theo quy ước `type(scope): subject`

(`feat`, `fix`, `docs`, `refactor`, `test`, `chore`).

> Lưu ý: Git không cho dấu cách trong tên nhánh nên nhánh dùng `Chương-1`;
> tiêu đề PR vẫn là `Chương 1`.
