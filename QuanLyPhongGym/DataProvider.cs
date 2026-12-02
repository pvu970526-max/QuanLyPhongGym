using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyPhongGym
{
    /// <summary>
    /// Lớp trung gian duy nhất làm việc trực tiếp với SQL Server.
    /// Mọi form đều gọi qua lớp này, không tự biết chuỗi kết nối.
    /// </summary>
    public static class DataProvider
    {
        // Đọc chuỗi kết nối từ App.config (name = "GymDB")
        private static readonly string chuoiKetNoi =
            ConfigurationManager.ConnectionStrings["GymDB"].ConnectionString;

        /// <summary>Chạy câu SELECT, trả về bảng dữ liệu (nhiều dòng).</summary>
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] thamSo)
        {
            using (var conn = new SqlConnection(chuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (thamSo != null) cmd.Parameters.AddRange(thamSo);
                var bang = new DataTable();
                new SqlDataAdapter(cmd).Fill(bang);
                return bang;
            }
        }

        /// <summary>Chạy INSERT / UPDATE / DELETE, trả về số dòng bị ảnh hưởng.</summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] thamSo)
        {
            using (var conn = new SqlConnection(chuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (thamSo != null) cmd.Parameters.AddRange(thamSo);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Tạo một kết nối mới (chưa mở) để form tự quản lý giao dịch SqlTransaction.
        /// </summary>
        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(chuoiKetNoi);
        }
    }
}