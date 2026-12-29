# Tiến độ: vá nền móng

Cập nhật: 29/12/2026. Số mục theo báo cáo rà soát khung.

## Quy định của đợt vá
- TUYỆT ĐỐI không thêm chức năng mới: không làm hàng hóa, phiếu, thống kê, tài khoản,
  màn đăng ký hay API mới.
- Làm trên nhánh `lesydai` ở cả 2 repo (chưa có thì tạo từ `develop`). Không gộp `develop`/`main`.
- Làm đúng thứ tự đợt 1, 2, 3. Mỗi mục một commit riêng, sửa xong thử lại và nêu bằng chứng.
- Hết mỗi đợt: push `lesydai`, báo cáo ngắn, DỪNG chờ người dùng nói "tiếp".
- Không chạy lệnh làm mất dữ liệu (`drop`, `down -v`) khi chưa hỏi.

## Đợt 1: lỗi phải sửa (XONG, đã push)
| Mục | Commit | Kết quả đã thử |
|---|---|---|
| 1. Từ chối token của tài khoản bị khóa hoặc đã đổi vai trò | `dc78f8f` | Khóa hoặc hạ quyền thì token cũ bị 401 |
| 3. Unique và check còn thiếu (migration `AddMissingConstraints`) | `13a1463` | CSDL từ chối MinStock/UnitPrice âm, trùng (VoucherId, ProductId), Status/Type sai |
| 4. Mặc định Staff, không hoạt động; bắt buộc gán Type, Status | `97ace41` | User không gán gì là Staff chưa kích hoạt; thiếu Type/Status không build được |
| 5. DateTime đọc lên luôn là UTC, JSON có hậu tố Z | `4817267` | JSON trả hậu tố Z |
| 6. Sửa README, thử trên clone mới | `8576b9e` | Cài đặt và chạy theo README đạt |
| 12. Cấm đăng ký tên admin; cảnh báo khi thiếu Admin:Password | `4232c97` | admin/ADMIN/Admin đều 409; có dòng cảnh báo |

Front-end không cần sửa trong đợt 1.

## Đợt 2: gia cố (XONG, đã push)
| Mục | Commit | Kết quả đã thử |
|---|---|---|
| 8. Giới hạn đăng nhập (10/phút), đăng ký (5/phút) theo IP | backend `660219a` | Vượt thì 429 kèm Retry-After, đợi 1 phút đăng nhập lại được |
| 9. Mật khẩu tối đa 72 byte | backend `ad8dbbc` | 72 byte nhận, 73 byte 400, thêm đuôi vào mật khẩu 72 byte bị 401 |
| 10. Lỗi 400 tiếng Việt, hiện theo từng trường | backend `b18e635`, frontend `0a99422` | Thử trên Chrome đạt |
| 14. Đồng bộ đăng xuất giữa các tab; báo lý do khi API tắt | frontend `899a3f7` | Thử trên Chrome đạt |
| 15. Thời gian đăng nhập như nhau | backend `3a3222c` | Trung vị 106 ms và 104 ms |
| 16. Phiên bản Node `^22.18.0 \|\| >=24` | frontend `0fea821` | Cao hơn dự kiến 22.13 vì `hashery`, `hookified` (do ESLint kéo vào) đòi 22.18 |
| 17. Xóa `appsettings.Development.json`, giữ `Roles` | backend `9e4ab63` | Build, health, Swagger đạt |

## Đợt 3: khóa nền móng (CHƯA LÀM)
- 13: thêm file solution và project xUnit, test trên SQL Server thật (CSDL test riêng):
  đăng nhập, phân quyền, tài khoản bị khóa, ràng buộc CSDL, UTC.
- Test kiến trúc: Controller không dùng `AppDbContext`. Warning là lỗi khi build.
- ESLint: axios chỉ trong `api/`, file tối đa 200 dòng.
- GitHub Actions cho cả 2 repo: build, test, lint. Không ghi mật khẩu thật vào workflow.

### Ghi vào CLAUDE.md (CHƯA LÀM)
- Mục 7 và 2: tồn chỉ đổi qua phiếu, trong một transaction, không âm; xuất kho dùng UPDATE có
  điều kiện; bản đầu chưa hủy phiếu.
- Quy ước thư mục, tên file, quy trình nhánh `lesydai`
  (`CLAUDE.md` hiện còn ghi quy trình `feature/<tên>`).

## Để lại, chưa làm trong đợt vá
- Mục 11: phiếu thiếu ngày chứng từ, người/ngày hủy và duyệt; chưa có index theo ngày cho báo cáo.
  Chốt khi thiết kế phiếu.
- Mục 18: API dùng tài khoản `sa`; tên project và cổng Docker cố định; font icon làm `dist`
  nặng khoảng 4,4 MB. Xử lý trước khi triển khai.

## Lưu ý
1. **"Dữ liệu lạ trong CSDL dev" là báo nhầm, đã đóng.** Lệnh đếm chạy nhầm vào container thử
   do còn biến `COMPOSE_PROJECT_NAME`. CSDL dev chỉ có `admin`; bảng Products, Vouchers,
   VoucherDetails chưa từng có dòng nào. Khi dùng môi trường thử, luôn chỉ định `-p`.
2. **Chứng chỉ dev, đã kiểm tra:** chỉ có một chứng chỉ `CN=localhost` tạo ngày 09/11/2026
   (trước đợt vá), trong login keychain và `~/.aspnet/dev-certs/https`. Không thấy chứng chỉ
   mới còn lại từ lần dựng môi trường thử. Không xóa gì.
3. **Môi trường thử `warehouse-verify`:** bản cũ đã xóa (có đồng ý). Đợt 2 dựng bản mới, container
   đã tắt, volume `warehouse-verify_sqlserver_data` còn để dùng cho đợt 3. Xóa thì phải hỏi trước.

## Chạy lại sau khi khởi động máy
Mở Docker Desktop, rồi:
- Trong `backend/`: `docker compose up -d --wait`, sau đó `dotnet run --project Warehouse.Api`.
- Trong `frontend/`: `npm run dev`.
