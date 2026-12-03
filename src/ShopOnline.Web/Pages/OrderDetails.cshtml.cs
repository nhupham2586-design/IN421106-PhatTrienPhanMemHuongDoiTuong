using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopOnline.Domain.Entities;
using ShopOnline.Web.Services;

namespace ShopOnline.Web.Pages;

public class OrderDetailsModel(ShopService service) : PageModel
{
    public Order? Order { get; private set; }

    public void OnGet(Guid id) => Order = service.GetOrder(id);
}
