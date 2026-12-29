using MealPlan.Domain.AppDbContextModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Roles = "ADMIN")]
public class AdminOrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminOrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _db.TblOrders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .OrderByDescending(o => o.OrderId)
            .Select(o => new
            {
                o.OrderId,
                o.OrderCode,
                CustomerName = o.User.FullName,
                CustomerRole = o.User.Role,
                DishName = o.Food != null ? o.Food.Name : o.SelectionType,
                MealType = o.Menu.MealType,
                MenuDate = o.Menu.MenuDate,
                o.Quantity,
                o.TotalPrice,
                o.PaymentStatus,
                o.PaymentMethod,
                o.OrderStatus,
                o.CreatedAt
            })
            .ToListAsync();

        return Ok(orders);
    }
}
