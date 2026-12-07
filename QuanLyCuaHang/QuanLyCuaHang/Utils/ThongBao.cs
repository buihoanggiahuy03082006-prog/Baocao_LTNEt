using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.Utils
{
    /// <summary>Các hộp thoại thông báo dùng chung.</summary>
    public static class ThongBao
    {
        public static void ThanhCong(string noiDung)
        {
            MessageBox.Show(noiDung, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Hiển thị lỗi, chuyển lỗi SQL thường gặp sang tiếng Việt dễ hiểu.</summary>
        public static void Loi(Exception ex)
        {
            string noiDung = ex.Message;
            SqlException sqlEx = ex as SqlException;
            if (sqlEx != null)
            {
                switch (sqlEx.Number)
                {
                    case 547:
                        noiDung = "Dữ liệu đang được sử dụng ở bảng khác (hoặc vi phạm ràng buộc), không thể thực hiện thao tác.";
                        break;
                    case 2627:
                    case 2601:
                        noiDung = "Dữ liệu bị trùng với bản ghi đã có (khóa chính / giá trị duy nhất).";
                        break;
                    case 2:
                    case 53:
                    case 4060:
                    case 18456:
                        noiDung = "Không kết nối được SQL Server. Kiểm tra lại chuỗi kết nối trong DAL/DbHelper.cs.\n\nChi tiết: " + sqlEx.Message;
                        break;
                }
            }
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
