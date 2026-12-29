# Quản lý kho hàng — Back-end

ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server 2022 (Docker), JWT.

## Yêu cầu
.NET SDK 10, Docker Desktop. Trên Apple Silicon, SQL Server chạy giả lập amd64 (Rosetta).

## Cài đặt lần đầu
Chạy trong thư mục `backend/`:

```bash
cp .env.example .env          # rồi đổi MSSQL_SA_PASSWORD
docker compose up -d --wait
dotnet tool restore

cd Warehouse.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=Warehouse;User Id=sa;Password=<mật khẩu trong .env>;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
dotnet user-secrets set "Admin:Password" "<mật khẩu admin>"
dotnet restore
dotnet ef database update
```

## Chạy
```bash
docker compose up -d --wait
dotnet run --project Warehouse.Api
```
- API: http://localhost:5080
- Swagger: http://localhost:5080/swagger (bấm **Authorize**, dán token)

Tài khoản `admin` được tạo khi API khởi động nếu chưa có. Đổi `Admin:Password` sau đó
không đổi mật khẩu đã lưu trong CSDL.

## Test
```bash
docker compose up -d --wait
dotnet test
```
Test chạy trên SQL Server thật, vào CSDL riêng `WarehouseTest` (tự tạo, không đụng `Warehouse`,
không bị xóa sau khi chạy). Mặc định dùng `localhost:1433` với mật khẩu trong `.env`; muốn dùng
máy chủ khác thì đặt biến `WAREHOUSE_TEST_CONNECTION` (tên CSDL phải kết thúc bằng `Test`).

Cảnh báo khi build được tính là lỗi (`Directory.Build.props`).

## API hiện có
| Phương thức | Đường dẫn | Quyền |
|---|---|---|
| GET | `/api/health` | Công khai |
| POST | `/api/auth/register` | Công khai (tạo Staff, chờ kích hoạt) |
| POST | `/api/auth/login` | Công khai |
| GET | `/api/auth/me` | Đã đăng nhập |

## Cấu hình
`appsettings.json`: `Cors:Origins` (địa chỉ front-end, mặc định http://localhost:5173),
`Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiresMinutes`, `Admin:Username`,
`RateLimit:LoginPerMinute` (10), `RateLimit:RegisterPerMinute` (5): số lần mỗi phút cho mỗi IP, vượt thì trả 429.
Bí mật chỉ nằm trong `.env` và user-secrets.
