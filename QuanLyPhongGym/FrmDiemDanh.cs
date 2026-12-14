using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient; // Nếu dự án dùng System.Data.SqlClient thì đổi dòng này tương ứng
using System.Windows.Forms;

namespace QuanLyPhongGym
{
    public partial class FrmDiemDanh : Form
    {
        private string ConnectionString =>
            ConfigurationManager.ConnectionStrings["GymDB"].ConnectionString;

        public FrmDiemDanh()
        {
            InitializeComponent();
        }

        private void FrmDiemDanh_Load(object sender, EventArgs e)
        {
            LoadHoiVien();
            LoadDanhSachDiemDanh();
        }

        private void LoadHoiVien()
        {
            string sql = @"
                SELECT MaHV, HoTen + N' - ' + SoDienThoai AS HienThi
                FROM HoiVien
                WHERE TrangThai = 1
                ORDER BY HoTen";

            using var conn = new SqlConnection(ConnectionString);
            using var da = new SqlDataAdapter(sql, conn);
            var dt = new DataTable();
            da.Fill(dt);

            cboHoiVien.DataSource = dt;
            cboHoiVien.DisplayMember = "HienThi";
            cboHoiVien.ValueMember = "MaHV";
        }

        private void LoadDanhSachDiemDanh()
        {
            string sql = @"
                SELECT dd.MaDD,
                       hv.HoTen AS HoiVien,
                       hv.SoDienThoai,
                       dd.GioVao,
                       dd.GioRa,
                       CASE WHEN dd.GioRa IS NULL THEN N'Đang tập' ELSE N'Đã ra' END AS TrangThaiTap
                FROM DiemDanh dd
                JOIN HoiVien hv ON hv.MaHV = dd.MaHV
                ORDER BY dd.GioVao DESC";

            using var conn = new SqlConnection(ConnectionString);
            using var da = new SqlDataAdapter(sql, conn);
            var dt = new DataTable();
            da.Fill(dt);

            dgvDiemDanh.DataSource = dt;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (cboHoiVien.SelectedValue == null) return;
            int maHV = Convert.ToInt32(cboHoiVien.SelectedValue);

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            // Kiểm tra xem hội viên có đang check-in mà chưa check-out không
            string checkDangTap = "SELECT COUNT(*) FROM DiemDanh WHERE MaHV = @MaHV AND GioRa IS NULL";
            using (var cmdCheck = new SqlCommand(checkDangTap, conn))
            {
                cmdCheck.Parameters.AddWithValue("@MaHV", maHV);
                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Hội viên này đang trong phòng tập, cần Check-out trước!", "Thông báo");
                    return;
                }
            }

            // Kiểm tra gói tập còn hạn (nếu có dữ liệu đăng ký gói)
            string checkHan = @"
                SELECT COUNT(*) FROM DangKyGoi
                WHERE MaHV = @MaHV
                  AND TrangThai = N'ConHan'
                  AND NgayHetHan >= CAST(GETDATE() AS DATE)";
            using (var cmdHan = new SqlCommand(checkHan, conn))
            {
                cmdHan.Parameters.AddWithValue("@MaHV", maHV);
                if (Convert.ToInt32(cmdHan.ExecuteScalar()) == 0)
                {
                    MessageBox.Show("Hội viên không có gói tập còn hạn!", "Cảnh báo");
                    return;
                }
            }

            string insertSql = "INSERT INTO DiemDanh (MaHV, GioVao, GioRa) VALUES (@MaHV, GETDATE(), NULL)";
            using var cmdInsert = new SqlCommand(insertSql, conn);
            cmdInsert.Parameters.AddWithValue("@MaHV", maHV);
            cmdInsert.ExecuteNonQuery();

            MessageBox.Show("Check-in thành công!", "Thành công");
            LoadDanhSachDiemDanh();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (cboHoiVien.SelectedValue == null) return;
            int maHV = Convert.ToInt32(cboHoiVien.SelectedValue);

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            string updateSql = @"
                UPDATE DiemDanh
                SET GioRa = GETDATE()
                WHERE MaHV = @MaHV AND GioRa IS NULL";

            using var cmd = new SqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@MaHV", maHV);
            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
            {
                MessageBox.Show("Hội viên này chưa Check-in hoặc đã Check-out rồi!", "Thông báo");
                return;
            }

            MessageBox.Show("Check-out thành công!", "Thành công");
            LoadDanhSachDiemDanh();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadHoiVien();
            LoadDanhSachDiemDanh();
        }

        private void btnCheckIn_Click_1(object sender, EventArgs e)
        {
            btnCheckIn_Click(sender, e);
        }

        private void btnCheckOut_Click_1(object sender, EventArgs e)
        {
            btnCheckOut_Click(sender, e);
        }
    }
}