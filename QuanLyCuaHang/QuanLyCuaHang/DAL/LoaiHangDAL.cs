using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.DAL
{
    public class LoaiHangDAL
    {
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            string sql = @"SELECT MaLoai, TenLoai FROM LoaiHang
                           WHERE TenLoai LIKE @TuKhoa
                           ORDER BY MaLoai";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@TuKhoa", "%" + tuKhoa + "%"));
        }

        public bool TrungTen(string tenLoai, int boQuaMaLoai)
        {
            string sql = "SELECT COUNT(*) FROM LoaiHang WHERE TenLoai = @TenLoai AND MaLoai <> @MaLoai";
            int dem = Convert.ToInt32(DbHelper.ExecuteScalar(sql,
                new SqlParameter("@TenLoai", tenLoai),
                new SqlParameter("@MaLoai", boQuaMaLoai)));
            return dem > 0;
        }

        public int Them(string tenLoai)
        {
            string sql = "INSERT INTO LoaiHang (TenLoai) VALUES (@TenLoai)";
            return DbHelper.ExecuteNonQuery(sql, new SqlParameter("@TenLoai", tenLoai));
        }

        public int Sua(int maLoai, string tenLoai)
        {
            string sql = "UPDATE LoaiHang SET TenLoai = @TenLoai WHERE MaLoai = @MaLoai";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenLoai", tenLoai),
                new SqlParameter("@MaLoai", maLoai));
        }

        public bool DangDuocSuDung(int maLoai)
        {
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaLoai = @MaLoai";
            return Convert.ToInt32(DbHelper.ExecuteScalar(sql, new SqlParameter("@MaLoai", maLoai))) > 0;
        }

        public int Xoa(int maLoai)
        {
            string sql = "DELETE FROM LoaiHang WHERE MaLoai = @MaLoai";
            return DbHelper.ExecuteNonQuery(sql, new SqlParameter("@MaLoai", maLoai));
        }
    }
}
