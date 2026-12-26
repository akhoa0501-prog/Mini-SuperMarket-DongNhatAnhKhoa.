using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Customers.AsNoTracking().OrderBy(x => x.CustomerId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await db.Customers.FindAsync(id);
        return item is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
        return Ok(await db.Customers.AsNoTracking().Where(x => x.CustomerName.Contains(keyword) || x.PhoneNumber.Contains(keyword)).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer input)
    {
        if (string.IsNullOrWhiteSpace(input.CustomerName) || string.IsNullOrWhiteSpace(input.PhoneNumber)) return BadRequest(new { message = "Tên và số điện thoại không được để trống!" });
        if (await db.Customers.AnyAsync(x => x.PhoneNumber == input.PhoneNumber)) return Conflict(new { message = "Số điện thoại này đã tồn tại!" });
        input.CustomerId = 0;
        db.Customers.Add(input);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.CustomerId }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer input)
    {
        var item = await db.Customers.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(input.CustomerName) || string.IsNullOrWhiteSpace(input.PhoneNumber)) return BadRequest(new { message = "Tên và số điện thoại không được để trống!" });
        if (await db.Customers.AnyAsync(x => x.CustomerId != id && x.PhoneNumber == input.PhoneNumber)) return Conflict(new { message = "Số điện thoại này đã tồn tại!" });
        item.CustomerName = input.CustomerName;
        item.PhoneNumber = input.PhoneNumber;
        item.Address = input.Address;
        item.RewardPoints = input.RewardPoints;
        item.MembershipRank = input.MembershipRank;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Customers.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
        if (await db.Orders.AnyAsync(x => x.CustomerId == id)) return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa!" });
        db.Customers.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
