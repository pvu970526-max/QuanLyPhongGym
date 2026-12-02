namespace QuanLyPhongGym
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var dangNhap = new FrmDangNhap())
            {
                // Không đăng nhập thành công thì thoát chương trình
                if (dangNhap.ShowDialog() != DialogResult.OK) return;
            }


            Application.Run(new FrmMain());
        }
    }
}