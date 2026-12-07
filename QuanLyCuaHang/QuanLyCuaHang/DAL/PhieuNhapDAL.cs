using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHang.Models;

namespace QuanLyCuaHang.DAL
{
    public class PhieuNhapDAL
    {
        public DataTable LayDanhSach()
        {
            string sql = @"SELECT pn.MaPN, pn.NgayNhap, pn.NhaCungCap, tk.HoTen AS NguoiNhap,
                                  (SELECT SUM(SoLuong) FROM ChiTietPhieuNhap WHERE MaPN = pn.MaPN) AS TongSoLuong,
                                  pn.TongTien
                           FROM PhieuNhap pn
                           INNER JOIN TaiKhoan tk ON pn.MaTK = tk.MaTK
                           ORDER BY pn.NgayNhap DESC";
            return DbHelper.ExecuteQuery(sql);
        }

        /// <summary>
        /// Lưu phiếu nhập + chi tiết + cộng tồn kho trong cùng 1 Transaction.
        /// Có lỗi ở bất kỳ bước nào thì Rollback toàn bộ. Trả về mã phiếu nhập mới.
        /// </summary>
        public int LuuPhieuNhap(string nhaCungCap, int maTK, List<ChiTietNhap> dsChiTiet)
        {
            decimal tongTien = 0;
            foreach (ChiTietNhap ct in dsChiTiet) tongTien += ct.SoLuong * ct.GiaNhap;

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Thêm phiếu nhập, lấy mã vừa sinh
                    string sqlPhieu = @"INSERT INTO PhieuNhap (NgayNhap, NhaCungCap, MaTK, TongTien)
                                        VALUES (GETDATE(), @NhaCungCap, @MaTK, @TongTien);
                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    int maPN;
                    using (SqlCommand cmd = new SqlCommand(sqlPhieu, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@NhaCungCap", nhaCungCap);
                        cmd.Parameters.AddWithValue("@MaTK", maTK);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        maPN = (int)cmd.ExecuteScalar();
                    }

                    foreach (ChiTietNhap ct in dsChiTiet)
                    {
                        // 2. Thêm chi tiết phiếu nhập
                        string sqlCT = @"INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, GiaNhap)
                                         VALUES (@MaPN, @MaSP, @SoLuong, @GiaNhap)";
                        using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPN", maPN);
                            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
                            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Cộng tồn kho và cập nhật giá nhập mới nhất của sản phẩm
                        string sqlTon = @"UPDATE SanPham
                                          SET SoLuongTon = SoLuongTon + @SoLuong, GiaNhap = @GiaNhap
                                          WHERE MaSP = @MaSP";
                        using (SqlCommand cmd = new SqlCommand(sqlTon, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("Sản phẩm mã " + ct.MaSP + " không tồn tại.");
                        }
                    }

                    tran.Commit();
                    return maPN;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
