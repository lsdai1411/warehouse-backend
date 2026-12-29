# Quy tắc tổ chức code — Back-end

## Lệnh
- Chạy SQL Server: `docker compose up -d --wait`
- Build: `dotnet build Warehouse.Api`
- Chạy API: `dotnet run --project Warehouse.Api` (http://localhost:5080)
- Migration: trong `Warehouse.Api/`, `dotnet ef migrations add <Tên>` rồi `dotnet ef database update`

## Thư mục trong Warehouse.Api/
- `Controllers/` nhận request, gọi Service, trả kết quả. Không dùng DbContext, không chứa nghiệp vụ.
- `Services/` nghiệp vụ; mỗi service có interface, đăng ký trong `Program.cs`.
- `Dtos/` dữ liệu vào/ra API. Không trả Entity ra ngoài.
- `Entities/`, `Data/` mô hình EF Core, `AppDbContext`, seed.
- `Common/` hằng số dùng chung (`Roles`).
- `Middleware/`, `Auth/`, `OpenApi/` hạ tầng.

## Quy tắc
- Phân quyền bằng `[Authorize(Roles = Roles.Admin)]`, không viết chuỗi vai trò trực tiếp.
- Lỗi trả ProblemDetails: lỗi dự kiến dùng `Problem(...)` trong Controller, lỗi ngoài dự kiến để middleware xử lý.
- Thông báo cho người dùng viết bằng tiếng Việt.
- Số lượng và đơn giá dùng `decimal(18,2)`.
- Không ghi mật khẩu, khóa vào appsettings hay commit; dùng user-secrets và `.env`.

## Quyết định nghiệp vụ
- Vai trò: `Admin`, `Staff`.
- Bản đầu: phiếu được lưu với `Status = Confirmed`.

## Quy trình Git

- Mỗi chức năng làm trên nhánh `feature/<tên>` tách từ `develop`.
- Chạy thử đạt mới gộp vào `develop`.
- Chỉ gộp vào `main` khi người dùng yêu cầu.
- Không force push.
