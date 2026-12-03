using Microsoft.AspNetCore.Mvc;
using ShopOnline.Domain.Entities;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

public class CartModel(ShopService service) : CartPageModel(service)
{
    public Cart? Cart { get; private set; }

    public void OnGet() => Cart = Shop.GetCart(CartId);

    public IActionResult OnPostRemove(Guid productId)
    {
        try
        {
            Shop.RemoveFromCart(CartId, productId);
            TempData["Message"] = "Đã xoá sản phẩm khỏi giỏ";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage();
    }
}
