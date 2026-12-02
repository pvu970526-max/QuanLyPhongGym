namespace QuanLyPhongGym
{
    /// <summary>
    /// Lưu thông tin nhân viên đang đăng nhập để các form khác dùng
    /// (ví dụ form đăng ký mới cần biết MaNV của người lập đơn).
    /// </summary>
    public static class PhienDangNhap
    {
        public static int MaNV { get; set; }
        public static string HoTen { get; set; } = "";
        public static string VaiTro { get; set; } = "";
    }
}