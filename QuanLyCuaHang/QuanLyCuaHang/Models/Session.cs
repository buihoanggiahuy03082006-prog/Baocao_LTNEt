namespace QuanLyCuaHang.Models
{
    /// <summary>Lưu thông tin tài khoản đang đăng nhập.</summary>
    public static class Session
    {
        public const string ROLE_ADMIN = "Admin";
        public const string ROLE_NHANVIEN = "NhanVien";

        public static int MaTK { get; set; }
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }

        public static bool IsAdmin
        {
            get { return VaiTro == ROLE_ADMIN; }
        }

        public static void Clear()
        {
            MaTK = 0;
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
        }
    }
}
