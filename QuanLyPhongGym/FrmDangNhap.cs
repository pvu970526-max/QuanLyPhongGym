using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QuanLyPhongGym
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();

            txtMatKhau.UseSystemPasswordChar = true;     // ẩn mật khẩu
            AcceptButton = btnDangNhap;                  // nhấn Enter = bấm Đăng nhập
            CancelButton = btnThoat;                     // nhấn Esc = bấm Thoát
            btnThoat.DialogResult = DialogResult.Cancel;

            // Gắn sự kiện bằng code
            btnDangNhap.Click += btnDangNhap_Click;
            chkHienThiMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
        }

        // Tích "Hiện mật khẩu" thì hiện chữ, bỏ tích thì ẩn lại
        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            // 1. Kiểm tra dữ liệu nhập
            if (tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Truy vấn CÓ THAM SỐ (chống SQL Injection), so sánh mật khẩu đã băm
                const string sql =
                    @"SELECT MaNV, HoTen, VaiTro
                      FROM NhanVien
                      WHERE TenDangNhap = @ten AND MatKhau = @mk AND TrangThai = 1";

                DataTable kq = DataProvider.ExecuteQuery(sql,
                    new SqlParameter("@ten", tenDangNhap),
                    new SqlParameter("@mk", BamSha256(matKhau)));

                // 3. Không có dòng nào = sai tài khoản hoặc mật khẩu
                if (kq.Rows.Count == 0)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                // 4. Đúng: lưu thông tin phiên đăng nhập rồi đóng form
                DataRow dong = kq.Rows[0];
                PhienDangNhap.MaNV = Convert.ToInt32(dong["MaNV"]);
                PhienDangNhap.HoTen = dong["HoTen"].ToString() ?? "";
                PhienDangNhap.VaiTro = dong["VaiTro"].ToString() ?? "";

                DialogResult = DialogResult.OK;          // báo cho Program.cs biết đã đăng nhập đúng
            }
            catch (SqlException)
            {
                MessageBox.Show("Không kết nối được CSDL.\nKiểm tra lại tên server trong App.config.",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Băm SHA-256 ra chuỗi hex CHỮ HOA, khớp với HASHBYTES('SHA2_256', ...) trong file SQL
        private static string BamSha256(string chuoi)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes(chuoi));
                return BitConverter.ToString(b).Replace("-", "");
            }
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}