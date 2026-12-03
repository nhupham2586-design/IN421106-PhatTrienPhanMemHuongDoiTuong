# Bài tập Ch03 — API, Swagger & Unit test

## 1. Endpoint & status code

Chạy API rồi mở **http://localhost:5210/swagger** → chọn endpoint → **Try it out** → **Execute**.

### `ProductsController` (bắt buộc) — `api/products`

| Method | Route | Tình huống | Status |
|--------|-------|-----------|--------|
| GET | `/api/products` | Luôn thành công (có thể rỗng) | **200** |
| GET | `/api/products/{id:guid}` | Có sản phẩm / không có | **200 / 404** |
| POST | `/api/products` | Tạo được (kèm `Location`) / tên trống, giá ≤ 0 | **201 / 400** |
| DELETE | `/api/products/{id:guid}` | Xoá được / không có | **204 / 404** |

### `OrdersController` (bonus +10) — `api/orders`

| Method | Route | Tình huống | Status |
|--------|-------|-----------|--------|
| GET | `/api/orders` | Danh sách đơn | **200** |
| GET | `/api/orders/{id:guid}` | Có / không có | **200 / 404** |
| POST | `/api/orders` | Tạo đơn / sai dữ liệu / hết sản phẩm / hết hàng | **201 / 400 / 404 / 409** |

Route dùng **danh từ số nhiều**, động từ nằm ở method HTTP; `id` nằm trong path
và có constraint `:guid` (PDF slide 3.3.2).

Swagger bật **chỉ khi Development**:

```csharp
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
```

![Swagger UI](swagger-ui.png)

## 2. Unit test Application bằng Moq

Handler chỉ phụ thuộc interface nên thay repo thật bằng `Mock<IProductRepository>`;
không cần database, không cần chạy web (slide 3.5.1).

| Test | Kỹ thuật Moq | Kết quả |
|------|--------------|---------|
| `CreateProduct_WithValidName_ReturnsCreatedProductAndSavesOnce` | `Verify(AddAsync, Times.Once)` | Passed |
| `CreateProduct_WithEmptyName_ThrowsArgumentExceptionAndNeverSaves` | `Verify(AddAsync, Times.Never)` | Passed |
| `GetProductById_WhenIdExists_ReturnsCorrectProduct` | `Setup(...).ReturnsAsync(product)` | Passed |
| `GetProductById_WhenIdMissing_ReturnsNull` *(tự viết)* | `Setup(...).ReturnsAsync(null)` | Passed |
| `DeleteProduct_WhenIdMissing_ThrowsKeyNotFoundException` | `Setup(DeleteAsync).ReturnsAsync(false)` | Passed |
| `CreateOrder_WhenProductMissing_ThrowsKeyNotFoundExceptionAndNeverSaves` | `Setup` + `Verify(AddAsync, Never)` | Passed |
| `CreateOrder_WithValidProduct_ReturnsPendingOrderAndSaves` | `Setup` + `Verify(UpdateAsync, Once)` | Passed |

Mỗi test theo **Arrange – Act – Assert**, tên dạng `Method_TìnhHuống_KếtQuả`.

![dotnet test](dotnet-test.png)

Chạy lại:

```powershell
dotnet test ShopOnline.Ch03.slnx
# Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7
```
