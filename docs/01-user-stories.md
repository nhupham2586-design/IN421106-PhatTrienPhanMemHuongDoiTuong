# 1 · User Stories — Web bán hàng ShopOnline

Cấu trúc: **Là [vai trò], tôi muốn [việc cần làm], để [lợi ích].**
Mỗi story có ít nhất 2 tiêu chí nghiệm thu theo mẫu Given / When / Then.

3 vai trò (actor): **Khách hàng**, **Nhân viên bán hàng**, **Quản trị viên**.

---

## Khách hàng

### US-01 — Xem danh sách sản phẩm
*Là khách hàng, tôi muốn xem các sản phẩm kèm giá và tồn kho, để quyết định mua.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** cửa hàng có 5 sản phẩm, **when** tôi mở trang chủ, **then** tôi thấy tên, mô tả, giá và số lượng tồn của cả 5 sản phẩm. |
| 2 | **Given** sản phẩm đã hết hàng (`Stock = 0`), **when** trang chủ hiển thị, **then** nút "Thêm vào giỏ" bị vô hiệu hoá. |

### US-02 — Thêm sản phẩm vào giỏ hàng
*Là khách hàng, tôi muốn thêm sản phẩm vào giỏ, để mua nhiều mặt hàng trong một đơn.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** sản phẩm còn tồn, **when** tôi bấm "Thêm vào giỏ", **then** giỏ hàng chứa sản phẩm đó với số lượng 1 và tổng tiền tăng tương ứng. |
| 2 | **Given** sản phẩm đã có trong giỏ, **when** tôi thêm tiếp, **then** số lượng tăng lên thay vì tạo dòng mới. |
| 3 | **Given** số lượng yêu cầu vượt tồn kho, **when** tôi thêm, **then** hệ thống từ chối và báo "Vượt tồn kho". |

### US-03 — Đặt hàng
*Là khách hàng, tôi muốn điền thông tin và đặt hàng, để đơn hàng được ghi nhận.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** giỏ hàng có ít nhất một sản phẩm, **when** tôi gửi thông tin hợp lệ, **then** một `Order` ở trạng thái `Pending` được tạo và giỏ hàng được xoá. |
| 2 | **Given** giỏ hàng trống hoặc email sai định dạng, **when** tôi gửi, **then** không có đơn nào được tạo và có thông báo lỗi. |
| 3 | **Given** đơn được tạo thành công, **when** xem chi tiết đơn, **then** tồn kho của các sản phẩm đã mua được trừ đi đúng số lượng. |

---

## Nhân viên bán hàng

### US-04 — Xác nhận thanh toán đơn hàng
*Là nhân viên, tôi muốn xác nhận đơn đã thanh toán, để bắt đầu xử lý giao hàng.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** đơn ở trạng thái `Pending`, **when** tôi bấm "Xác nhận thanh toán", **then** trạng thái chuyển thành `Paid`. |
| 2 | **Given** đơn ở trạng thái `Cancelled`, **when** tôi thử xác nhận, **then** thao tác bị từ chối và hiển thị lý do. |

### US-05 — Cập nhật tiến độ đơn hàng
*Là nhân viên, tôi muốn chuyển đơn sang Giao hàng / Hoàn tất, để khách biết trạng thái.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** đơn `Paid`, **when** tôi bấm "Giao hàng", **then** trạng thái là `Shipped`. |
| 2 | **Given** đơn `Shipped`, **when** tôi bấm "Hoàn tất", **then** trạng thái là `Completed` và không còn nút huỷ. |

### US-06 — Huỷ đơn hàng
*Là nhân viên, tôi muốn huỷ đơn khi khách đổi ý, để không giao nhầm.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** đơn `Pending` hoặc `Paid`, **when** tôi bấm "Huỷ", **then** trạng thái là `Cancelled`. |
| 2 | **Given** đơn `Completed`, **when** tôi thử huỷ, **then** hệ thống từ chối với thông báo phù hợp. |

---

## Quản trị viên

### US-07 — Thêm sản phẩm mới
*Là quản trị viên, tôi muốn thêm sản phẩm với giá và tồn kho, để mở bán mặt hàng mới.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** tên sản phẩm, giá > 0 và tồn ≥ 0, **when** tôi tạo, **then** sản phẩm xuất hiện trên trang chủ với `IsActive = true`. |
| 2 | **Given** tên trống hoặc giá ≤ 0, **when** tôi tạo, **then** `Product.Create` ném `ArgumentException` / `ArgumentOutOfRangeException`, không có sản phẩm nào được lưu. |

### US-08 — Cập nhật tồn kho và ngừng bán
*Là quản trị viên, tôi muốn nhập thêm hàng hoặc ngừng bán, để giữ dữ liệu kho chính xác.*

| # | Tiêu chí nghiệm thu |
|---|---|
| 1 | **Given** sản phẩm có tồn 8, **when** tôi nhập thêm 5, **then** tồn kho là 13. |
| 2 | **Given** sản phẩm hết hàng, **when** tôi gọi `StopSelling()`, **then** `IsActive = false` và nút mua bị vô hiệu hoá. |

---

## Ánh xạ sang mã nguồn

| Story | Entity / method tương ứng | Trang web |
|---|---|---|
| US-01 | `Product.Create`, `Product.CanSell` | `/Index` |
| US-02 | `Cart.AddItem`, `CartItem.Increase` | `/Index`, `/Cart` |
| US-03 | `Customer.Create`, `Order.Create`, `Product.ReduceStock` | `/Checkout`, `/OrderDetails` |
| US-04–US-06 | `Order.MarkPaid`, `Ship`, `Complete`, `Cancel` | `/Orders` |
| US-07–US-08 | `Product.Create`, `AddStock`, `StopSelling` | Domain (chưa có trang admin) |
