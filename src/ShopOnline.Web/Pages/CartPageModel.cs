using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

/// <summary>PageModel dùng chung: lấy CartId từ session.</summary>
public abstract class CartPageModel(ShopService service) : PageModel
{
    protected readonly ShopService Shop = service;

    protected Guid CartId
    {
        get
        {
            var value = HttpContext.Session.GetString("CartId");
            if (Guid.TryParse(value, out var id)) return id;

            id = Guid.NewGuid();
            HttpContext.Session.SetString("CartId", id.ToString());
            return id;
        }
    }
}
