using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ADMIN")]
public class AdminFeedbackController : Controller
{
    private readonly ApiClient _api;

    public AdminFeedbackController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var res = await _api.GetAsync<ApiResponse<AdminDashboardDto>>("api/admin/dashboard?trendDays=30");
        return View(res?.Data ?? new AdminDashboardDto());
    }
}
