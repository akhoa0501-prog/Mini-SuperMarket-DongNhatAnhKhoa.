# Đồng Nhật Anh Khoa – Cửa hàng Đặc sản Vùng miền & Đồ ăn vặt

**Đề tài:** Phát triển Hệ thống Quản lý Bán lẻ và Theo dõi Hàng tồn kho theo thời gian thực – Cửa hàng Đặc sản Vùng miền & Đồ ăn vặt.

ASP.NET Core Web API (.NET 8), Entity Framework Core 8, SQL Server, WinForms, JWT. Bản cập nhật này hoàn thành phần mô hình và dữ liệu mẫu theo tài liệu Database_Schema_MiniSupermarket_DoAn.docx, tích hợp đăng nhập và CRUD nhóm hàng/khách hàng với SQL Server. Chưa phải bản hoàn thiện nghiệp vụ POS, giao dịch thanh toán/trừ kho và cập nhật tồn kho thời gian thực.

## 1. Cấu hình SQL Server

Cần Windows 10/11, .NET 8 SDK, SQL Server (LocalDB hoặc SQL Server Express/Developer), Visual Studio 2022 hoặc VS Code. SSMS là tùy chọn để xem dữ liệu.

Mở `MiniSupermarket.API/appsettings.json`. Mặc định dùng SQL Server LocalDB:

    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"

Nếu máy dùng SQL Server Express, đổi ví dụ thành:

    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"

Nếu server hiện tại có tên khác, dùng đúng tên kết nối SSMS. Không dùng MySQL/XAMPP cho đồ án này. Nếu database MiniSupermarketDb đã có bảng nhưng chưa có migration khớp, hãy dùng tên database mới (ví dụ MiniSupermarketDb_DacSan) để kiểm thử, không xóa database cũ.

## 2. Tạo 6 bảng và seed đúng 15 bản ghi/bảng

PowerShell tại thư mục chứa DongNhatAnhKhoa.sln:

    dotnet restore
    dotnet build MiniSupermarket.API
    dotnet run --project MiniSupermarket.API -- --seed

Lệnh --seed áp dụng migration EF Core, chạy DatabaseSeeder và in số dòng. Không cần cài dotnet-ef để chạy lệnh này. Lần đầu cần kết nối NuGet. Kết quả trên database mới:

    Users=15, Categories=15, Products=15, Customers=15, Orders=15, OrderDetails=15

Seed chỉ thêm dữ liệu demo chưa tồn tại theo khóa định danh; chạy lại trên dữ liệu demo nguyên vẹn không tạo trùng hoặc tự trừ tồn kho. Nếu đã thêm dữ liệu ngoài demo, tổng có thể lớn hơn 15. Seeder không xóa dữ liệu cũ. Không chạy seed ở môi trường thật.

Các bảng theo Word:
- Users: tài khoản, mật khẩu băm, vai trò Admin/Cashier/Warehouse.
- Categories: 15 nhóm đặc sản và đồ ăn vặt.
- Products: 15 mặt hàng, giá vốn, giá bán, tồn kho, mã vạch demo.
- Customers: 15 hồ sơ giả lập, điểm và hạng thành viên.
- Orders: 15 hóa đơn mẫu của khách hàng và thu ngân.
- OrderDetails: 15 dòng hàng; mỗi hóa đơn mẫu gồm một dòng với số lượng 1–3. Thành tiền = đơn giá × số lượng; tổng hóa đơn khớp chi tiết.

Các khóa ngoại và ràng buộc unique/check được khai báo trong migration. Tồn kho seed là số lượng mẫu hiện tại, không phải lịch sử nhập/xuất hàng. Mã hàng, giá, khách hàng và hóa đơn chỉ là dữ liệu minh họa.

## 3. Chạy backend

    dotnet run --project MiniSupermarket.API

Swagger: http://localhost:5080/swagger

Đăng nhập `POST /api/auth/login`:

    { "username": "admin", "password": "123456" }

Tài khoản demo: admin / cashier / warehouse, đều có mật khẩu 123456. Các tài khoản khác trong Users cũng dùng mật khẩu demo; DB lưu PasswordHash, không lưu mật khẩu thô. Chỉ dùng trên máy học tập, không triển khai công khai.

Lấy thuộc tính token trong JSON; nhấn Authorize trên Swagger, dán token (không thêm chữ Bearer vì Swagger tự thêm). Các API GET dưới đây phải trả dữ liệu khi đăng nhập Admin:
- /api/seed-counts (số lượng 6 bảng)
- /api/users (không trả PasswordHash)
- /api/categories, /api/products, /api/customers, /api/orders, /api/orderdetails

CRUD và search Categories/Customers giữ nguyên đường dẫn cũ. Admin quản lý nhóm hàng; Admin và Cashier xem/thêm/sửa khách; chỉ Admin xóa khách. Không xóa nhóm đang có hàng hoặc khách đã có hóa đơn để bảo toàn khóa ngoại.

Có thể chạy file database/verify.sql trong SSMS (đổi USE nếu đổi tên database).

## 4. Chạy WinForms

Giữ backend đang chạy, mở terminal thứ hai:

    dotnet run --project MiniSupermarket.WinForms

Client vẫn dùng http://localhost:5080/api/. Đăng nhập và mở quản lý nhóm hàng/khách hàng như source ban đầu.

## 5. Phần cần phát triển tiếp theo đề tài

CRUD sản phẩm/nhập kho, màn hình POS, lập hóa đơn qua ADO.NET transaction hoặc transaction EF Core, kiểm tra đủ tồn và trừ kho trong cùng transaction, cập nhật màn hình tồn kho sau giao dịch (polling hoặc SignalR), thống kê. Không mô tả các phần này là đã hoàn thành trong bản bổ sung database.

## Tệp chính

- MiniSupermarket.API/Models: 6 entity
- MiniSupermarket.API/Data/AppDbContext.cs
- MiniSupermarket.API/Data/DatabaseSeeder.cs
- MiniSupermarket.API/Migrations: migration tạo schema và snapshot
- MiniSupermarket.API/Controllers: kết nối các endpoint với DB
- database/verify.sql: đếm 6 bảng và kiểm tra tổng hóa đơn
