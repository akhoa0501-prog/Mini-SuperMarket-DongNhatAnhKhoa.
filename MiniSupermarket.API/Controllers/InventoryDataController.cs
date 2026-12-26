using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

// Các endpoint chỉ đọc dùng để đối chiếu dữ liệu 6 bảng trong Swagger.
[ApiController]
[Authorize]
public class InventoryDataController(AppDbContext db) : ControllerBase
{
    [HttpGet("api/products")]
    public async Task<IActionResult> Products() => Ok(await db.Products.AsNoTracking().OrderBy(x => x.ProductId).ToListAsync());

    [HttpGet("api/users")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Users() => Ok(await db.Users.AsNoTracking().OrderBy(x => x.UserId)
        .Select(x => new { x.UserId, x.Username, x.FullName, x.Role, x.IsActive }).ToListAsync());

    [HttpGet("api/orders")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Orders() => Ok(await db.Orders.AsNoTracking().OrderBy(x => x.OrderId).ToListAsync());

    [HttpGet("api/orderdetails")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> OrderDetails() => Ok(await db.OrderDetails.AsNoTracking().OrderBy(x => x.OrderDetailId).ToListAsync());

    [HttpGet("api/seed-counts")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Counts() => Ok(new
    {
        Users = await db.Users.CountAsync(), Categories = await db.Categories.CountAsync(),
        Products = await db.Products.CountAsync(), Customers = await db.Customers.CountAsync(),
        Orders = await db.Orders.CountAsync(), OrderDetails = await db.OrderDetails.CountAsync()
    });
}
