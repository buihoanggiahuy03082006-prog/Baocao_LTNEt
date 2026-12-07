using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.DAL
{
    public class TaiKhoanDAL
    {
        /// <summary>Trả về dòng tài khoản nếu đúng tên đăng nhập + mật khẩu, ngược lại trả về null.</summary>
        public DataRow DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT MaTK, TenDangNhap, HoTen, VaiTro
                           FROM TaiKhoan
                           WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            DataTable dt = DbHelper.ExecuteQuery(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", MaHoa.Sha256(matKhau)));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}
