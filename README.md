# DongNhatAnhKhoa — Mini Supermarket

Bài thực hành quản lý siêu thị mini: ASP.NET Core Web API + Windows Forms client.

## Yêu cầu
- Windows 10/11
- .NET 8 SDK
- VS Code (cài extension C# Dev Kit) hoặc Visual Studio 2022
- Kết nối internet lần đầu để restore gói NuGet Swagger

## Chạy Backend
Mở Terminal tại thư mục gốc:
```powershell
dotnet run --project MiniSupermarket.API
```
Mở Swagger: http://localhost:5080/swagger

## Đăng nhập JWT
- Tài khoản quản trị: `admin` / `123456`
- Tài khoản thu ngân: `cashier` / `123456`
- Endpoint đăng nhập: `POST /api/auth/login`
- Các API nghiệp vụ yêu cầu Bearer Token.
- Swagger có nút **Authorize** để nhập token theo định dạng `Bearer {token}`.

## Chạy WinForms
Mở Terminal thứ hai:
```powershell
dotnet run --project MiniSupermarket.WinForms
```
WinForms gọi API tại `http://localhost:5080/api/`. Hãy để Backend chạy trước khi mở WinForms.

## API chính
- `POST /api/auth/login`
- `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=...`
- `POST /api/categories`, `PUT /api/categories/{id}`, `DELETE /api/categories/{id}`
- `GET /api/customers`, `GET /api/customers/{id}`, `GET /api/customers/search?keyword=...`
- `POST /api/customers`, `PUT /api/customers/{id}`, `DELETE /api/customers/{id}`

Dữ liệu đang lưu trong RAM, vì vậy sẽ trở về dữ liệu mẫu khi khởi động lại Backend.

## Phân quyền
- `Admin` có toàn quyền quản lý nhóm hàng và khách hàng.
- `Cashier` có quyền xem, tìm kiếm, thêm và sửa khách hàng.
- Chỉ `Admin` mới được xóa khách hàng.
- Giao diện WinForms khóa nút xóa khách hàng khi đăng nhập bằng tài khoản thu ngân.

## Ghi chú
Project WinForms cần chạy trên Windows. Solution có thể mở bằng VS Code, nhưng Visual Studio 2022 thường thuận tiện hơn khi làm bài Windows Forms.
