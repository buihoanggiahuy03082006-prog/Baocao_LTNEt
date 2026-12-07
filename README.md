# 🏢 XÂY DỰNG PHẦN MỀM QUẢN LÝ CỬA HÀNG THIẾT BỊ CÔNG NGHỆ

---

## 📖 1. GIỚI THIỆU ĐỀ TÀI

* **Học phần:** Lập trình .NETTt
* **Đề tài:** Xây dựng phần mềm quản lý cửa hàng thiết bị công nghệ (điện thoại, laptop, máy tính bảng, phụ kiện).
* **Công nghệ:** C# Windows Forms kết nối SQL Server bằng ADO.NET.

Phần mềm chạy trên máy tính tại cửa hàng, dùng cho chủ cửa hàng (**Admin**) và nhân viên bán hàng (**Nhân viên**). Phần mềm hỗ trợ quản lý sản phẩm, nhập kho, khách hàng và bán hàng. Mỗi thiết bị bán ra được quản lý theo mã **Serial/IMEI** riêng để tra cứu bảo hành. Phần mềm cũng thống kê doanh thu và cảnh báo sản phẩm sắp hết hàng.

Hệ thống gồm **9 chức năng**, chia thành 3 nhóm:

**Nhóm 1 – Hệ thống & Bán hàng**

1. **Đăng nhập & Phân quyền:** Đăng nhập bằng tài khoản và mật khẩu (mật khẩu được băm SHA-256). **Admin** dùng tất cả chức năng; **Nhân viên** chỉ dùng Bán hàng, Khách hàng và Tra cứu. Tài khoản do Admin cấp, không có tự đăng ký vì đây là phần mềm nội bộ.
2. **Bán hàng & Lập hóa đơn:** Chọn khách hàng, chọn sản phẩm, nhập **Serial/IMEI** của từng thiết bị (mỗi dòng hóa đơn = 1 thiết bị). Phần mềm kiểm tra tồn kho và Serial chưa từng bán, tự tính thành tiền và tổng tiền. Khi lưu, hóa đơn, chi tiết và việc trừ tồn kho chạy trong một **SQL Transaction**. Không cho bán vượt số lượng tồn.
3. **Tra cứu Lịch sử hóa đơn:** Tìm theo mã hóa đơn hoặc ngày lập; chọn hóa đơn để xem khách hàng, thiết bị (kèm Serial) và tổng tiền.

**Nhóm 2 – Sản phẩm, Kho & Bảo hành**

4. **Quản lý Sản phẩm:** Thêm, sửa, xóa, tìm kiếm theo tên. Thông tin gồm mã, tên, loại hàng, giá nhập, giá bán, số lượng tồn và số tháng bảo hành.
5. **Quản lý Nhập kho:** Lập phiếu nhập: nhập tên nhà cung cấp, chọn sản phẩm, số lượng, giá nhập. Lưu phiếu và tự động cộng tồn kho trong cùng một **SQL Transaction**.
6. **Tra cứu Bảo hành:** Tra theo Serial/IMEI hoặc số điện thoại khách hàng. Phần mềm tự tính **Ngày hết hạn = Ngày mua + Số tháng bảo hành** và hiển thị trạng thái *Còn bảo hành* (xanh) / *Hết hạn* (đỏ).

**Nhóm 3 – Danh mục, Khách hàng & Thống kê**

7. **Quản lý Loại hàng:** Thêm, sửa, xóa, tìm kiếm loại hàng (Điện thoại, Laptop, Máy tính bảng, Phụ kiện...).
8. **Quản lý Khách hàng:** Thêm, sửa, xóa, tìm kiếm theo số điện thoại.
9. **Thống kê Doanh thu & Tồn kho:** Chọn `Từ ngày` – `Đến ngày` để liệt kê hóa đơn và tính tổng doanh thu; hiển thị sản phẩm có số lượng tồn dưới 5.

---

## 👥 2. THÀNH VIÊN NHÓM THỰC HIỆN

<table>
  <thead>
    <tr>
      <th align="center">STT</th>
      <th align="center">Họ và Tên</th>
      <th align="center">Vai trò chính</th>
      <th align="center">Phân công nhiệm vụ cụ thể</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center">1</td>
      <td align="center"><b>Bùi Hoàng Gia Huy</b></td>
      <td align="center">Nhóm trưởng</td>
      <td>
        <b>Hệ thống & Bán hàng:</b><br>
        1. Đăng nhập & Phân quyền: đăng nhập, phân quyền Admin / Nhân viên (<code>FrmDangNhap</code>, <code>FrmMain</code>, <code>TaiKhoanDAL</code>, <code>Session</code>).<br>
        2. Bán hàng & Lập hóa đơn: chọn khách hàng, sản phẩm, nhập Serial/IMEI, kiểm tra tồn kho và Serial trùng, lưu hóa đơn bằng Transaction (<code>FrmBanHang</code>, <code>HoaDonDAL.LuuHoaDon</code>).<br>
        3. Tra cứu Lịch sử hóa đơn: tìm theo mã hoặc ngày lập, xem chi tiết hóa đơn (<code>FrmLichSuHoaDon</code>).<br>
        <i>Ngoài ra:</i> thiết kế cơ sở dữ liệu SQL Server (8 bảng, khóa chính, khóa ngoại, ràng buộc, dữ liệu mẫu – <code>Database/QuanLyCuaHang.sql</code>) và lớp kết nối dùng chung <code>DbHelper</code>.
      </td>
    </tr>
    <tr>
      <td align="center">2</td>
      <td align="center"><b>Nguyễn Quang Huy</b></td>
      <td align="center">Thành viên</td>
      <td>
        <b>Sản phẩm, Kho & Bảo hành:</b><br>
        4. Quản lý Sản phẩm: thêm, sửa, xóa, tìm kiếm theo tên (<code>FrmSanPham</code>, <code>SanPhamDAL</code>).<br>
        5. Quản lý Nhập kho: lập phiếu nhập, lưu phiếu và cập nhật tồn kho bằng Transaction (<code>FrmNhapKho</code>, <code>PhieuNhapDAL</code>).<br>
        6. Tra cứu Bảo hành: tra theo Serial/IMEI hoặc SĐT, tính ngày hết hạn và trạng thái bảo hành (<code>FrmBaoHanh</code>, <code>HoaDonDAL.TraCuuBaoHanh</code>).
      </td>
    </tr>
    <tr>
      <td align="center">3</td>
      <td align="center"><b>Đinh Xuân Trường</b></td>
      <td align="center">Thành viên</td>
      <td>
        <b>Danh mục, Khách hàng & Thống kê:</b><br>
        7. Quản lý Loại hàng: thêm, sửa, xóa, tìm kiếm (<code>FrmLoaiHang</code>, <code>LoaiHangDAL</code>).<br>
        8. Quản lý Khách hàng: thêm, sửa, xóa, tìm kiếm theo số điện thoại (<code>FrmKhachHang</code>, <code>KhachHangDAL</code>).<br>
        9. Thống kê Doanh thu & Tồn kho: doanh thu theo khoảng thời gian, sản phẩm tồn dưới 5 (<code>FrmThongKe</code>).
      </td>
    </tr>
  </tbody>
</table>

---

## 🔗 3. LIÊN KẾT GIỮA CÁC PHẦN

Cả 9 chức năng nối thành **một quy trình kinh doanh** của cửa hàng. Phần của người này tạo dữ liệu cho phần của người kia:

```
 Loại hàng ──► Sản phẩm ──► Nhập kho ──► Bán hàng ──► Lịch sử hóa đơn
 (Trường)      (Q.Huy)      (Q.Huy)      (G.Huy)      (G.Huy)
                                            ▲    │
 Khách hàng ────────────────────────────────┘    ├──► Tra cứu Bảo hành (Q.Huy)
 (Trường)                                        └──► Thống kê         (Trường)
```

| Dữ liệu dùng chung | Người tạo ra | Người sử dụng |
|---|---|---|
| Loại hàng (`LoaiHang`) | Đinh Xuân Trường | Nguyễn Quang Huy – chọn loại khi thêm sản phẩm |
| Khách hàng (`KhachHang`) | Đinh Xuân Trường | Bùi Hoàng Gia Huy – chọn khách khi bán hàng |
| Tồn kho, giá bán (`SanPham`) | Nguyễn Quang Huy | Bùi Hoàng Gia Huy – kiểm tra tồn kho khi bán |
| Serial, ngày mua (`ChiTietHoaDon`, `HoaDon`) | Bùi Hoàng Gia Huy | Nguyễn Quang Huy – tính hạn bảo hành |
| Doanh thu, tồn kho (`HoaDon`, `SanPham`) | Bùi Hoàng Gia Huy, Nguyễn Quang Huy | Đinh Xuân Trường – thống kê |
| `DbHelper`, `Session`, `ThongBao`, `GridHelper` | Bùi Hoàng Gia Huy | Cả nhóm |

---

## 🛠️ 4. CÔNG NGHỆ & CƠ SỞ DỮ LIỆU

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (.NET 8), DataGridView |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Truy cập dữ liệu | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlTransaction`), truy vấn có tham số |
| Công cụ | Visual Studio 2022/2026, SQL Server Management Studio |

**Cơ sở dữ liệu `QuanLyCuaHangCongNghe` gồm 8 bảng:**

| Bảng | Nội dung | Liên kết |
|---|---|---|
| `TaiKhoan` | Tài khoản đăng nhập, vai trò | — |
| `LoaiHang` | Loại hàng | — |
| `SanPham` | Sản phẩm, giá, tồn kho, bảo hành | `MaLoai` → LoaiHang |
| `KhachHang` | Khách hàng (SĐT duy nhất) | — |
| `PhieuNhap` | Phiếu nhập, nhà cung cấp | `MaTK` → TaiKhoan |
| `ChiTietPhieuNhap` | Sản phẩm, số lượng, giá nhập | `MaPN` → PhieuNhap, `MaSP` → SanPham |
| `HoaDon` | Hóa đơn bán | `MaKH` → KhachHang, `MaTK` → TaiKhoan |
| `ChiTietHoaDon` | Mỗi dòng 1 thiết bị, **Serial UNIQUE** | `MaHD` → HoaDon, `MaSP` → SanPham |

---

## 🚀 5. CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH

1. **Tạo CSDL:** mở `Database/QuanLyCuaHang.sql` trong SSMS rồi bấm **Execute (F5)**.
2. **Sửa chuỗi kết nối** trong `QuanLyCuaHang/DAL/DbHelper.cs` cho đúng tên server SQL, ví dụ:
   ```csharp
   @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyCuaHangCongNghe;Integrated Security=True;TrustServerCertificate=True"
   ```
3. Mở `QuanLyCuaHang.sln` bằng Visual Studio (cần workload **.NET desktop development** và **.NET 8.0 Runtime**), bấm **F5**.

**Tài khoản mẫu:**

| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| `admin` | `123` | Admin: tất cả chức năng |
| `nhanvien` | `123` | Nhân viên: Bán hàng, Khách hàng, Tra cứu |

Admin thêm tài khoản mới bằng SQL:
```sql
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro)
VALUES ('nv2', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123'), 2), N'Nhân viên 2', N'NhanVien');
```

---

## 📁 6. CẤU TRÚC THƯ MỤC

```
QuanLyCuaHang/
├── QuanLyCuaHang.sln
├── Database/QuanLyCuaHang.sql     Tạo CSDL + dữ liệu mẫu
├── docs/                          Tài liệu báo cáo và slide
└── QuanLyCuaHang/
    ├── Program.cs                 Khởi động chương trình (mở FrmDangNhap)
    ├── DAL/                       Truy cập dữ liệu: DbHelper, TaiKhoanDAL, LoaiHangDAL,
    │                              SanPhamDAL, KhachHangDAL, PhieuNhapDAL, HoaDonDAL
    ├── Models/                    Session, ChiTietNhap, ChiTietBan
    ├── Utils/                     ThongBao, GridHelper, MaHoa (SHA-256)
    └── Forms/                     FrmDangNhap, FrmMain, FrmLoaiHang, FrmSanPham, FrmNhapKho,
                                   FrmKhachHang, FrmBanHang, FrmLichSuHoaDon, FrmBaoHanh, FrmThongKe
```

---

## 📌 7. QUY TẮC NGHIỆP VỤ CHÍNH

* Tồn kho chỉ thay đổi qua **Nhập kho (+)** và **Bán hàng (−)**; sản phẩm mới có tồn = 0.
* Nhập kho và bán hàng đều chạy trong **SQL Transaction**. Lỗi ở bất kỳ bước nào sẽ Rollback toàn bộ.
* Không bán vượt tồn kho; không bán trùng Serial/IMEI đã bán.
* Tất cả câu lệnh SQL dùng **tham số** (chống SQL Injection); mật khẩu lưu dạng băm SHA-256.
* Không xóa loại hàng đang có sản phẩm, sản phẩm đã có giao dịch, khách hàng đã có hóa đơn.

