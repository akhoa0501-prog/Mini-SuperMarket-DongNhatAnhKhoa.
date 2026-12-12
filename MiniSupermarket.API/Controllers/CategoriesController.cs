using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private static readonly List<Category> Items =
    [
        new() { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
        new() { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
        new() { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
        new() { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
        new() { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
    ];

    [HttpGet]
    public IActionResult GetAll() => Ok(Items);

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = Items.FirstOrDefault(x => x.CategoryId == id);
        return item is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        return Ok(Items.Where(x => x.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList());
    }

    [HttpPost]
    public IActionResult Create(Category input)
    {
        if (string.IsNullOrWhiteSpace(input.CategoryName))
            return BadRequest(new { message = "Tên không được trống!" });
        input.CategoryId = Items.Count == 0 ? 1 : Items.Max(x => x.CategoryId) + 1;
        Items.Add(input);
        return CreatedAtAction(nameof(GetById), new { id = input.CategoryId }, input);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Category input)
    {
        var item = Items.FirstOrDefault(x => x.CategoryId == id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(input.CategoryName))
            return BadRequest(new { message = "Tên không được trống!" });
        item.CategoryName = input.CategoryName;
        item.Description = input.Description;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(x => x.CategoryId == id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        Items.Remove(item);
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
        => Ok(new
        {
            message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini."
        });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
        => Ok(new
        {
            message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng."
        });
}
