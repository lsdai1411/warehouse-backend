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

## Đợt 2: gia cố (CHƯA LÀM)
- 8: giới hạn số lần đăng nhập, đăng ký.
- 9: giới hạn mật khẩu theo 72 byte.
- 10: lỗi 400 bằng tiếng Việt, front-end hiện đúng lỗi từng trường.
- 14: đăng xuất ở tab này thì tab kia cũng phải nhận; tải lại khi API tắt thì về Đăng nhập
  phải báo lý do.
- 15: đăng nhập user không tồn tại và user có thật tốn thời gian như nhau
  (đề xuất: verify với hash giả).
- 16: `engines` và README front-end ghi đúng phiên bản Node (ESLint 10 cần >= 22.13).
- 17: chỉ xóa cấu hình log lặp (`appsettings.Development.json`), giữ `Roles`.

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

## Lưu ý đang chờ người dùng
1. **Dữ liệu lạ trong CSDL dev:** trước khi áp migration đợt 1 có 2 user, 1 sản phẩm,
   1 phiếu, 1 dòng chi tiết; lúc rà soát chỉ có `admin`. Trợ lý không tạo dữ liệu này
   trên CSDL dev và đã để nguyên. Cần xác nhận nguồn gốc.
2. **Chứng chỉ dev:** khi dựng môi trường thử với `HOME` tạm, .NET báo đã cài một chứng chỉ
   HTTPS development. Chưa kiểm tra nó nằm ở đâu.
3. **Volume `warehouse-verify_sqlserver_data` chưa xóa:** chỉ chứa dữ liệu thử, container đã tắt.
   Đang chờ đồng ý để chạy `docker compose -p warehouse-verify down -v`.
   File `.env` và cấu hình của môi trường thử nằm trong `/private/tmp`, có thể mất sau khi
   khởi động lại máy; khi đó phải xóa volume này và dựng lại (vẫn cần hỏi trước).

## Chạy lại sau khi khởi động máy
Mở Docker Desktop, rồi:
- Trong `backend/`: `docker compose up -d --wait`, sau đó `dotnet run --project Warehouse.Api`.
- Trong `frontend/`: `npm run dev`.
