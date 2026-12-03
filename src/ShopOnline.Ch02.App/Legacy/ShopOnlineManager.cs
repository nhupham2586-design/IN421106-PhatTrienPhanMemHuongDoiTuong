using ShopOnline.Ch02.Domain.Entities;

namespace ShopOnline.Ch02.App.Legacy;

/// <summary>
/// GIỮ LẠI ĐỂ ĐỐI CHIẾU - đây là "God class" trước khi refactor.
/// Không được dùng trong Program.cs; chi tiết vi phạm SOLID xem
/// docs/ch02/01-solid-analysis.md.
/// </summary>
public sealed class ShopOnlineManager
{
    private readonly List<Product> _products = new();
    private readonly List<Order> _orders = new();

    public void PlaceOrder(
        string customerName, string email, string phone,
        Guid productId, int quantity, string channel)
    {
        // 1) SRP: tự kiểm tra dữ liệu đầu vào
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Tên trống");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email sai");

        // 2) SRP: vừa tạo khách, vừa tạo giỏ, vừa tạo đơn, vừa trừ tồn kho
        var customer = Customer.Create(customerName, email, phone);
        var product = _products.First(p => p.Id == productId);
        var cart = Cart.Create(customer.Id);
        cart.AddItem(product, quantity);
        var order = Order.Create(customer.Id, cart);
        product.ReduceStock(quantity);
        _orders.Add(order);

        // 3) DIP: ghi log thẳng ra File từ trong logic nghiệp vụ
        File.AppendAllText("shop-log.txt", $"Created order {order.Id}");

        // 4) OCP: mỗi thêm kênh phải sửa chuỗi if/else này
        if (channel == "Email")
            Console.WriteLine($"[EMAIL] to {email}: order created");
        else if (channel == "Sms")
            Console.WriteLine($"[SMS] to {phone}: order created");
        else
            Console.WriteLine("[?] channel khong hop le");

        // 5) SRP: còn tự in báo cáo
        Console.WriteLine($"Report: {_orders.Count} orders, total {_orders.Sum(o => o.TotalAmount)}");
    }
}
