using Microsoft.AspNetCore.Mvc;
using ShopOnline.Domain.Entities;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

public class IndexModel(ShopService service) : CartPageModel(service)
{
    public IReadOnlyList<Product> Products => Shop.Products;

    public void OnGet() { }

    public IActionResult OnPostAdd(Guid productId)
    {
        try
        {
            Shop.AddToCart(CartId, productId, 1);
            TempData["Message"] = "Đã thêm vào giỏ hàng";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage();
    }
}
