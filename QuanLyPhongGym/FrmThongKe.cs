using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient; // Đổi thành System.Data.SqlClient nếu dự án của bạn dùng thư viện đó
using System.Windows.Forms;

namespace QuanLyPhongGym
{
    public partial class FrmThongKe : Form
    {
        private string ConnectionString =>
            ConfigurationManager.ConnectionStrings["GymDB"].ConnectionString;

        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            // Mặc định lọc từ đầu tháng hiện tại đến hôm nay
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadTatCaDoanhThu();
        }

        private void LoadTatCaDoanhThu()
        {
            string sql = @"
                SELECT hd.MaHD AS [Mã HĐ],
                       hv.HoTen AS [Hội viên],
                       gt.TenGoi AS [Gói tập],
                       hd.NgayLap AS [Ngày lập],
                       hd.SoTien AS [Số tiền],
                       hd.HinhThucTT AS [Thanh toán]
                FROM HoaDon hd
                LEFT JOIN DangKyGoi dk ON hd.MaDK = dk.MaDK
                LEFT JOIN HoiVien hv ON dk.MaHV = hv.MaHV
                LEFT JOIN GoiTap gt ON dk.MaGoi = gt.MaGoi
                ORDER BY hd.NgayLap DESC";

            HienThiDuLieu(sql, false);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Thông báo");
                return;
            }

            string sql = @"
                SELECT hd.MaHD AS [Mã HĐ],
                       hv.HoTen AS [Hội viên],
                       gt.TenGoi AS [Gói tập],
                       hd.NgayLap AS [Ngày lập],
                       hd.SoTien AS [Số tiền],
                       hd.HinhThucTT AS [Thanh toán]
                FROM HoaDon hd
                LEFT JOIN DangKyGoi dk ON hd.MaDK = dk.MaDK
                LEFT JOIN HoiVien hv ON dk.MaHV = hv.MaHV
                LEFT JOIN GoiTap gt ON dk.MaGoi = gt.MaGoi
                WHERE CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                ORDER BY hd.NgayLap DESC";

            HienThiDuLieu(sql, true);
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            LoadTatCaDoanhThu();
        }

        private void HienThiDuLieu(string sql, bool coLocNgay)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(sql, conn);

            if (coLocNgay)
            {
                cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);
            }

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            dgvDoanhThu.DataSource = dt;

            // Định dạng cột tiền cho dễ nhìn
            if (dgvDoanhThu.Columns["Số tiền"] != null)
            {
                dgvDoanhThu.Columns["Số tiền"].DefaultCellStyle.Format = "N0";
            }

            // Tính tổng số hóa đơn và tổng doanh thu
            decimal tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Số tiền"] != DBNull.Value)
                {
                    tongTien += Convert.ToDecimal(row["Số tiền"]);
                }
            }

            lblSoHoaDon.Text = $"Tổng số hóa đơn: {dt.Rows.Count}";
            lblTongDoanhThu.Text = $"Tổng doanh thu: {tongTien:N0} VNĐ";
        }
    }
}