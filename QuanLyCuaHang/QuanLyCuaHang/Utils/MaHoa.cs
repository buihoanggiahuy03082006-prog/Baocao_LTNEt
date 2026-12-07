using System.Security.Cryptography;
using System.Text;

namespace QuanLyCuaHang.Utils
{
    public static class MaHoa
    {
        /// <summary>Băm mật khẩu SHA-256, trả về chuỗi hex in hoa (64 ký tự).</summary>
        public static string Sha256(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }
    }
}
