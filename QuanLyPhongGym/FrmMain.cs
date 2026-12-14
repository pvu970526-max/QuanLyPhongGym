namespace QuanLyPhongGym
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();


            lblNguoiDung.Text = "XIN CHÀO " ;

            lblNguoiDung.Text = "XIN CHÀO ";


            // ===== Phần của Phong =====
            btnHoiVien.Click += (s, e) =>
            {
                using (var f = new FrmHoiVien()) f.ShowDialog();
            };

            btnGoiTap.Click += (s, e) =>
            {
                using (var f = new FrmGoiTap()) f.ShowDialog();
            };

            btnDangKyMoi.Click += (s, e) =>
            {
                using (var f = new FrmDangKyMoi()) f.ShowDialog();
            };

            // ===== Phần của Lâm =====
            // Khi làm xong form, thay dòng ChuaCo(...) bằng đoạn mở form thật, ví dụ:
            //   btnNhanVien.Click += (s, e) => { using (var f = new FrmNhanVien()) f.ShowDialog(); };
            btnNhanVien.Click += (s, e) => ChuaCo("Quản lý nhân viên");
            btnHoaDon.Click += (s, e) => ChuaCo("Quản lý hóa đơn");
            btnGiaHanThe.Click += (s, e) => ChuaCo("Gia hạn thẻ");

            // ===== Phần của Khôi =====
            // Khi làm xong form, thay dòng ChuaCo(...) bằng đoạn mở form thật, ví dụ:
            //   btnDiemDanh.Click += (s, e) => { using (var f = new FrmDiemDanh()) f.ShowDialog(); };

            btnDiemDanh.Click += (s, e) => ChuaCo("Điểm danh");
            btnThongKe.Click += (s, e) => ChuaCo("Thống kê doanh thu");
            btnHuanLuyenVien.Click += (s, e) => ChuaCo("Quản lý huấn luyện viên");

            btnDiemDanh.Click += (s, e) => 
            { 
                using (var f = new FrmDiemDanh()) f.ShowDialog(); 
            };
            btnThongKe.Click += (s, e) => 
            { 
                using (var f = new FrmThongKe()) f.ShowDialog(); 
            };
            btnHuanLuyenVien.Click += (s, e) => 
            { 
                using (var f = new FrmHuanLuyenVien()) f.ShowDialog(); 
            };


            btnThoat.Click += (s, e) => Close();
        }

        private static void ChuaCo(string tenChucNang)
        {
            MessageBox.Show(tenChucNang + ": chức năng đang được phát triển.", "Thông báo");
        }

        private void btnDangKyMoi_Click(object sender, EventArgs e)
        {

        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }


        private void btnDiemDanh_Click(object sender, EventArgs e)
        {

        }

    }
}
