using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController : ControllerBase
{
    private static readonly List<Customer> Items =
    [
        new() { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
        new() { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
        new() { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
        new() { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
        new() { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
    ];

    [HttpGet]
    public IActionResult GetAll() => Ok(Items);

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = Items.FirstOrDefault(x => x.CustomerId == id);
        return item is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
        return Ok(Items.Where(x =>
            x.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            x.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList());
    }

    [HttpPost]
    public IActionResult Create(Customer input)
    {
        if (string.IsNullOrWhiteSpace(input.CustomerName) || string.IsNullOrWhiteSpace(input.PhoneNumber))
            return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
        if (Items.Any(x => x.PhoneNumber == input.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        input.CustomerId = Items.Count == 0 ? 1 : Items.Max(x => x.CustomerId) + 1;
        Items.Add(input);
        return CreatedAtAction(nameof(GetById), new { id = input.CustomerId }, input);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Customer input)
    {
        var item = Items.FirstOrDefault(x => x.CustomerId == id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(input.CustomerName) || string.IsNullOrWhiteSpace(input.PhoneNumber))
            return BadRequest(new { message = "Tên và số điện thoại không được để trống!" });
        if (Items.Any(x => x.CustomerId != id && x.PhoneNumber == input.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        item.CustomerName = input.CustomerName;
        item.PhoneNumber = input.PhoneNumber;
        item.Address = input.Address;
        item.RewardPoints = input.RewardPoints;
        item.MembershipRank = input.MembershipRank;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(x => x.CustomerId == id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
        Items.Remove(item);
        return NoContent();
    }
}
