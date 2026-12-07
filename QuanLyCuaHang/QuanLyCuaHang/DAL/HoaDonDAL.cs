using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHang.Models;

namespace QuanLyCuaHang.DAL
{
    public class HoaDonDAL
    {
        private const string SELECT_HOADON =
            @"SELECT hd.MaHD, hd.NgayLap, kh.TenKH, kh.SoDienThoai, tk.HoTen AS NhanVien,
                     (SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD = hd.MaHD) AS SoThietBi,
                     hd.TongTien
              FROM HoaDon hd
              INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
              INNER JOIN TaiKhoan  tk ON hd.MaTK = tk.MaTK ";

        /// <summary>Serial/IMEI đã tồn tại trong một hóa đơn đã bán hay chưa.</summary>
        public bool SerialDaBan(string serial)
        {
            object kq = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM ChiTietHoaDon WHERE Serial = @Serial",
                new SqlParameter("@Serial", serial));
            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>
        /// Lưu hóa đơn + chi tiết + trừ tồn kho trong 1 Transaction.
        /// Kiểm tra lại tồn kho và Serial ngay trong Transaction để tránh bán vượt / bán trùng.
        /// Trả về mã hóa đơn mới.
        /// </summary>
        public int LuuHoaDon(int maKH, int maTK, List<ChiTietBan> dsChiTiet)
        {
            decimal tongTien = 0;
            foreach (ChiTietBan ct in dsChiTiet) tongTien += ct.DonGia;

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Thêm hóa đơn
                    string sqlHD = @"INSERT INTO HoaDon (NgayLap, MaKH, MaTK, TongTien)
                                     VALUES (GETDATE(), @MaKH, @MaTK, @TongTien);
                                     SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    int maHD;
                    using (SqlCommand cmd = new SqlCommand(sqlHD, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.Parameters.AddWithValue("@MaTK", maTK);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        maHD = (int)cmd.ExecuteScalar();
                    }

                    foreach (ChiTietBan ct in dsChiTiet)
                    {
                        // 2. Kiểm tra Serial chưa từng bán
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM ChiTietHoaDon WHERE Serial = @Serial", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Serial", ct.Serial);
                            if ((int)cmd.ExecuteScalar() > 0)
                                throw new Exception("Serial/IMEI \"" + ct.Serial + "\" đã được bán trước đó.");
                        }

                        // 3. Trừ tồn kho: chỉ trừ khi còn hàng (SoLuongTon >= 1)
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE SanPham SET SoLuongTon = SoLuongTon - 1
                              WHERE MaSP = @MaSP AND SoLuongTon >= 1", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("Sản phẩm mã " + ct.MaSP + " không đủ số lượng tồn kho.");
                        }

                        // 4. Thêm chi tiết hóa đơn (1 dòng = 1 thiết bị)
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO ChiTietHoaDon (MaHD, MaSP, Serial, DonGia)
                              VALUES (@MaHD, @MaSP, @Serial, @DonGia)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHD);
                            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
                            cmd.Parameters.AddWithValue("@Serial", ct.Serial);
                            cmd.Parameters.AddWithValue("@DonGia", ct.DonGia);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return maHD;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Tìm hóa đơn theo mã (nếu có) và/hoặc theo ngày lập (nếu có).</summary>
        public DataTable TimKiem(int? maHD, DateTime? ngayLap)
        {
            string sql = SELECT_HOADON +
                @" WHERE (@MaHD IS NULL OR hd.MaHD = @MaHD)
                     AND (@Ngay IS NULL OR CAST(hd.NgayLap AS DATE) = @Ngay)
                   ORDER BY hd.NgayLap DESC";
            SqlParameter pMa = new SqlParameter("@MaHD", SqlDbType.Int);
            pMa.Value = maHD.HasValue ? (object)maHD.Value : DBNull.Value;
            SqlParameter pNgay = new SqlParameter("@Ngay", SqlDbType.Date);
            pNgay.Value = ngayLap.HasValue ? (object)ngayLap.Value.Date : DBNull.Value;
            return DbHelper.ExecuteQuery(sql, pMa, pNgay);
        }

        /// <summary>Hóa đơn trong khoảng ngày (tính cả ngày bắt đầu và ngày kết thúc).</summary>
        public DataTable LayTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = SELECT_HOADON +
                @" WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                   ORDER BY hd.NgayLap";
            return DbHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)));
        }

        public DataTable LayChiTiet(int maHD)
        {
            string sql = @"SELECT ct.MaCTHD, sp.TenSP, ct.Serial, 1 AS SoLuong, ct.DonGia,
                                  ct.DonGia AS ThanhTien, sp.BaoHanhThang
                           FROM ChiTietHoaDon ct
                           INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           WHERE ct.MaHD = @MaHD
                           ORDER BY ct.MaCTHD";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@MaHD", maHD));
        }

        /// <summary>
        /// Tra cứu bảo hành theo Serial/IMEI hoặc theo SĐT khách hàng.
        /// Ngày hết hạn = Ngày mua + Số tháng bảo hành.
        /// </summary>
        public DataTable TraCuuBaoHanh(string tuKhoa, bool theoSerial)
        {
            string dieuKien = theoSerial ? "ct.Serial = @TuKhoa" : "kh.SoDienThoai = @TuKhoa";
            string sql = @"SELECT ct.Serial, sp.TenSP, kh.TenKH, kh.SoDienThoai, hd.MaHD,
                                  hd.NgayLap AS NgayMua, sp.BaoHanhThang,
                                  DATEADD(MONTH, sp.BaoHanhThang, hd.NgayLap) AS NgayHetHan,
                                  CASE WHEN CAST(DATEADD(MONTH, sp.BaoHanhThang, hd.NgayLap) AS DATE)
                                            >= CAST(GETDATE() AS DATE)
                                       THEN N'Còn bảo hành' ELSE N'Hết hạn bảo hành' END AS TrangThai
                           FROM ChiTietHoaDon ct
                           INNER JOIN HoaDon    hd ON ct.MaHD = hd.MaHD
                           INNER JOIN SanPham   sp ON ct.MaSP = sp.MaSP
                           INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                           WHERE " + dieuKien + @"
                           ORDER BY hd.NgayLap DESC";
            // dieuKien chỉ là 1 trong 2 chuỗi cố định ở trên, dữ liệu người dùng vẫn truyền qua tham số
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@TuKhoa", tuKhoa));
        }
    }
}
