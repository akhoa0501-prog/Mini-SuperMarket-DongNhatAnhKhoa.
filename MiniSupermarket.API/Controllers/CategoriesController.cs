using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Categories.AsNoTracking().OrderBy(x => x.CategoryId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await db.Categories.FindAsync(id);
        return item is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        return Ok(await db.Categories.AsNoTracking().Where(x => x.CategoryName.Contains(keyword)).ToListAsync());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Category input)
    {
        if (string.IsNullOrWhiteSpace(input.CategoryName)) return BadRequest(new { message = "Tên không được trống!" });
        if (await db.Categories.AnyAsync(x => x.CategoryName == input.CategoryName)) return Conflict(new { message = "Nhóm hàng đã tồn tại!" });
        input.CategoryId = 0;
        db.Categories.Add(input);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.CategoryId }, input);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, Category input)
    {
        var item = await db.Categories.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(input.CategoryName)) return BadRequest(new { message = "Tên không được trống!" });
        if (await db.Categories.AnyAsync(x => x.CategoryId != id && x.CategoryName == input.CategoryName)) return Conflict(new { message = "Nhóm hàng đã tồn tại!" });
        item.CategoryName = input.CategoryName;
        item.Description = input.Description;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Categories.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        if (await db.Products.AnyAsync(x => x.CategoryId == id)) return Conflict(new { message = "Nhóm hàng đang có sản phẩm, không thể xóa!" });
        db.Categories.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
}
