# Quy tắc tổ chức code — Back-end

**Đầu mỗi phiên, đọc backend/docs/tien-do.md.**

## Lệnh
- Chạy SQL Server: `docker compose up -d --wait`
- Build: `dotnet build`
- Test: `dotnet test` (cần SQL Server đang chạy)
- Định dạng: `dotnet format`
- Chạy API: `dotnet run --project Warehouse.Api` (http://localhost:5080)
- Migration: trong `Warehouse.Api/`, `dotnet ef migrations add <Tên>` rồi `dotnet ef database update`

## Thư mục
- `Warehouse.slnx`, `Directory.Build.props` cấu hình chung.
- `Warehouse.Api/` API:
  - `Controllers/` nhận request, gọi Service, trả kết quả. Không dùng DbContext, không chứa nghiệp vụ.
  - `Services/` nghiệp vụ; mỗi service có interface, đăng ký trong `Program.cs`.
  - `Dtos/` dữ liệu vào/ra API. Không trả Entity ra ngoài.
  - `Entities/`, `Data/`, `Migrations/` mô hình EF Core, `AppDbContext`, seed.
  - `Common/` dùng chung (`Roles`, luật mật khẩu, lỗi 400).
  - `Middleware/`, `Auth/`, `OpenApi/` hạ tầng.
- `Warehouse.Api.Tests/` test xUnit; `Infrastructure/` phần dựng API và CSDL test.
- `docs/` tài liệu, tiến độ.

## Tên file
- Mỗi file C# một lớp chính, tên file trùng tên lớp (PascalCase). Record/enum nhỏ cùng nhóm được gộp
  (`AuthDtos.cs`, `Enums.cs`).
- Hậu tố theo vai trò: `*Controller`, `*Service`, `I*Service`, `*Dtos`, `*Middleware`, `*Tests`.
- Tên test mô tả hành vi bằng tiếng Việt không dấu, nối bằng `_`.

## Quy tắc
- Phân quyền bằng `[Authorize(Roles = Roles.Admin)]`, không viết chuỗi vai trò trực tiếp.
- Lỗi trả ProblemDetails: lỗi dự kiến dùng `Problem(...)` trong Controller, lỗi ngoài dự kiến để middleware xử lý.
- Thông báo cho người dùng viết bằng tiếng Việt, kể cả `ErrorMessage` của DTO.
- Số lượng và đơn giá dùng `decimal(18,2)`. Thời gian lưu và trả theo UTC.
- Cảnh báo khi build là lỗi. Không tắt cảnh báo, sửa nguyên nhân.
- Không ghi mật khẩu, khóa vào appsettings, workflow hay commit; dùng user-secrets và `.env`.
- Thay đổi hành vi thì thêm hoặc sửa test.

## Tồn kho (bắt buộc)
- Tồn kho (`Products.CurrentStock`) **chỉ đổi qua phiếu**. Không có API hay màn hình sửa trực tiếp.
- Lưu phiếu và cập nhật tồn nằm trong **một transaction**: lỗi một dòng thì hủy cả phiếu.
- Tồn kho **không được âm**.
- Xuất kho dùng **UPDATE có điều kiện**, không đọc rồi ghi:
  `UPDATE Products SET CurrentStock = CurrentStock - @qty WHERE Id = @id AND CurrentStock >= @qty`.
  Không dòng nào được cập nhật nghĩa là không đủ hàng: rollback và báo lỗi.
- Bản đầu **chưa có hủy phiếu**.

## Quyết định nghiệp vụ
- Vai trò: `Admin`, `Staff`.
- Bản đầu: phiếu được lưu với `Status = Confirmed`.

## Quy trình Git
- Làm việc trên nhánh `lesydai` (chưa có thì tạo từ `develop`).
- Chạy thử và test đạt mới gộp vào `develop`.
- Chỉ gộp vào `main` khi người dùng yêu cầu.
- Không force push.
