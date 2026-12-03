# Bài tập Ch01 — User Stories (EduHub)

Domain: hệ thống quản lý câu lạc bộ và sự kiện sinh viên.
3 vai trò (actor): **Sinh viên (Member)**, **Ban CLB (Club board)**, **Quản trị viên (Admin)**.

> Mỗi story có ít nhất 2 tiêu chí nghiệm thu viết theo mẫu Given / When / Then.
> Các story dưới đây tự viết, không chép 6 story mẫu trong slide.

---

## US-01 · Sinh viên gia nhập một CLB

> *Là sinh viên, tôi muốn tham gia CLB để được tính là thành viên và nhận thông báo sự kiện.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** tên tôi chưa có trong `club.Members`, **when** ban CLB gọi `club.AddMember(tôi)`, **then** tôi xuất hiện trong danh sách và `MemberCount()` tăng thêm 1. |
| 2 | **Given** tôi đã là thành viên, **when** gọi `AddMember(tôi)` lần nữa, **then** hệ thống ném `InvalidOperationException` và số thành viên không đổi. |

## US-02 · Sinh viên đăng ký sự kiện còn chỗ

> *Là sinh viên, tôi muốn đăng ký sự kiện để giữ chỗ tham dự trước ngày diễn ra.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** sự kiện còn chỗ (`HasCapacity(count) == true`) và tôi đang Active, **when** gọi `Registration.Create(tôi, sự_kiện, count)`, **then** phiếu được tạo với trạng thái `Pending`. |
| 2 | **Given** số phiếu đã đạt `Capacity`, **when** tôi đăng ký, **then** hệ thống báo "hết chỗ" và không tạo phiếu mới. |

## US-03 · Sinh viên check-in tại sự kiện

> *Là sinh viên đã đăng ký, tôi muốn check-in bằng QR để chứng minh mình có mặt.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** phiếu đăng ký của tôi ở trạng thái `Confirmed`, **when** gọi `CheckIn.Create(phiếu, CheckInMethod.QR)`, **then** một `CheckIn` được tạo với `Method = "QR"`. |
| 2 | **Given** phiếu đang `Pending` hoặc đã `Cancelled`, **when** thử check-in, **then** hệ thống từ chối với thông báo rõ ràng. |

## US-04 · Ban CLB mở một sự kiện mới

> *Là ban tổ chức CLB, tôi muốn tạo sựkiện gắn với CLB của mình để sinh viên biết và đăng ký.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** tiêu đề hợp lệ và `Capacity > 0`, **when** gọi `Event.Create(club.Id, ...)`, **then** sự kiện được tạo và `ClubId` đúng bằng CLB hiện tại. |
| 2 | **Given** tiêu đề để trống hoặc `Capacity <= 0`, **when** tạo sự kiện, **then** hệ thống báo lỗi (`ArgumentException` / `ArgumentOutOfRangeException`). |

## US-05 · Ban CLB xem báo cáo tham dự

> *Là ban CLB, tôi muốn xem báo cáo tham dự để biết bao nhiêu người đăng ký và bao nhiêu người đã đến.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** sự kiện có 2 phiếu đăng ký và 2 lần check-in, **when** chạy demo in báo cáo, **then** hiển thị `2/2` và số người đã check-in là `2`. |
| 2 | **Given** một thành viên đăng ký nhưng chưa check-in, **when** xem báo cáo, **then** dòng của người đó hiện "Chưa check-in". |

## US-06 · Admin ngừng tư cách một thành viên

> *Là quản trị viên, tôi muốn ngừng tư cách thành viên vi phạm nội quy nhưng vẫn giữ lại lịch sử tham gia.*

| # | Tiêu chí nghiệm thu |
|---|---------------------|
| 1 | **Given** thành viên đang `Active`, **when** gọi `Deactivate()`, **then** `IsActive()` trả về `false`. |
| 2 | **Given** thành viên đã bị ngừng, **when** người đó thử đăng ký sự kiện, **then** bị từ chối, còn các `Registration` cũ vẫn được giữ nguyên. |

---

## Ánh xạ vai trò → story

| Vai trò | Story |
|---------|-------|
| Sinh viên | US-01, US-02, US-03 |
| Ban CLB | US-04, US-05 |
| Admin | US-06 |

## Từ story → entity

Danh từ chính được gạch chân trở thành entity: **Member**, **Club**, **Event**, **Registration**, **CheckIn**.
`Title`, `Capacity`, `Status` là thuộc tính (không phải entity riêng) vì chúng không tồn tại độc lập.
