using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.DAL
{
    public class KhachHangDAL
    {
        /// <summary>Danh sách khách hàng, tìm theo số điện thoại (để trống = lấy tất cả).</summary>
        public DataTable LayDanhSach(string soDienThoai = "")
        {
            string sql = @"SELECT MaKH, TenKH, SoDienThoai, DiaChi
                           FROM KhachHang
                           WHERE SoDienThoai LIKE @SDT
                           ORDER BY MaKH";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@SDT", "%" + soDienThoai + "%"));
        }

        /// <summary>Danh sách cho ComboBox bán hàng: "Tên - SĐT".</summary>
        public DataTable LayDanhSachChoComboBox()
        {
            string sql = @"SELECT MaKH, TenKH, SoDienThoai, DiaChi,
                                  TenKH + N' - ' + SoDienThoai AS HienThi
                           FROM KhachHang ORDER BY TenKH";
            return DbHelper.ExecuteQuery(sql);
        }

        public bool TrungSoDienThoai(string soDienThoai, int boQuaMaKH)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = @SDT AND MaKH <> @MaKH";
            return Convert.ToInt32(DbHelper.ExecuteScalar(sql,
                new SqlParameter("@SDT", soDienThoai),
                new SqlParameter("@MaKH", boQuaMaKH))) > 0;
        }

        public int Them(string tenKH, string soDienThoai, string diaChi)
        {
            string sql = @"INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi)
                           VALUES (@TenKH, @SDT, @DiaChi)";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@SDT", soDienThoai),
                new SqlParameter("@DiaChi", (object)diaChi ?? DBNull.Value));
        }

        public int Sua(int maKH, string tenKH, string soDienThoai, string diaChi)
        {
            string sql = @"UPDATE KhachHang
                           SET TenKH = @TenKH, SoDienThoai = @SDT, DiaChi = @DiaChi
                           WHERE MaKH = @MaKH";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@SDT", soDienThoai),
                new SqlParameter("@DiaChi", (object)diaChi ?? DBNull.Value),
                new SqlParameter("@MaKH", maKH));
        }

        public bool DaCoHoaDon(int maKH)
        {
            return Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM HoaDon WHERE MaKH = @MaKH",
                new SqlParameter("@MaKH", maKH))) > 0;
        }

        public int Xoa(int maKH)
        {
            return DbHelper.ExecuteNonQuery("DELETE FROM KhachHang WHERE MaKH = @MaKH",
                new SqlParameter("@MaKH", maKH));
        }
    }
}
