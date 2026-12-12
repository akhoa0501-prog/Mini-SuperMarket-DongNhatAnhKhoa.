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

## Chạy WinForms
Mở Terminal thứ hai:
```powershell
dotnet run --project MiniSupermarket.WinForms
```
WinForms gọi API tại `http://localhost:5080/api/`. Hãy để Backend chạy trước khi mở WinForms.

## API chính
- `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=...`
- `POST /api/categories`, `PUT /api/categories/{id}`, `DELETE /api/categories/{id}`
- `GET /api/customers`, `GET /api/customers/{id}`, `GET /api/customers/search?keyword=...`
- `POST /api/customers`, `PUT /api/customers/{id}`, `DELETE /api/customers/{id}`

Dữ liệu đang lưu trong RAM, vì vậy sẽ trở về dữ liệu mẫu khi khởi động lại Backend.

## Ghi chú
Project WinForms cần chạy trên Windows. Solution có thể mở bằng VS Code, nhưng Visual Studio 2022 thường thuận tiện hơn khi làm bài Windows Forms.
