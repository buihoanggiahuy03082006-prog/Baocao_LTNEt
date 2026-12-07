# Quản lý cửa hàng thiết bị công nghệ (C# WinForms + SQL Server)

Bài tập lớn môn Lập trình .NET. Phần mềm quản lý bán hàng cho cửa hàng điện thoại, laptop, phụ kiện:
đăng nhập phân quyền, sản phẩm, nhập kho, khách hàng, bán hàng theo Serial/IMEI, lịch sử hóa đơn,
tra cứu bảo hành và thống kê.

## 1. Yêu cầu

| Thành phần | Phiên bản |
|---|---|
| Visual Studio | 2022 (cài workload **.NET desktop development**) |
| .NET | .NET 8 (`net8.0-windows`) |
| SQL Server | 2016 trở lên (Express cũng được) + SQL Server Management Studio |
| Thư viện | `Microsoft.Data.SqlClient` 5.2.2 (NuGet, Visual Studio tự tải khi build) |

## 2. Cài đặt và chạy

1. **Tạo CSDL:** mở `Database/QuanLyCuaHang.sql` trong SSMS rồi bấm **Execute (F5)**.
   Script xóa database `QuanLyCuaHangCongNghe` cũ (nếu có), tạo lại 8 bảng và thêm dữ liệu mẫu.
2. **Sửa chuỗi kết nối** trong `QuanLyCuaHang/DAL/DbHelper.cs`:
   ```csharp
   // SQL Server bản đầy đủ
   @"Data Source=.;Initial Catalog=QuanLyCuaHangCongNghe;Integrated Security=True;TrustServerCertificate=True"
   // SQL Server Express
   @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyCuaHangCongNghe;Integrated Security=True;TrustServerCertificate=True"
   ```
3. Mở `QuanLyCuaHang.sln` bằng Visual Studio, bấm **F5**.

**Tài khoản mẫu**

| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| `admin` | `123` | Admin: dùng tất cả chức năng |
| `nhanvien` | `123` | Nhân viên: Bán hàng, Khách hàng, Tra cứu (lịch sử hóa đơn, bảo hành) |

Mật khẩu lưu trong CSDL dạng băm SHA-256. Phần mềm không có màn hình quản lý tài khoản (ngoài phạm vi đề tài).
Muốn thêm tài khoản thì chạy SQL:
```sql
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro)
VALUES ('nv2', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123'), 2), N'Nhân viên 2', N'NhanVien');
```

## 3. Cấu trúc project

```
QuanLyCuaHang/
├── QuanLyCuaHang.sln
├── Database/
│   └── QuanLyCuaHang.sql          Tạo CSDL + dữ liệu mẫu
├── docs/
│   ├── BaoCao.md                  Nội dung báo cáo Word, Use Case, ERD
│   └── Slide.md                   Dàn ý slide PowerPoint + kịch bản demo
└── QuanLyCuaHang/
    ├── Program.cs                 Điểm khởi động: mở FrmDangNhap
    ├── DAL/                       Truy cập dữ liệu (ADO.NET, truy vấn có tham số)
    │   ├── DbHelper.cs            Chuỗi kết nối + ExecuteQuery/NonQuery/Scalar
    │   ├── TaiKhoanDAL.cs         Đăng nhập
    │   ├── LoaiHangDAL.cs         CRUD loại hàng
    │   ├── SanPhamDAL.cs          CRUD sản phẩm, tồn kho thấp
    │   ├── KhachHangDAL.cs        CRUD khách hàng
    │   ├── PhieuNhapDAL.cs        Lưu phiếu nhập (Transaction)
    │   └── HoaDonDAL.cs           Lưu hóa đơn (Transaction), lịch sử, thống kê, bảo hành
    ├── Models/
    │   ├── Session.cs             Người dùng đang đăng nhập + quyền
    │   ├── ChiTietNhap.cs         Dòng phiếu nhập
    │   └── ChiTietBan.cs          Dòng hóa đơn (1 thiết bị, 1 Serial)
    ├── Utils/
    │   ├── ThongBao.cs            MessageBox dùng chung, dịch lỗi SQL sang tiếng Việt
    │   ├── GridHelper.cs          Đặt tiêu đề cột, định dạng tiền/ngày cho DataGridView
    │   └── MaHoa.cs               Băm SHA-256 mật khẩu
    └── Forms/                     Mỗi chức năng 1 form (.cs + .Designer.cs)
        ├── FrmDangNhap            1. Đăng nhập
        ├── FrmMain                Màn hình chính, phân quyền
        ├── FrmLoaiHang            2. Loại hàng
        ├── FrmSanPham             2. Sản phẩm
        ├── FrmNhapKho             3. Nhập kho
        ├── FrmKhachHang           4. Khách hàng
        ├── FrmBanHang             5. Bán hàng, lập hóa đơn
        ├── FrmLichSuHoaDon        6. Lịch sử hóa đơn
        ├── FrmBaoHanh             7. Tra cứu bảo hành
        └── FrmThongKe             8. Thống kê doanh thu và tồn kho
```

Các file `.Designer.cs` viết theo đúng định dạng của Visual Studio, nên có thể mở form trong
Designer để kéo thả, chỉnh vị trí.

## 4. Một số quy tắc nghiệp vụ

- **Tồn kho** chỉ thay đổi qua Nhập kho (+) và Bán hàng (−). Sản phẩm mới có tồn = 0; ô "Số lượng tồn" trên form Sản phẩm chỉ để xem.
- **Nhập kho:** lưu phiếu, lưu chi tiết, cộng tồn và cập nhật giá nhập mới nhất trong **một SqlTransaction**.
- **Bán hàng:** mỗi dòng chi tiết = 1 thiết bị = 1 Serial/IMEI. Phần mềm kiểm tra:
  Serial trùng trong hóa đơn đang lập, Serial đã bán (CSDL), tồn kho đủ. Khi lưu, hóa đơn, chi tiết
  và trừ tồn chạy trong **một SqlTransaction**. Lệnh `UPDATE ... WHERE SoLuongTon >= 1` và ràng buộc `UNIQUE(Serial)`
  chặn bán vượt và bán trùng ngay cả khi 2 máy lập hóa đơn cùng lúc. Lỗi ở bất kỳ bước nào sẽ Rollback toàn bộ.
- **Bảo hành:** Ngày hết hạn = Ngày mua + Số tháng bảo hành (`DATEADD(MONTH, ...)`). Còn hạn nếu ngày hết hạn ≥ hôm nay.
- **Xóa:** không xóa được loại hàng đang có sản phẩm, sản phẩm đã có phiếu nhập/hóa đơn, khách hàng đã có hóa đơn.
