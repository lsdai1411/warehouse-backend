# Tiến độ đồ án Quản lý kho hàng

Cập nhật: 30/12/2026. Số mục theo báo cáo rà soát khung.

**Trạng thái: bước 1, 2, 3 đã xong. `develop` và `main` đã nhận bước 3 và giao diện mới.**

## Đang ở đâu (dừng nghỉ ngày 30/12/2026)
**Bước 3 xong, người dùng đã thử và nói "đạt". Chưa bắt đầu bước 4. Không có code dở.**

**Bước 3 đã làm**
- Màn Đăng ký: họ tên, tên đăng nhập, mật khẩu, nhập lại mật khẩu; lỗi tiếng Việt dưới từng ô;
  báo trùng tên, 429, mất kết nối. Xong thì về Đăng nhập và báo chờ kích hoạt.
- Đăng nhập và Đăng ký chặn gửi trùng. API không đổi.
- Test đăng ký, đăng nhập (`RegisterTests.cs`): tổng 37/37 đạt.

**Đã thiết kế lại giao diện Đăng nhập, Đăng ký** (chỉ front-end)
- Khung thẻ giữa màn hình, logo SVG tự vẽ, đổi sáng/tối (nhớ sau khi tải lại), nút hiện/ẩn mật khẩu.
- Khu "Dùng thử" chỉ có khi chạy dev và chỉ điền tên đăng nhập. Trong các tên đó mới có `admin`
  là tài khoản thật; `hn.quanly`, `dn.nhanvien`... chưa được tạo.

**Việc tiếp theo:** bước 4. Chờ người dùng yêu cầu mới làm.

## Bước 4: 3 kho, phân quyền, quản lý tài khoản (đã chốt, chưa làm)
- Vai trò: Admin, Quản lý kho, Nhân viên kho.
- 3 kho: Hà Nội, Đà Nẵng, TP.HCM. Tồn tính riêng từng kho; danh mục hàng dùng chung.
- Phiếu của nhân viên phải được quản lý kho duyệt.
- Chưa làm chuyển kho.

Các quyết định này thay cho vai trò `Admin`/`Staff`, `Status = Confirmed` và
`Products.CurrentStock` đang ghi trong `CLAUDE.md` và trong code. Cập nhật khi làm bước 4.

## Việc để sau
- Đổi mật khẩu admin.

## Kế hoạch
Làm tuần tự, không nhảy bước.

| Bước | Nội dung | Trạng thái |
|---|---|---|
| 1 | Vá nền | Xong |
| 2 | Test tự động và GitHub Actions | Xong |
| 3 | Đăng nhập, đăng ký hoàn chỉnh | Xong |
| 4 | 3 kho, phân quyền, quản lý tài khoản | Chưa làm |
| 5 | Hàng hóa (thêm, sửa, danh sách, tìm kiếm) | Chưa làm |
| 6 | Phiếu nhập kho | Chưa làm |
| 7 | Phiếu xuất kho (không cho xuất quá tồn) | Chưa làm |
| 8 | Cảnh báo hàng sắp hết và Trang chủ | Chưa làm |
| 9 | Thống kê xuất - nhập - tồn bằng bảng Vuetify | Chưa làm |
| 10 | Hoàn thiện, Vitest cho frontend, viết báo cáo | Chưa làm |

**Một bước chỉ xong khi:** API và màn hình chạy được, đã thử cả đúng lẫn sai, test và build qua,
người dùng dùng thử và nói "đạt", đã gộp `develop` và push.

Vitest cho front-end (bước 10) chạy trong GitHub Actions cùng lint và build.

---

# Ghi chú đợt vá nền móng (bước 1 và 2)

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

## Đợt 3: khóa nền móng (XONG, đã push)
| Việc | Commit | Kết quả đã thử |
|---|---|---|
| 13. `Warehouse.slnx`, project xUnit, test trên SQL Server thật (CSDL `WarehouseTest`) | backend `f5f9170` | Đăng nhập, phân quyền, khóa tài khoản, ràng buộc, UTC |
| Test kiến trúc: Controller không dùng `AppDbContext` | backend `74d2a44` | Cố tình vi phạm thì test fail |
| Cảnh báo là lỗi khi build | backend `5373c1f` | Cố tình tạo cảnh báo thì build fail |
| ESLint: axios chỉ trong `api/`, file tối đa 200 dòng | frontend `5788acf` | Cố tình vi phạm thì lint báo lỗi |
| GitHub Actions | backend `21b8161`, frontend `38eb62a` | Xem tab Actions của mỗi repo |
| `CLAUDE.md`: tồn kho, quy ước thư mục và tên file, nhánh `lesydai` | cả hai repo | |

Front-end chưa có bộ test (yêu cầu test nằm ở mục 13, phía back-end); CI front-end chạy lint,
kiểm tra định dạng và build.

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
3. **Môi trường thử `warehouse-verify` đã xóa** (container, volume, network), có đồng ý.
   CSDL dev `Warehouse` và volume `warehouse_sqlserver_data` không bị đụng.
4. **CSDL `WarehouseTest`** được tạo trên SQL Server dev khi chạy `dotnet test`; chỉ chứa dữ liệu
   test và tích lũy qua các lần chạy.

## Chạy lại sau khi khởi động máy
Mở Docker Desktop, rồi:
- Trong `backend/`: `docker compose up -d --wait`, sau đó `dotnet run --project Warehouse.Api`.
- Trong `frontend/`: `npm run dev`.
