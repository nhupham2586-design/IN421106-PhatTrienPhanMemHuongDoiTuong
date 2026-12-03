# Bài tập Ch01 — Sơ đồ lớp EduHub

Sơ đồ lớp sơ bộ cho 5 entity, kèm thuộc tính, hành vi, bội số và khoá ngoại (FK).

```mermaid
classDiagram
    direction LR

    class Member {
        -Guid Id
        -string Name
        -string Email
        -string StudentCode
        -DateTime JoinedAt
        -MemberStatus Status
        +Create(name, email, studentCode) Member
        +IsActive() bool
        +Deactivate() void
    }

    class Club {
        -Guid Id
        -string Name
        -string Description
        -DateTime CreatedAt
        -List~Member~ _members
        +Create(name, description) Club
        +AddMember(member) void
        +MemberCount() int
        +HasMember(member) bool
    }

    class Event {
        -Guid Id
        -Guid ClubId
        -string Title
        -DateTime Date
        -int Capacity
        -bool IsOnline
        +Create(clubId, title, date, capacity, isOnline) Event
        +HasCapacity(registeredCount) bool
        +GetLocation() string
    }

    class Registration {
        -Guid Id
        -Guid MemberId
        -Guid EventId
        -DateTime RegisteredAt
        -RegistrationStatus Status
        +Create(member, evt, registeredCount) Registration
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        -Guid Id
        -Guid RegistrationId
        -DateTime CheckedInAt
        -string Method
        +Create(registration, method) CheckIn
        +Summary() string
    }

    Member "1" -- "*" Registration : đăng ký
    Event "1" -- "*" Registration : có
    Club "1" -- "*" Event : tổ chức
    Member "*" -- "*" Club : tham gia
    Registration "1" -- "0..1" CheckIn : điểm danh
```

## Quan hệ và khoá ngoại

| Quan hệ | Bội số | Khoá ngoại phía "nhiều" |
|---------|--------|--------------------------|
| Member — Club | `*` — `*` | bảng trung gian `ClubMember` (triển khai ở Ch04) |
| Club — Event | `1` — `*` | `Event.ClubId` |
| Member — Registration | `1` — `*` | `Registration.MemberId` |
| Event — Registration | `1` — `*` | `Registration.EventId` |
| Registration — CheckIn | `1` — `0..1` | `CheckIn.RegistrationId` |

**Khoá chính (PK):** `Id` kiểu `Guid`, tạo bằng `Guid.NewGuid()` trong factory.

## Quy ước thiết kế áp dụng trong code

- Mọi thuộc tính đều `private set` — chỉ class sở hữu được sửa.
- Constructor `private`: không `new Member(...)` từ bên ngoài; chỉ đi qua `Member.Create(...)`.
- `Create()` kiểm tra dữ liệu trước khi trả về đối tượng hợp lệ (`throw` khi sai).
- Danh sách thành viên lộ ra dưới dạng `IReadOnlyList<Member>`; muốn thêm phải qua `AddMember()`.
- Trạng thái dùng `enum` (`MemberStatus`, `RegistrationStatus`) thay vì chuỗi rải rác;
  phương thức check-in dùng hằng `CheckInMethod.Manual` / `CheckInMethod.QR`.
- Vòng đời phiếu đăng ký: `Pending` → `Confirmed` → `CheckIn`, hoặc `Pending/Confirmed` → `Cancelled`.

## Cách đọc bội số

- `1` = đúng một, `*` = nhiều, `0..1` = không hoặc một.
