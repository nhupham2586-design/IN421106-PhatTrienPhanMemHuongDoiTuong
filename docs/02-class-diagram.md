# 2 · Sơ đồ lớp (class diagram) — ShopOnline

Vẽ bằng Mermaid (dán trực tiếp vào GitHub README hoặc mở bằng draw.io).

```mermaid
classDiagram
    class Customer {
        +Guid Id
        +string FullName
        +string Email
        +string Phone
        +DateTime CreatedAt
        +CustomerStatus Status
        +Create(fullName, email, phone) Customer$
        +IsActive() bool
        +Suspend() void
    }
    class Product {
        +Guid Id
        +string Name
        +string Description
        +decimal Price
        +int Stock
        +bool IsActive
        +DateTime CreatedAt
        +Create(name, desc, price, stock) Product$
        +CanSell(qty) bool
        +ReduceStock(qty) void
        +AddStock(qty) void
        +StopSelling() void
    }
    class Cart {
        +Guid Id
        +Guid CustomerId «FK»
        +DateTime CreatedAt
        +IReadOnlyList~CartItem~ Items
        +int ItemCount
        +decimal TotalAmount
        +Create(customerId) Cart$
        +AddItem(product, qty) void
        +RemoveItem(productId) void
        +Clear() void
    }
    class CartItem {
        +Guid ProductId «FK»
        +string ProductName
        +decimal UnitPrice
        +int Quantity
        +decimal LineTotal
    }
    class Order {
        +Guid Id
        +Guid CustomerId «FK»
        +DateTime OrderDate
        +OrderStatus Status
        +IReadOnlyList~OrderItem~ Items
        +decimal TotalAmount
        +bool IsCancellable
        +Create(customerId, cart) Order$
        +MarkPaid() void
        +Ship() void
        +Complete() void
        +Cancel() void
    }
    class OrderItem {
        +Guid Id
        +Guid OrderId «FK»
        +Guid ProductId «FK»
        +string ProductName
        +decimal UnitPrice
        +int Quantity
        +decimal LineTotal
        +Create(...) OrderItem$
    }

    Customer "1" --> "*" Cart : CustomerId (FK)
    Customer "1" --> "*" Order : CustomerId (FK)
    Cart "1" *-- "0..*" CartItem : chứa
    CartItem "*" --> "1" Product : ProductId (FK)
    Order "1" *-- "1..*" OrderItem : chứa
    OrderItem "*" --> "1" Product : ProductId (FK)
```

## Quy ước thiết kế (đúng rubric Ch01)

| Quy ước | Cách làm trong code |
|---|---|
| `private set` | Mọi property chỉ có getter public, setter private. |
| Constructor private | `private Customer()`, `private Product()`, … — chặn `new`. |
| Tạo qua `Create()` | Factory method kiểm tra dữ liệu trước khi trả object. |
| Không dùng chuỗi rời rạc | `CustomerStatus`, `OrderStatus` là `enum`. |
| Bộ sưu tập an toàn | `IReadOnlyList<T>` + method `AddItem`/`RemoveItem`; field `List<T>` là `private readonly`. |
| Khoá ngoại (FK) | `Cart.CustomerId`, `Order.CustomerId`, `OrderItem.OrderId`, `OrderItem.ProductId`, `CartItem.ProductId`. Phía "nhiều" giữ FK. |
| Khoá chính (PK) | `Guid Id` do `Guid.NewGuid()` tạo trong `Create()`. |

## Bội số (multiplicity)

- `1` = đúng một · `*` = nhiều · `0..1` = không hoặc một · `1..*` = ít nhất một.

## Vòng đời đơn hàng

```mermaid
stateDiagram-v2
    [*] --> Pending: Order.Create(cart)
    Pending --> Paid: MarkPaid()
    Paid --> Shipped: Ship()
    Shipped --> Completed: Complete()
    Pending --> Cancelled: Cancel()
    Paid --> Cancelled: Cancel()
    Shipped --> Cancelled: Cancel()
    Completed --> [*]
    Cancelled --> [*]
```
