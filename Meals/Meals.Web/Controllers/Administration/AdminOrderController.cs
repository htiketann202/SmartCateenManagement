using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ADMIN")]
public class AdminOrderController : Controller
{
    private readonly ApiClient _api;

    public AdminOrderController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var orders = await _api.GetAsync<List<AdminOrderItemViewModel>>("api/admin/orders")
            ?? new List<AdminOrderItemViewModel>();

        return View(orders);
    }
}

public class AdminOrderItemViewModel
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRole { get; set; } = string.Empty;
    public string DishName { get; set; } = string.Empty;
    public string MealType { get; set; } = string.Empty;
    public DateOnly MenuDate { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
