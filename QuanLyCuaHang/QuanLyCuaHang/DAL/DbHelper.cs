using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.DAL
{
    /// <summary>
    /// Lớp tiện ích kết nối SQL Server bằng ADO.NET.
    /// Mọi câu lệnh đều truyền tham số (SqlParameter), không nối chuỗi dữ liệu người dùng.
    /// </summary>
    public static class DbHelper
    {
        // SỬA CHUỖI KẾT NỐI CHO PHÙ HỢP VỚI MÁY CỦA BẠN:
        //  - SQL Server bản đầy đủ:  Data Source=.
        //  - SQL Server Express:     Data Source=.\SQLEXPRESS
        //  - Đăng nhập bằng tài khoản sa: thay "Integrated Security=True" bằng "User ID=sa;Password=..."
        public static string ConnectionString =
            @"Data Source=.;Initial Catalog=QuanLyCuaHangCongNghe;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>Thực thi câu SELECT, trả về DataTable.</summary>
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        /// <summary>Thực thi INSERT/UPDATE/DELETE, trả về số dòng bị ảnh hưởng.</summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Thực thi câu lệnh trả về 1 giá trị (COUNT, SCOPE_IDENTITY...).</summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
