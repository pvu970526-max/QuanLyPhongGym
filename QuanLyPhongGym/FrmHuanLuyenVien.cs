using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient; // Đổi thành System.Data.SqlClient nếu dự án dùng thư viện này
using System.Windows.Forms;

namespace QuanLyPhongGym
{
    public partial class FrmHuanLuyenVien : Form
    {
        private string ConnectionString =>
            ConfigurationManager.ConnectionStrings["GymDB"].ConnectionString;

        public FrmHuanLuyenVien()
        {
            InitializeComponent();
        }

        private void FrmHuanLuyenVien_Load(object sender, EventArgs e)
        {
            this.Text = "Quản Lý Huấn Luyện Viên";


            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { "Đang làm việc", "Nghỉ làm" });
            cboTrangThai.SelectedIndex = 0;

            LoadDanhSachHLV();
            LamMoiForm();
        }

        private void LoadDanhSachHLV(string keyword = "")
        {
            string sql = @"
                SELECT MaHLV, HoTen, SoDienThoai, ChuyenMon, TrangThai
                FROM dbo.HuanLuyenVien
                WHERE (@kw = '' OR HoTen LIKE @likeKw OR SoDienThoai LIKE @likeKw OR ChuyenMon LIKE @likeKw)
                ORDER BY MaHLV DESC";

            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", keyword.Trim());
            cmd.Parameters.AddWithValue("@likeKw", $"%{keyword.Trim()}%");

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            dgvHLV.DataSource = dt;
            dgvHLV.AllowUserToAddRows = false;
            dgvHLV.ReadOnly = true;
            dgvHLV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHLV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvHLV.Columns["MaHLV"] != null) dgvHLV.Columns["MaHLV"].HeaderText = "Mã HLV";
            if (dgvHLV.Columns["HoTen"] != null) dgvHLV.Columns["HoTen"].HeaderText = "Họ tên";
            if (dgvHLV.Columns["SoDienThoai"] != null) dgvHLV.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            if (dgvHLV.Columns["ChuyenMon"] != null) dgvHLV.Columns["ChuyenMon"].HeaderText = "Chuyên môn";
            if (dgvHLV.Columns["TrangThai"] != null) dgvHLV.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void LamMoiForm()
        {
            txtMaHLV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtChuyenMon.Clear();
            txtTimKiem.Clear();
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
            txtHoTen.Focus();
        }

        private bool GetTrangThaiBit()
        {
            return cboTrangThai.SelectedIndex == 0 || cboTrangThai.Text == "Đang làm việc";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên huấn luyện viên!", "Thông báo");
                txtHoTen.Focus();
                return;
            }

            try
            {
                string sql = @"
                    INSERT INTO dbo.HuanLuyenVien (HoTen, SoDienThoai, ChuyenMon, TrangThai)
                    VALUES (@HoTen, @SDT, @ChuyenMon, @TrangThai)";

                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@ChuyenMon", txtChuyenMon.Text.Trim());
                cmd.Parameters.AddWithValue("@TrangThai", GetTrangThaiBit());

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm huấn luyện viên thành công!", "Thông báo");
                LoadDanhSachHLV();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHLV.Text))
            {
                MessageBox.Show("Vui lòng chọn huấn luyện viên cần sửa!", "Thông báo");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên huấn luyện viên!", "Thông báo");
                txtHoTen.Focus();
                return;
            }

            try
            {
                string sql = @"
                    UPDATE dbo.HuanLuyenVien
                    SET HoTen = @HoTen,
                        SoDienThoai = @SDT,
                        ChuyenMon = @ChuyenMon,
                        TrangThai = @TrangThai
                    WHERE MaHLV = @MaHLV";

                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHLV", int.Parse(txtMaHLV.Text));
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@ChuyenMon", txtChuyenMon.Text.Trim());
                cmd.Parameters.AddWithValue("@TrangThai", GetTrangThaiBit());

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");
                LoadDanhSachHLV(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHLV.Text))
            {
                MessageBox.Show("Vui lòng chọn huấn luyện viên cần xóa!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa HLV [{txtHoTen.Text}] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                string sql = "DELETE FROM dbo.HuanLuyenVien WHERE MaHLV = @MaHLV";
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHLV", int.Parse(txtMaHLV.Text));

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Xóa huấn luyện viên thành công!", "Thông báo");
                LoadDanhSachHLV();
                LamMoiForm();
            }
            catch (SqlException)
            {
                MessageBox.Show("Không thể xóa vì HLV này đang có dữ liệu liên quan!", "Cảnh báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSachHLV();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachHLV(txtTimKiem.Text);
        }

        private void dgvHLV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvHLV.CurrentRow == null) return;

            var row = dgvHLV.CurrentRow;
            txtMaHLV.Text = row.Cells["MaHLV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            txtChuyenMon.Text = row.Cells["ChuyenMon"].Value?.ToString();

            var valTT = row.Cells["TrangThai"].Value;
            if (valTT != null && valTT != DBNull.Value)
            {
                bool dangLam = Convert.ToBoolean(valTT);
                cboTrangThai.SelectedIndex = dangLam ? 0 : 1;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}