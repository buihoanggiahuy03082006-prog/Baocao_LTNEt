using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.DAL
{
    public class SanPhamDAL
    {
        private const string SELECT_SANPHAM =
            @"SELECT sp.MaSP, sp.TenSP, sp.MaLoai, lh.TenLoai, sp.GiaNhap, sp.GiaBan,
                     sp.SoLuongTon, sp.BaoHanhThang
              FROM SanPham sp
              INNER JOIN LoaiHang lh ON sp.MaLoai = lh.MaLoai ";

        /// <summary>Danh sách sản phẩm, tìm theo tên (để trống = lấy tất cả).</summary>
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            string sql = SELECT_SANPHAM + " WHERE sp.TenSP LIKE @TuKhoa ORDER BY sp.MaSP";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@TuKhoa", "%" + tuKhoa + "%"));
        }

        /// <summary>Sản phẩm có tồn kho nhỏ hơn ngưỡng (dùng cho thống kê).</summary>
        public DataTable LaySanPhamTonThap(int nguong)
        {
            string sql = SELECT_SANPHAM + " WHERE sp.SoLuongTon < @Nguong ORDER BY sp.SoLuongTon, sp.TenSP";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@Nguong", nguong));
        }

        /// <summary>Danh sách cho ComboBox: có thêm cột hiển thị tên + tồn + giá.</summary>
        public DataTable LayDanhSachChoComboBox()
        {
            string sql = @"SELECT MaSP, TenSP, GiaNhap, GiaBan, SoLuongTon,
                                  TenSP + N' (Tồn: ' + CAST(SoLuongTon AS NVARCHAR(10)) + N')' AS HienThi
                           FROM SanPham ORDER BY TenSP";
            return DbHelper.ExecuteQuery(sql);
        }

        public int LaySoLuongTon(int maSP)
        {
            object kq = DbHelper.ExecuteScalar("SELECT SoLuongTon FROM SanPham WHERE MaSP = @MaSP",
                new SqlParameter("@MaSP", maSP));
            return kq == null ? 0 : Convert.ToInt32(kq);
        }

        public int Them(string tenSP, int maLoai, decimal giaNhap, decimal giaBan, int baoHanhThang)
        {
            // Sản phẩm mới có tồn kho = 0, tồn kho chỉ tăng qua chức năng Nhập kho
            string sql = @"INSERT INTO SanPham (TenSP, MaLoai, GiaNhap, GiaBan, SoLuongTon, BaoHanhThang)
                           VALUES (@TenSP, @MaLoai, @GiaNhap, @GiaBan, 0, @BaoHanhThang)";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenSP", tenSP),
                new SqlParameter("@MaLoai", maLoai),
                new SqlParameter("@GiaNhap", giaNhap),
                new SqlParameter("@GiaBan", giaBan),
                new SqlParameter("@BaoHanhThang", baoHanhThang));
        }

        public int Sua(int maSP, string tenSP, int maLoai, decimal giaNhap, decimal giaBan, int baoHanhThang)
        {
            // Không cho sửa trực tiếp số lượng tồn để đảm bảo tồn kho khớp với nhập/bán
            string sql = @"UPDATE SanPham
                           SET TenSP = @TenSP, MaLoai = @MaLoai, GiaNhap = @GiaNhap,
                               GiaBan = @GiaBan, BaoHanhThang = @BaoHanhThang
                           WHERE MaSP = @MaSP";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenSP", tenSP),
                new SqlParameter("@MaLoai", maLoai),
                new SqlParameter("@GiaNhap", giaNhap),
                new SqlParameter("@GiaBan", giaBan),
                new SqlParameter("@BaoHanhThang", baoHanhThang),
                new SqlParameter("@MaSP", maSP));
        }

        /// <summary>Sản phẩm đã có trong phiếu nhập hoặc hóa đơn thì không được xóa.</summary>
        public bool DaPhatSinhGiaoDich(int maSP)
        {
            string sql = @"SELECT (SELECT COUNT(*) FROM ChiTietPhieuNhap WHERE MaSP = @MaSP)
                                + (SELECT COUNT(*) FROM ChiTietHoaDon    WHERE MaSP = @MaSP)";
            return Convert.ToInt32(DbHelper.ExecuteScalar(sql, new SqlParameter("@MaSP", maSP))) > 0;
        }

        public int Xoa(int maSP)
        {
            return DbHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSP = @MaSP",
                new SqlParameter("@MaSP", maSP));
        }
    }
}
