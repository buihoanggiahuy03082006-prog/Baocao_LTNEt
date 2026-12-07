namespace QuanLyCuaHang.Models
{
    /// <summary>Một dòng trong hóa đơn (chưa lưu): 1 thiết bị = 1 Serial/IMEI.</summary>
    public class ChiTietBan
    {
        public int MaSP { get; set; }
        public string Serial { get; set; }
        public decimal DonGia { get; set; }
    }
}
