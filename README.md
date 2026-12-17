# Quản lý phòng gym

Đồ án môn Lập trình .NET, lớp D19QTANM1, Trường Đại học Điện lực.
Phần mềm quản lý phòng gym, tham khảo mô hình nghiệp vụ của phần mềm TimeSoft.

## Thành viên và phân công

| Họ tên | Mã sinh viên | Các form phụ trách |
|---|---|---|
| Vũ Hồng Phong | 24810320183 | `FrmDangNhap`, `FrmHoiVien`, `FrmGoiTap`, `FrmDangKyMoi`, khung `FrmMain` |
| Nguyễn Tùng Lâm | 24810320266 | `FrmNhanVien`, `FrmHoaDon`, `FrmGiaHanThe` |
| Nguyễn Văn Tường Khôi | 24810320216 | `FrmDiemDanh`, `FrmThongKe`, `FrmHuanLuyenVien` |

## Công nghệ

- Windows Forms, C#, .NET 10
- SQL Server, truy cập bằng thư viện `Microsoft.Data.SqlClient`
- Quản lý mã nguồn bằng Git và GitHub

## Chức năng chính

- **Đăng nhập** nhân viên: mật khẩu được băm SHA-256, truy vấn có tham số để chống SQL Injection.
- **Quản lý hội viên**: thêm, sửa, xóa mềm, tìm kiếm, kiểm tra dữ liệu nhập (số điện thoại, email).
- **Quản lý gói tập**: thêm, sửa, xóa mềm, không cho trùng tên, không cho xóa gói đang có người dùng.
- **Đăng ký dịch vụ cho khách mới**: tự tính ngày hết hạn và số tiền, ghi hội viên, lượt đăng ký và hóa đơn trong một giao dịch (`SqlTransaction`).
- **Gia hạn thẻ, hóa đơn, nhân viên, điểm danh, thống kê doanh thu, huấn luyện viên**: theo phân công ở bảng trên.

## Hướng dẫn chạy chương trình

1. Cài **Visual Studio** (có workload *.NET desktop development*), **SQL Server** và **SQL Server Management Studio (SSMS)**.
2. Clone repo này về máy.
3. Mở SSMS, kết nối vào SQL Server của máy bạn, mở file `QuanLyPhongGym.sql` ở thư mục gốc của repo và bấm **Execute**.
   Script sẽ **xóa và tạo lại** CSDL `QuanLyPhongGym` kèm dữ liệu mẫu.
4. Mở file `QuanLyPhongGym/App.config`, sửa phần `Data Source=...` thành **tên server trên máy bạn**
   (ví dụ `Data Source=.\SQLEXPRESS` hoặc `Data Source=(localdb)\MSSQLLocalDB`).
   Không commit thay đổi này lên GitHub.
5. Mở file `QuanLyPhongGym.slnx` bằng Visual Studio, nhấn **F5** để chạy.

### Tài khoản đăng nhập thử

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Quản lý |
| `letan1` | `123456` | Lễ tân |

### Nếu chương trình báo "Không kết nối được CSDL"

- Kiểm tra SQL Server đang chạy (ứng dụng **Services** của Windows, dịch vụ *SQL Server (...)* ở trạng thái Running).
- Kiểm tra `Data Source` trong `App.config` giống hệt ô *Server name* khi mở SSMS.
- Kiểm tra đã chạy file `QuanLyPhongGym.sql` (CSDL `QuanLyPhongGym` phải có trong SSMS).
- Dừng chương trình, sửa `App.config`, biên dịch lại rồi chạy lại.

## Cơ sở dữ liệu

Gồm 7 bảng: `HoiVien`, `GoiTap`, `HuanLuyenVien`, `NhanVien`, `DangKyGoi`, `HoaDon`, `DiemDanh`.

- Một hội viên có nhiều lượt đăng ký gói (`HoiVien` 1-n `DangKyGoi`), mỗi lượt gắn với một gói tập.
- Mỗi lượt đăng ký có hóa đơn (`DangKyGoi` 1-n `HoaDon`).
- Điểm danh ghi giờ vào, giờ ra của hội viên (`HoiVien` 1-n `DiemDanh`).
- Dữ liệu được **xóa mềm** (đổi cột `TrangThai` về 0) để giữ lịch sử đăng ký và hóa đơn.

## Cấu trúc mã nguồn

| File | Vai trò |
|---|---|
| `DataProvider.cs` | Lớp duy nhất làm việc trực tiếp với SQL Server, các form gọi qua lớp này |
| `PhienDangNhap.cs` | Lưu nhân viên đang đăng nhập (`MaNV`, `HoTen`, `VaiTro`) |
| `App.config` | Chuỗi kết nối CSDL (`GymDB`) |
| `Program.cs` | Điểm bắt đầu: mở form đăng nhập, đúng thì mở `FrmMain` |
| `FrmMain.cs` | Form chính có menu mở các form chức năng |
| `Frm*.cs` | Mỗi form là một chức năng |

## Quy ước làm việc nhóm

- Tên form theo kiểu `FrmXxx`. Tiền tố control: `txt` (ô nhập), `cbo` (ComboBox), `dtp` (chọn ngày), `nud` (ô số), `btn` (nút), `dgv` (bảng), `lbl` (nhãn).
- Mọi truy vấn dùng tham số (`@ten`, `@ma`...), không nối chuỗi.
- Mỗi người làm trên nhánh Git riêng, xong thì tạo Pull Request vào `main`.
- Khi làm xong form của mình, chỉ sửa đúng dòng của nút mình trong `FrmMain.cs`.
