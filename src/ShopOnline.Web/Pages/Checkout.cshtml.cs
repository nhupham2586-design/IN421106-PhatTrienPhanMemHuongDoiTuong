using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ShopOnline.Domain.Entities;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

public class CheckoutModel(ShopService service) : CartPageModel(service)
{
    [BindProperty, Required(ErrorMessage = "Nhập họ tên")]
    public string FullName { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Nhập email"), EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Nhập số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    public Cart? Cart { get; private set; }

    public void OnGet() => Cart = Shop.GetCart(CartId);

    public IActionResult OnPost()
    {
        Cart = Shop.GetCart(CartId);
        if (!ModelState.IsValid) return Page();

        try
        {
            var order = Shop.PlaceOrder(CartId, FullName, Email, Phone);
            return RedirectToPage("/OrderDetails", new { id = order.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Cart = Shop.GetCart(CartId);
            return Page();
        }
    }
}
