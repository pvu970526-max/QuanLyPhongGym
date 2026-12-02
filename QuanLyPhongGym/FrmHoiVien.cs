using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QuanLyPhongGym
{
    public partial class FrmHoiVien : Form
    {
        public FrmHoiVien()
        {
            InitializeComponent();

            // Gắn sự kiện bằng code (không cần bấm đúp trong Designer)
            Load += FrmHoiVien_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
            dgvHoiVien.CellClick += dgvHoiVien_CellClick;
        }

        private void FrmHoiVien_Load(object? sender, EventArgs e)
        {
            cboGioiTinh.SelectedIndex = 0;
            TaiDuLieu();
        }

        // ===== 1. Đọc danh sách hội viên đổ vào bảng (có lọc theo từ khóa) =====
        private void TaiDuLieu(string tuKhoa = "")
        {
            const string sql =
                @"SELECT MaHV, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayDangKy
                  FROM HoiVien
                  WHERE TrangThai = 1
                    AND (HoTen LIKE @kw OR SoDienThoai LIKE @kw)
                  ORDER BY MaHV DESC";
            try
            {
                dgvHoiVien.DataSource = DataProvider.ExecuteQuery(
                    sql, new SqlParameter("@kw", "%" + tuKhoa + "%"));

                dgvHoiVien.Columns["MaHV"]!.HeaderText = "Mã HV";
                dgvHoiVien.Columns["HoTen"]!.HeaderText = "Họ tên";
                dgvHoiVien.Columns["GioiTinh"]!.HeaderText = "Giới tính";
                dgvHoiVien.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
                dgvHoiVien.Columns["NgaySinh"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvHoiVien.Columns["SoDienThoai"]!.HeaderText = "Số điện thoại";
                dgvHoiVien.Columns["Email"]!.HeaderText = "Email";
                dgvHoiVien.Columns["DiaChi"]!.HeaderText = "Địa chỉ";
                dgvHoiVien.Columns["NgayDangKy"]!.HeaderText = "Ngày đăng ký";
                dgvHoiVien.Columns["NgayDangKy"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            catch (SqlException ex)
            {
                ThongBao("Không đọc được dữ liệu: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 2. Bấm vào một dòng thì đưa thông tin lên các ô nhập =====
        private void dgvHoiVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvHoiVien.Rows[e.RowIndex];

            txtMaHV.Text = dong.Cells["MaHV"].Value?.ToString() ?? "";
            txtHoTen.Text = dong.Cells["HoTen"].Value?.ToString() ?? "";
            cboGioiTinh.Text = dong.Cells["GioiTinh"].Value?.ToString() ?? "";
            if (dong.Cells["NgaySinh"].Value is DateTime ngaySinh) dtpNgaySinh.Value = ngaySinh;
            txtSoDienThoai.Text = dong.Cells["SoDienThoai"].Value?.ToString() ?? "";
            txtEmail.Text = dong.Cells["Email"].Value?.ToString() ?? "";
            txtDiaChi.Text = dong.Cells["DiaChi"].Value?.ToString() ?? "";
        }

        // ===== 3. Thêm =====
        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            const string sql =
                @"INSERT INTO HoiVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi)
                  VALUES (@ten, @gt, @ns, @sdt, @email, @dc)";
            try
            {
                DataProvider.ExecuteNonQuery(sql, ThamSoHoiVien().ToArray());
                ThongBao("Đã thêm hội viên.");
                LamMoiForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ThongBao("Số điện thoại này đã tồn tại.", MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi khi thêm: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 4. Sửa =====
        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (txtMaHV.Text == "")
            {
                ThongBao("Hãy chọn một hội viên trong bảng trước.", MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTraDuLieu()) return;

            const string sql =
                @"UPDATE HoiVien
                  SET HoTen = @ten, GioiTinh = @gt, NgaySinh = @ns,
                      SoDienThoai = @sdt, Email = @email, DiaChi = @dc
                  WHERE MaHV = @ma";
            try
            {
                var thamSo = ThamSoHoiVien();
                thamSo.Add(new SqlParameter("@ma", int.Parse(txtMaHV.Text)));
                DataProvider.ExecuteNonQuery(sql, thamSo.ToArray());
                ThongBao("Đã cập nhật hội viên.");
                LamMoiForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ThongBao("Số điện thoại này đã thuộc về hội viên khác.", MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi khi sửa: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 5. Xóa mềm: chỉ đổi TrangThai về 0, không xóa dòng =====
        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (txtMaHV.Text == "")
            {
                ThongBao("Hãy chọn một hội viên trong bảng trước.", MessageBoxIcon.Warning);
                return;
            }

            DialogResult chon = MessageBox.Show(
                "Hội viên sẽ bị ẩn khỏi danh sách (lịch sử đăng ký và hóa đơn vẫn được giữ).\nBạn có chắc không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (chon != DialogResult.Yes) return;

            try
            {
                DataProvider.ExecuteNonQuery(
                    "UPDATE HoiVien SET TrangThai = 0 WHERE MaHV = @ma",
                    new SqlParameter("@ma", int.Parse(txtMaHV.Text)));
                ThongBao("Đã xóa hội viên.");
                LamMoiForm();
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi khi xóa: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnTim_Click(object? sender, EventArgs e)
        {
            TaiDuLieu(txtTimKiem.Text.Trim());
        }

        // ===== Các hàm hỗ trợ =====
        private void LamMoiForm()
        {
            txtMaHV.Clear();
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today;
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();
            TaiDuLieu();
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
            if (!Regex.IsMatch(txtSoDienThoai.Text.Trim(), @"^\d{9,11}$"))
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
            if (dtpNgaySinh.Value.Date >= DateTime.Today)
            {
                ThongBao("Vui lòng chọn ngày sinh hợp lệ.", MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }
            return true;
        }

        // Danh sách tham số dùng chung cho Thêm và Sửa
        private List<SqlParameter> ThamSoHoiVien()
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@ten", txtHoTen.Text.Trim()),
                new SqlParameter("@gt", cboGioiTinh.Text),
                new SqlParameter("@ns", dtpNgaySinh.Value.Date),
                new SqlParameter("@sdt", txtSoDienThoai.Text.Trim()),
                new SqlParameter("@email", GiaTriHoacNull(txtEmail.Text)),
                new SqlParameter("@dc", GiaTriHoacNull(txtDiaChi.Text))
            };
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