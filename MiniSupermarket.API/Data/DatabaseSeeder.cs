using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

// Dữ liệu minh họa, không phải dữ liệu khách hàng/doanh thu thật.
public static class DatabaseSeeder
{
    private static readonly (string Name, string Description, string Product, int Cost, int Price, int Stock, string Unit)[] Catalog =
    [
        ("Đặc sản Tây Bắc", "Đặc sản vùng núi Tây Bắc", "Thịt trâu gác bếp 200g", 120000, 165000, 35, "Gói"),
        ("Đặc sản Hà Nội", "Quà và món ăn truyền thống Hà Nội", "Ô mai mơ gừng 200g", 42000, 59000, 80, "Hộp"),
        ("Đặc sản Đông Bắc", "Đặc sản các tỉnh Đông Bắc", "Miến dong Cao Bằng 500g", 31000, 45000, 65, "Gói"),
        ("Đặc sản Thanh Hóa", "Đặc sản xứ Thanh", "Bánh gai Tứ Trụ", 8000, 12000, 60, "Cái"),
        ("Đặc sản Nghệ An", "Quà quê xứ Nghệ", "Kẹo cu đơ 250g", 33000, 47000, 70, "Gói"),
        ("Đặc sản Huế", "Hương vị cố đô", "Mè xửng Huế 300g", 35000, 49000, 75, "Gói"),
        ("Đặc sản Đà Nẵng", "Quà miền Trung", "Bánh khô mè 200g", 28000, 39000, 50, "Hộp"),
        ("Đặc sản Quảng Ngãi", "Món ngon Quảng Ngãi", "Kẹo gương đậu phộng 200g", 26000, 38000, 55, "Gói"),
        ("Đặc sản Tây Nguyên", "Nông sản và cà phê Tây Nguyên", "Cà phê rang xay Buôn Ma Thuột 250g", 78000, 105000, 40, "Gói"),
        ("Đặc sản Đà Lạt", "Rau củ, trái cây chế biến", "Mứt dâu tây Đà Lạt 200g", 49000, 69000, 45, "Hũ"),
        ("Đặc sản Tây Ninh", "Gia vị Tây Ninh", "Muối tôm Tây Ninh 200g", 25000, 35000, 90, "Hũ"),
        ("Đặc sản miền Tây", "Quà bánh đồng bằng sông Cửu Long", "Kẹo dừa Bến Tre 250g", 31000, 45000, 85, "Gói"),
        ("Bánh tráng & Khô ăn vặt", "Các loại bánh tráng và đồ khô", "Bánh tráng trộn 150g", 15000, 25000, 100, "Gói"),
        ("Snack & Hạt rang", "Snack, hạt và đồ nhâm nhi", "Hạt điều rang muối 200g", 67000, 89000, 65, "Hũ"),
        ("Trái cây sấy & Mứt", "Trái cây sấy và mứt ăn vặt", "Xoài sấy dẻo 200g", 42000, 59000, 60, "Gói")
    ];

    public static async Task SeedAsync(AppDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var hasher = new PasswordHasher<User>();
        var users = new List<User>();
        for (var i = 1; i <= 15; i++)
        {
            var username = i switch
            {
                1 => "admin", 2 => "cashier", 3 => "warehouse",
                <= 9 => $"cashier{i - 2:00}", _ => $"warehouse{i - 9:00}"
            };
            var user = await db.Users.SingleOrDefaultAsync(x => x.Username == username);
            if (user is null)
            {
                var role = i == 1 ? "Admin" : i == 3 || i >= 10 ? "Warehouse" : "Cashier";
                user = new User { Username = username, FullName = $"Nhân viên mẫu {i:00}", Role = role, IsActive = true };
                user.PasswordHash = hasher.HashPassword(user, "123456");
                db.Users.Add(user);
            }
            users.Add(user);
        }
        var categories = new List<Category>();
        var customers = new List<Customer>();
        string[] ranks = ["Chuẩn", "Bạc", "Vàng", "Bạch Kim"];
        for (var i = 0; i < Catalog.Length; i++)
        {
            var row = Catalog[i];
            var category = await db.Categories.SingleOrDefaultAsync(x => x.CategoryName == row.Name);
            if (category is null)
            {
                category = new Category { CategoryName = row.Name, Description = row.Description };
                db.Categories.Add(category);
            }
            categories.Add(category);

            // Dãy số minh họa, không dùng để liên hệ thực tế.
            var phone = $"00000000{i + 1:00}";
            var customer = await db.Customers.SingleOrDefaultAsync(x => x.PhoneNumber == phone);
            if (customer is null)
            {
                customer = new Customer
                {
                    CustomerName = $"Khách hàng mẫu {i + 1:00}", PhoneNumber = phone,
                    Address = $"Địa chỉ mẫu {i + 1:00}, TP. HCM", RewardPoints = 20 * i,
                    MembershipRank = ranks[i % ranks.Length]
                };
                db.Customers.Add(customer);
            }
            customers.Add(customer);
        }
        await db.SaveChangesAsync();

        var products = new List<Product>();
        for (var i = 0; i < Catalog.Length; i++)
        {
            var row = Catalog[i];
            var barcode = $"DEMO{(i + 1):000000}";
            var product = await db.Products.SingleOrDefaultAsync(x => x.Barcode == barcode);
            if (product is null)
            {
                product = new Product
                {
                    Barcode = barcode, ProductName = row.Product, CategoryId = categories[i].CategoryId,
                    CostPrice = row.Cost, SellingPrice = row.Price, StockQuantity = row.Stock,
                    Unit = row.Unit
                };
                db.Products.Add(product);
            }
            products.Add(product);
        }
        await db.SaveChangesAsync();

        // Một mặt hàng trên mỗi hóa đơn: 15 hóa đơn và đúng 15 chi tiết.
        // Tồn kho ở trên là tồn cuối mẫu; không trừ tồn lại khi chạy seed.
        var cashiers = users.Where(x => x.Role == "Cashier").ToList();
        if (cashiers.Count == 0) throw new InvalidOperationException("Cần ít nhất một tài khoản Cashier.");
        for (var i = 0; i < Catalog.Length; i++)
        {
            var code = $"HD-DEMO-{i + 1:000}";
            if (await db.Orders.AnyAsync(x => x.OrderCode == code)) continue;
            var quantity = i % 3 + 1;
            var price = products[i].SellingPrice;
            var order = new Order
            {
                OrderCode = code, CreatedDate = new DateTime(2026, 12, 1).AddDays(i).AddHours(9),
                CashierUsername = cashiers[i % cashiers.Count].Username,
                CustomerId = customers[i].CustomerId, TotalItems = quantity,
                FinalAmount = quantity * price, RewardPoints = (int)(quantity * price / 10000m)
            };
            db.Orders.Add(order);
            await db.SaveChangesAsync();
            db.OrderDetails.Add(new OrderDetail
            {
                OrderId = order.OrderId, ProductId = products[i].ProductId,
                Quantity = quantity, UnitPrice = price, LineTotal = quantity * price
            });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
