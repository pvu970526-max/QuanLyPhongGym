using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyPhongGym
{
    public partial class FrmGoiTap : Form
    {
        public FrmGoiTap()
        {
            InitializeComponent();

            // Thiết lập hai ô số bằng code cho đỡ phải chỉnh trong Properties
            nudSoNgay.Minimum = 1;
            nudSoNgay.Maximum = 3650;
            nudSoNgay.Value = 30;
            nudGiaTien.Minimum = 0;
            nudGiaTien.Maximum = 100000000;
            nudGiaTien.Increment = 10000;
            nudGiaTien.ThousandsSeparator = true;

            // Gắn sự kiện bằng code (không cần bấm đúp trong Designer)
            Load += FrmGoiTap_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
            dgvGoiTap.CellClick += dgvGoiTap_CellClick;
        }

        private void FrmGoiTap_Load(object? sender, EventArgs e)
        {
            TaiDuLieu();
        }

        // ===== 1. Đọc danh sách gói tập đổ vào bảng (có lọc theo tên) =====
        private void TaiDuLieu(string tuKhoa = "")
        {
            const string sql =
                @"SELECT MaGoi, TenGoi, SoNgay, GiaTien, MoTa
                  FROM GoiTap
                  WHERE TrangThai = 1 AND TenGoi LIKE @kw
                  ORDER BY MaGoi";
            try
            {
                dgvGoiTap.DataSource = DataProvider.ExecuteQuery(
                    sql, new SqlParameter("@kw", "%" + tuKhoa + "%"));

                dgvGoiTap.Columns["MaGoi"]!.HeaderText = "Mã gói";
                dgvGoiTap.Columns["TenGoi"]!.HeaderText = "Tên gói";
                dgvGoiTap.Columns["SoNgay"]!.HeaderText = "Số ngày";
                dgvGoiTap.Columns["GiaTien"]!.HeaderText = "Giá tiền (VNĐ)";
                dgvGoiTap.Columns["GiaTien"]!.DefaultCellStyle.Format = "N0";
                dgvGoiTap.Columns["MoTa"]!.HeaderText = "Mô tả";
            }
            catch (SqlException ex)
            {
                ThongBao("Không đọc được dữ liệu: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 2. Bấm vào một dòng thì đưa thông tin lên các ô nhập =====
        private void dgvGoiTap_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvGoiTap.Rows[e.RowIndex];

            txtMaGoi.Text = dong.Cells["MaGoi"].Value?.ToString() ?? "";
            txtTenGoi.Text = dong.Cells["TenGoi"].Value?.ToString() ?? "";
            if (dong.Cells["SoNgay"].Value != null)
                nudSoNgay.Value = Convert.ToDecimal(dong.Cells["SoNgay"].Value);
            if (dong.Cells["GiaTien"].Value != null)
                nudGiaTien.Value = Convert.ToDecimal(dong.Cells["GiaTien"].Value);
            txtMoTa.Text = dong.Cells["MoTa"].Value?.ToString() ?? "";
        }

        // ===== 3. Thêm =====
        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu(0)) return;

            const string sql =
                @"INSERT INTO GoiTap (TenGoi, SoNgay, GiaTien, MoTa)
                  VALUES (@ten, @ngay, @gia, @mota)";
            try
            {
                DataProvider.ExecuteNonQuery(sql, ThamSoGoiTap().ToArray());
                ThongBao("Đã thêm gói tập.");
                LamMoiForm();
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi khi thêm: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 4. Sửa =====
        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (txtMaGoi.Text == "")
            {
                ThongBao("Hãy chọn một gói tập trong bảng trước.", MessageBoxIcon.Warning);
                return;
            }
            int ma = int.Parse(txtMaGoi.Text);
            if (!KiemTraDuLieu(ma)) return;

            const string sql =
                @"UPDATE GoiTap
                  SET TenGoi = @ten, SoNgay = @ngay, GiaTien = @gia, MoTa = @mota
                  WHERE MaGoi = @ma";
            try
            {
                var thamSo = ThamSoGoiTap();
                thamSo.Add(new SqlParameter("@ma", ma));
                DataProvider.ExecuteNonQuery(sql, thamSo.ToArray());
                ThongBao("Đã cập nhật gói tập.");
                LamMoiForm();
            }
            catch (SqlException ex)
            {
                ThongBao("Lỗi khi sửa: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ===== 5. Xóa mềm, và KHÔNG cho xóa gói đang có người dùng =====
        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (txtMaGoi.Text == "")
            {
                ThongBao("Hãy chọn một gói tập trong bảng trước.", MessageBoxIcon.Warning);
                return;
            }
            int ma = int.Parse(txtMaGoi.Text);

            try
            {
                // Đếm số lượt đăng ký còn hạn đang dùng gói này
                const string sqlDem =
                    @"SELECT COUNT(*) AS SoLuong
                      FROM DangKyGoi
                      WHERE MaGoi = @ma AND TrangThai = N'ConHan'
                        AND NgayHetHan >= CAST(GETDATE() AS DATE)";
                DataTable kq = DataProvider.ExecuteQuery(sqlDem, new SqlParameter("@ma", ma));
                int soNguoiDung = Convert.ToInt32(kq.Rows[0]["SoLuong"]);

                if (soNguoiDung > 0)
                {
                    ThongBao("Gói này đang có " + soNguoiDung + " lượt đăng ký còn hạn nên chưa thể xóa.",
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult chon = MessageBox.Show(
                    "Gói tập sẽ bị ẩn khỏi danh sách (lịch sử đăng ký vẫn được giữ).\nBạn có chắc không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (chon != DialogResult.Yes) return;

                DataProvider.ExecuteNonQuery(
                    "UPDATE GoiTap SET TrangThai = 0 WHERE MaGoi = @ma",
                    new SqlParameter("@ma", ma));
                ThongBao("Đã xóa gói tập.");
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
            txtMaGoi.Clear();
            txtTenGoi.Clear();
            nudSoNgay.Value = 30;
            nudGiaTien.Value = 0;
            txtMoTa.Clear();
            txtTimKiem.Clear();
            TaiDuLieu();
        }

        // Kiểm tra dữ liệu nhập; maHienTai = 0 khi thêm mới, = mã gói khi sửa
        private bool KiemTraDuLieu(int maHienTai)
        {
            string ten = txtTenGoi.Text.Trim();
            if (ten == "")
            {
                ThongBao("Vui lòng nhập tên gói.", MessageBoxIcon.Warning);
                txtTenGoi.Focus();
                return false;
            }
            if (nudGiaTien.Value <= 0)
            {
                ThongBao("Giá tiền phải lớn hơn 0.", MessageBoxIcon.Warning);
                nudGiaTien.Focus();
                return false;
            }

            // Không cho trùng tên với gói khác đang hoạt động
            try
            {
                const string sql =
                    @"SELECT COUNT(*) AS SoLuong FROM GoiTap
                      WHERE TenGoi = @ten AND TrangThai = 1 AND MaGoi <> @ma";
                DataTable kq = DataProvider.ExecuteQuery(sql,
                    new SqlParameter("@ten", ten),
                    new SqlParameter("@ma", maHienTai));
                if (Convert.ToInt32(kq.Rows[0]["SoLuong"]) > 0)
                {
                    ThongBao("Tên gói này đã tồn tại.", MessageBoxIcon.Warning);
                    txtTenGoi.Focus();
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

        // Danh sách tham số dùng chung cho Thêm và Sửa
        private List<SqlParameter> ThamSoGoiTap()
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@ten", txtTenGoi.Text.Trim()),
                new SqlParameter("@ngay", (int)nudSoNgay.Value),
                new SqlParameter("@gia", nudGiaTien.Value),
                new SqlParameter("@mota", string.IsNullOrWhiteSpace(txtMoTa.Text)
                    ? DBNull.Value : txtMoTa.Text.Trim())
            };
        }

        private static void ThongBao(string noiDung, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, icon);
        }
    }
}