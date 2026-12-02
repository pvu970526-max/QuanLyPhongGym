using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QuanLyPhongGym
{
    public partial class FrmDangKyMoi : Form
    {
        private bool dangTai = true;   // chặn sự kiện khi đang nạp dữ liệu lúc mở form

        public FrmDangKyMoi()
        {
            InitializeComponent();

            // Thiết lập các ô chọn bằng code (đỡ phải chỉnh trong Properties)
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });

            cboHinhThucTT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThucTT.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });

            cboGoiTap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHLV.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.MaxDate = DateTime.Today;          // ngày sinh không được ở tương lai
            dtpNgayBatDau.Format = DateTimePickerFormat.Short;
            dtpNgayBatDau.MinDate = DateTime.Today;        // không đăng ký lùi về quá khứ

            txtNgayHetHan.ReadOnly = true;                 // hai ô này chương trình tự tính
            txtSoTien.ReadOnly = true;

            // Gắn sự kiện bằng code (không cần bấm đúp trong Designer)
            Load += FrmDangKyMoi_Load;
            cboGoiTap.SelectedIndexChanged += (s, e) => TinhToan();
            dtpNgayBatDau.ValueChanged += (s, e) => TinhToan();
            btnDangKy.Click += btnDangKy_Click;
            btnLamMoi.Click += (s, e) => LamMoiForm();
            btnDong.Click += (s, e) => Close();
        }

        // ===== 1. Mở form: nạp danh sách gói tập và huấn luyện viên =====
        private void FrmDangKyMoi_Load(object? sender, EventArgs e)
        {
            try
            {
                DataTable goi = DataProvider.ExecuteQuery(
                    "SELECT MaGoi, TenGoi, SoNgay, GiaTien FROM GoiTap WHERE TrangThai = 1 ORDER BY MaGoi");
                cboGoiTap.DisplayMember = "TenGoi";
                cboGoiTap.ValueMember = "MaGoi";
                cboGoiTap.DataSource = goi;

                DataTable hlv = DataProvider.ExecuteQuery(
                    "SELECT MaHLV, HoTen FROM HuanLuyenVien WHERE TrangThai = 1 ORDER BY HoTen");
                // Thêm dòng đầu "không chọn HLV" (MaHLV = NULL vì cột này cho phép để trống)
                DataRow dongTrong = hlv.NewRow();
                dongTrong["MaHLV"] = DBNull.Value;
                dongTrong["HoTen"] = "(Không chọn HLV)";
                hlv.Rows.InsertAt(dongTrong, 0);
                cboHLV.DisplayMember = "HoTen";
                cboHLV.ValueMember = "MaHLV";
                cboHLV.DataSource = hlv;
            }
            catch (SqlException ex)
            {
                ThongBao("Không đọc được dữ liệu: " + ex.Message, MessageBoxIcon.Error);
            }

            dangTai = false;
            LamMoiForm();
        }

        // ===== 2. Tính ngày hết hạn và số tiền theo gói đã chọn =====
        private void TinhToan()
        {
            if (dangTai) return;

            if (cboGoiTap.SelectedItem is not DataRowView dong)
            {
                txtNgayHetHan.Clear();
                txtSoTien.Clear();
                return;
            }

            int soNgay = Convert.ToInt32(dong["SoNgay"]);
            decimal giaTien = Convert.ToDecimal(dong["GiaTien"]);

            // Ngày hết hạn = ngày bắt đầu + số ngày của gói
            DateTime ngayHetHan = dtpNgayBatDau.Value.Date.AddDays(soNgay);
            txtNgayHetHan.Text = ngayHetHan.ToString("dd/MM/yyyy");
            txtSoTien.Text = giaTien.ToString("N0") + " VNĐ";
        }

        // ===== 3. Đăng ký: 3 thao tác trong MỘT giao dịch =====
        private void btnDangKy_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            DataRowView goi = (DataRowView)cboGoiTap.SelectedItem!;
            int maGoi = Convert.ToInt32(goi["MaGoi"]);
            int soNgay = Convert.ToInt32(goi["SoNgay"]);
            decimal giaTien = Convert.ToDecimal(goi["GiaTien"]);
            DateTime ngayBatDau = dtpNgayBatDau.Value.Date;
            DateTime ngayHetHan = ngayBatDau.AddDays(soNgay);

            object maHLV = DBNull.Value;
            if (cboHLV.SelectedValue is int maHLVChon) maHLV = maHLVChon;

            int maHV = 0;
            try
            {
                using (SqlConnection conn = DataProvider.TaoKetNoi())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // Bước 1: thêm hội viên và lấy luôn MaHV vừa tạo
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO HoiVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi)
                                  OUTPUT INSERTED.MaHV
                                  VALUES (@ten, @gt, @ns, @sdt, @email, @dc)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                                cmd.Parameters.AddWithValue("@gt", cboGioiTinh.Text);
                                cmd.Parameters.AddWithValue("@ns", dtpNgaySinh.Value.Date);
                                cmd.Parameters.AddWithValue("@sdt", txtSoDienThoai.Text.Trim());
                                cmd.Parameters.AddWithValue("@email", GiaTriHoacNull(txtEmail.Text));
                                cmd.Parameters.AddWithValue("@dc", GiaTriHoacNull(txtDiaChi.Text));
                                maHV = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Bước 2: thêm lượt đăng ký gói, lấy MaDK vừa tạo
                            int maDK;
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO DangKyGoi (MaHV, MaGoi, MaHLV, MaNV, NgayBatDau, NgayHetHan)
                                  OUTPUT INSERTED.MaDK
                                  VALUES (@hv, @goi, @hlv, @nv, @bd, @hh)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@hv", maHV);
                                cmd.Parameters.AddWithValue("@goi", maGoi);
                                cmd.Parameters.AddWithValue("@hlv", maHLV);
                                cmd.Parameters.AddWithValue("@nv", PhienDangNhap.MaNV);
                                cmd.Parameters.AddWithValue("@bd", ngayBatDau);
                                cmd.Parameters.AddWithValue("@hh", ngayHetHan);
                                maDK = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Bước 3: lập hóa đơn cho lượt đăng ký đó
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO HoaDon (MaDK, MaNV, SoTien, HinhThucTT)
                                  VALUES (@dk, @nv, @tien, @tt)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@dk", maDK);
                                cmd.Parameters.AddWithValue("@nv", PhienDangNhap.MaNV);
                                cmd.Parameters.AddWithValue("@tien", giaTien);
                                cmd.Parameters.AddWithValue("@tt", cboHinhThucTT.Text);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();   // cả 3 bước thành công thì mới ghi thật
                        }
                        catch
                        {
                            tran.Rollback(); // có lỗi ở bước nào thì hủy hết cả 3
                            throw;
                        }
                    }
                }

                ThongBao("Đăng ký thành công!\n\n"
                    + "Mã hội viên: " + maHV + "\n"
                    + "Gói tập: " + cboGoiTap.Text + "\n"
                    + "Hết hạn: " + ngayHetHan.ToString("dd/MM/yyyy") + "\n"
                    + "Số tiền: " + giaTien.ToString("N0") + " VNĐ");
                LamMoiForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ThongBao("Số điện thoại này đã tồn tại trong hệ thống.", MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ThongBao("Đăng ký thất bại, mọi thay đổi đã được hủy.\n" + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== Các hàm hỗ trợ =====
        private void LamMoiForm()
        {
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            if (cboGoiTap.Items.Count > 0) cboGoiTap.SelectedIndex = 0;
            if (cboHLV.Items.Count > 0) cboHLV.SelectedIndex = 0;
            dtpNgayBatDau.Value = DateTime.Today;
            cboHinhThucTT.SelectedIndex = 0;

            TinhToan();
            txtHoTen.Focus();
        }

        // Kiểm tra dữ liệu nhập trước khi lưu
        private bool KiemTraDuLieu()
        {
            if (txtHoTen.Text.Trim() == "")
            {
                ThongBao("Vui lòng nhập họ tên.", MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            string sdt = txtSoDienThoai.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                ThongBao("Số điện thoại phải gồm 9 đến 11 chữ số.", MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (email != "" && !email.Contains('@'))
            {
                ThongBao("Email không hợp lệ.", MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (cboGoiTap.SelectedItem is not DataRowView)
            {
                ThongBao("Vui lòng chọn gói tập.", MessageBoxIcon.Warning);
                cboGoiTap.Focus();
                return false;
            }

            // Kiểm tra số điện thoại đã có chưa, báo lỗi dễ hiểu
            try
            {
                DataTable kq = DataProvider.ExecuteQuery(
                    "SELECT TrangThai FROM HoiVien WHERE SoDienThoai = @sdt",
                    new SqlParameter("@sdt", sdt));
                if (kq.Rows.Count > 0)
                {
                    bool conHoatDong = Convert.ToBoolean(kq.Rows[0]["TrangThai"]);
                    ThongBao(conHoatDong
                        ? "Số điện thoại này đã là hội viên. Hãy dùng chức năng gia hạn thẻ."
                        : "Số điện thoại này thuộc về một hội viên đã bị xóa.",
                        MessageBoxIcon.Warning);
                    txtSoDienThoai.Focus();
                    return false;
                }
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi kiểm tra dữ liệu: " + ex.Message, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private static object GiaTriHoacNull(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? DBNull.Value : chuoi.Trim();
        }

        private static void ThongBao(string noiDung, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, icon);
        }
    }
}