using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace quanlyphonggym
{
    public partial class FrmNhanVien : Form
    {
        public FrmNhanVien()
        {
            InitializeComponent();
            Load += FrmNhanVien_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Items.AddRange(new object[] { "QuanLy", "LeTan" });
            txtMaNV.ReadOnly = true;
            txtMatKhau.UseSystemPasswordChar = true;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            LamMoi();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = DataProvider.ExecuteQuery(
                "SELECT MaNV, HoTen, TenDangNhap, VaiTro FROM NhanVien WHERE TrangThai = 1 ORDER BY MaNV");
            dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
            dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dgvNhanVien.Columns["VaiTro"].HeaderText = "Vai trò";
        }

        private void LamMoi()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 1;
            LoadData();
            dgvNhanVien.ClearSelection();
            txtHoTen.Focus();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvNhanVien.Rows[e.RowIndex];
            txtMaNV.Text = r.Cells["MaNV"].Value.ToString();
            txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
            txtTenDangNhap.Text = r.Cells["TenDangNhap"].Value.ToString();
            cboVaiTro.SelectedItem = r.Cells["VaiTro"].Value.ToString();
            txtMatKhau.Clear();
        }

        // Khớp với CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', ...), 2) trong SQL
        private static string Hash(string s)
        {
            byte[] b = SHA256.HashData(Encoding.UTF8.GetBytes(s));
            return Convert.ToHexString(b);
        }

        private bool KiemTra(bool batBuocMatKhau)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            { MessageBox.Show("Nhập họ tên."); txtHoTen.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            { MessageBox.Show("Nhập tên đăng nhập."); txtTenDangNhap.Focus(); return false; }
            if (cboVaiTro.SelectedItem == null)
            { MessageBox.Show("Chọn vai trò."); return false; }
            if (batBuocMatKhau && txtMatKhau.Text.Length < 6)
            { MessageBox.Show("Mật khẩu tối thiểu 6 ký tự."); txtMatKhau.Focus(); return false; }
            return true;
        }

        private static bool LaLoiTrungKey(SqlException ex) => ex.Number == 2627 || ex.Number == 2601;

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTra(true)) return;
            try
            {
                DataProvider.ExecuteNonQuery(
                    @"INSERT INTO NhanVien (HoTen, TenDangNhap, MatKhau, VaiTro)
                      VALUES (@hoTen, @tenDN, @matKhau, @vaiTro)",
                    new SqlParameter("@hoTen", txtHoTen.Text.Trim()),
                    new SqlParameter("@tenDN", txtTenDangNhap.Text.Trim()),
                    new SqlParameter("@matKhau", Hash(txtMatKhau.Text)),
                    new SqlParameter("@vaiTro", cboVaiTro.SelectedItem.ToString()));
                MessageBox.Show("Đã thêm nhân viên.");
                LamMoi();
            }
            catch (SqlException ex) when (LaLoiTrungKey(ex))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text)) { MessageBox.Show("Chọn nhân viên cần sửa."); return; }
            if (!KiemTra(false)) return;
            if (txtMatKhau.Text.Length > 0 && txtMatKhau.Text.Length < 6)
            { MessageBox.Show("Mật khẩu mới tối thiểu 6 ký tự."); return; }

            try
            {
                DataProvider.ExecuteNonQuery(
                    @"UPDATE NhanVien
                      SET HoTen = @hoTen, TenDangNhap = @tenDN, VaiTro = @vaiTro,
                          MatKhau = CASE WHEN @matKhau = '' THEN MatKhau ELSE @matKhau END
                      WHERE MaNV = @maNV",
                    new SqlParameter("@hoTen", txtHoTen.Text.Trim()),
                    new SqlParameter("@tenDN", txtTenDangNhap.Text.Trim()),
                    new SqlParameter("@vaiTro", cboVaiTro.SelectedItem.ToString()),
                    new SqlParameter("@matKhau", txtMatKhau.Text.Length == 0 ? "" : Hash(txtMatKhau.Text)),
                    new SqlParameter("@maNV", int.Parse(txtMaNV.Text)));
                MessageBox.Show("Đã cập nhật.");
                LamMoi();
            }
            catch (SqlException ex) when (LaLoiTrungKey(ex))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text)) { MessageBox.Show("Chọn nhân viên cần xóa."); return; }
            if (MessageBox.Show($"Ngừng hoạt động nhân viên \"{txtHoTen.Text}\"?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            DataProvider.ExecuteNonQuery(
                "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @maNV",
                new SqlParameter("@maNV", int.Parse(txtMaNV.Text)));
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();

        private void FrmNhanVien_Load_1(object sender, EventArgs e)
        {

        }
    }
}