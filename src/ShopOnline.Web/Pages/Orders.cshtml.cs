using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopOnline.Domain.Entities;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

/// <summary>Trang nhân viên: xem đơn, xác nhận thanh toán, huỷ, giao, hoàn tất.</summary>
public class OrdersModel(ShopService service) : PageModel
{
    public IReadOnlyList<Order> Orders => service.Orders;

    public void OnGet() { }

    public IActionResult OnPostConfirm(Guid id) => Change(id, service.ConfirmOrder, "Đã xác nhận thanh toán");
    public IActionResult OnPostShip(Guid id) => Change(id, service.ShipOrder, "Đã giao đơn hàng");
    public IActionResult OnPostComplete(Guid id) => Change(id, service.CompleteOrder, "Đã hoàn tất đơn hàng");
    public IActionResult OnPostCancel(Guid id) => Change(id, service.CancelOrder, "Đã huỷ đơn hàng");

    private IActionResult Change(Guid id, Action<Guid> action, string successMessage)
    {
        try
        {
            action(id);
            TempData["Message"] = successMessage;
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage();
    }
}
