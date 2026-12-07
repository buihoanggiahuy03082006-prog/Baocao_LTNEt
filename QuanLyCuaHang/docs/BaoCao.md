# NỘI DUNG BÁO CÁO BÀI TẬP LỚN
## Đề tài: Xây dựng phần mềm quản lý cửa hàng thiết bị công nghệ

> Tài liệu này là dàn ý và nội dung để chép sang Word. Các mục trong [ngoặc vuông] là chỗ nhóm tự điền
> (tên thành viên, ảnh chụp màn hình...). Ảnh giao diện: chạy chương trình, bấm `Alt + PrtScn` từng form rồi dán vào Word.

---

## CHƯƠNG 1. TỔNG QUAN ĐỀ TÀI

### 1.1. Lý do chọn đề tài
Các cửa hàng bán điện thoại, laptop, phụ kiện có nhiều mặt hàng giá trị cao, mỗi thiết bị cần được quản lý
theo mã Serial/IMEI để bảo hành. Quản lý bằng sổ sách hoặc Excel dễ sai lệch tồn kho, khó tra cứu
thiết bị đã bán và thời hạn bảo hành. Vì vậy nhóm xây dựng phần mềm quản lý cơ bản để tin học hóa các nghiệp vụ:
nhập hàng, bán hàng, quản lý khách hàng, tra cứu bảo hành và thống kê doanh thu.

### 1.2. Mục tiêu
- Quản lý danh mục loại hàng và sản phẩm.
- Lập phiếu nhập kho, tự động cập nhật tồn kho.
- Bán hàng, lập hóa đơn theo từng Serial/IMEI, không cho bán vượt tồn và bán trùng thiết bị.
- Tra cứu lịch sử hóa đơn, tra cứu bảo hành.
- Thống kê doanh thu theo khoảng thời gian và cảnh báo sản phẩm sắp hết hàng.
- Phân quyền Admin và Nhân viên.

### 1.3. Phạm vi
Phần mềm chạy trên một cửa hàng (một kho), dùng trên máy tính Windows. Không bao gồm: thanh toán trực tuyến,
quét mã vạch, quản lý nhà cung cấp riêng, nhiều chi nhánh, nhân sự và chấm công, xuất Excel/PDF.

### 1.4. Công nghệ sử dụng
| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (.NET 8) |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Truy cập dữ liệu | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`) |
| Công cụ | Visual Studio 2022, SQL Server Management Studio |

---

## CHƯƠNG 2. PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

### 2.1. Tác nhân (Actor)
| Tác nhân | Mô tả | Quyền |
|---|---|---|
| Admin (Quản trị viên) | Chủ cửa hàng hoặc quản lý | Tất cả chức năng |
| Nhân viên | Nhân viên bán hàng | Bán hàng, Khách hàng, Tra cứu (lịch sử hóa đơn, bảo hành) |

Quan hệ: Admin **kế thừa** (generalization) Nhân viên, tức là Admin làm được mọi việc của Nhân viên và thêm các chức năng quản lý.

### 2.2. Danh sách chức năng (Use Case)
| STT | Use Case | Admin | Nhân viên |
|---|---|:-:|:-:|
| UC01 | Đăng nhập / Đăng xuất | ✔ | ✔ |
| UC02 | Quản lý loại hàng (thêm, sửa, xóa, tìm) | ✔ | |
| UC03 | Quản lý sản phẩm (thêm, sửa, xóa, tìm theo tên) | ✔ | |
| UC04 | Nhập kho (lập phiếu nhập) | ✔ | |
| UC05 | Quản lý khách hàng (thêm, sửa, xóa, tìm theo SĐT) | ✔ | ✔ |
| UC06 | Bán hàng, lập hóa đơn | ✔ | ✔ |
| UC07 | Tra cứu lịch sử hóa đơn | ✔ | ✔ |
| UC08 | Tra cứu bảo hành | ✔ | ✔ |
| UC09 | Thống kê doanh thu và tồn kho | ✔ | |

### 2.3. Biểu đồ Use Case tổng quát

**Cách vẽ nhanh bằng PlantUML:** vào https://www.plantuml.com/plantuml, dán đoạn mã dưới, bấm Submit,
tải ảnh PNG về rồi chèn vào Word.

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
actor "Nhân viên" as NV
actor "Admin" as AD
AD -|> NV

rectangle "Phần mềm quản lý cửa hàng thiết bị công nghệ" {
  usecase "Đăng nhập" as UC01
  usecase "Quản lý khách hàng" as UC05
  usecase "Bán hàng - Lập hóa đơn" as UC06
  usecase "Nhập Serial/IMEI" as UC06a
  usecase "Kiểm tra tồn kho" as UC06b
  usecase "Tra cứu lịch sử hóa đơn" as UC07
  usecase "Tra cứu bảo hành" as UC08
  usecase "Quản lý loại hàng" as UC02
  usecase "Quản lý sản phẩm" as UC03
  usecase "Nhập kho" as UC04
  usecase "Thống kê doanh thu, tồn kho" as UC09
}

NV --> UC01
NV --> UC05
NV --> UC06
NV --> UC07
NV --> UC08
AD --> UC02
AD --> UC03
AD --> UC04
AD --> UC09
UC06 ..> UC06a : <<include>>
UC06 ..> UC06b : <<include>>
@enduml
```

**Nếu vẽ bằng draw.io (app.diagrams.net):** chọn thư viện *UML*, kéo 2 hình người (Actor) đặt tên Admin và Nhân viên,
vẽ 1 hình chữ nhật làm ranh giới hệ thống, bên trong đặt các hình elip (Use Case) theo bảng 2.2.
Nối Actor với Use Case bằng đường liền; nối Admin → Nhân viên bằng mũi tên tam giác rỗng (kế thừa);
"Bán hàng" nối tới "Nhập Serial/IMEI" và "Kiểm tra tồn kho" bằng mũi tên nét đứt ghi `<<include>>`.

### 2.4. Đặc tả một số Use Case chính

**UC06 – Bán hàng, lập hóa đơn**
| Mục | Nội dung |
|---|---|
| Tác nhân | Nhân viên, Admin |
| Tiền điều kiện | Đã đăng nhập; khách hàng đã có trong hệ thống |
| Luồng chính | 1. Chọn khách hàng (hoặc bấm "KH mới" để thêm). 2. Chọn sản phẩm. 3. Nhập Serial/IMEI, bấm "Thêm vào hóa đơn" (hoặc Enter). 4. Hệ thống kiểm tra Serial không trùng trong hóa đơn, chưa từng bán, tồn kho còn đủ. 5. Thêm 1 dòng (1 thiết bị), tự tính thành tiền và tổng tiền. 6. Lặp bước 2–5 cho các thiết bị khác. 7. Bấm "Lưu hóa đơn", xác nhận. 8. Hệ thống lưu hóa đơn, chi tiết và trừ tồn kho trong một Transaction, thông báo mã hóa đơn. |
| Luồng ngoại lệ | Serial trống / trùng / đã bán: báo lỗi, không thêm. Hết hàng: báo "Không đủ hàng". Lỗi khi lưu: Rollback, dữ liệu không thay đổi. |
| Hậu điều kiện | Có hóa đơn mới; tồn kho giảm đúng số thiết bị đã bán; Serial được lưu để tra cứu bảo hành |

**UC04 – Nhập kho**
| Mục | Nội dung |
|---|---|
| Tác nhân | Admin |
| Luồng chính | 1. Nhập tên nhà cung cấp. 2. Chọn sản phẩm, nhập số lượng, giá nhập (tự gợi ý giá nhập cũ). 3. Bấm "Thêm vào phiếu" (chọn lại sản phẩm đã có thì cộng dồn). 4. Bấm "Lưu phiếu nhập". 5. Hệ thống lưu phiếu, chi tiết, cộng tồn kho và cập nhật giá nhập trong một Transaction. |
| Ngoại lệ | Thiếu nhà cung cấp, phiếu rỗng, số lượng/giá ≤ 0: báo lỗi. Lỗi khi lưu: Rollback. |

**UC08 – Tra cứu bảo hành**
| Mục | Nội dung |
|---|---|
| Tác nhân | Nhân viên, Admin |
| Luồng chính | 1. Nhập Serial/IMEI hoặc SĐT khách hàng, chọn kiểu tra cứu. 2. Bấm "Tra cứu". 3. Hệ thống hiển thị thiết bị, khách hàng, ngày mua, số tháng bảo hành, **ngày hết hạn = ngày mua + số tháng bảo hành**, trạng thái (xanh: còn bảo hành, đỏ: hết hạn). |

### 2.5. Thiết kế cơ sở dữ liệu

#### 2.5.1. Sơ đồ quan hệ (ERD)

**Cách vẽ:** vào https://mermaid.live, dán đoạn mã dưới, tải ảnh PNG/SVG.
Hoặc trong SSMS: chuột phải *Database Diagrams* → *New Database Diagram* → chọn cả 8 bảng (SSMS tự vẽ các khóa ngoại).

```mermaid
erDiagram
    TaiKhoan ||--o{ PhieuNhap : "lập"
    TaiKhoan ||--o{ HoaDon : "lập"
    LoaiHang ||--o{ SanPham : "gồm"
    SanPham ||--o{ ChiTietPhieuNhap : "được nhập"
    PhieuNhap ||--|{ ChiTietPhieuNhap : "có"
    KhachHang ||--o{ HoaDon : "mua"
    HoaDon ||--|{ ChiTietHoaDon : "có"
    SanPham ||--o{ ChiTietHoaDon : "được bán"

    TaiKhoan {
        int MaTK PK
        varchar TenDangNhap UK
        varchar MatKhau
        nvarchar HoTen
        nvarchar VaiTro
    }
    LoaiHang {
        int MaLoai PK
        nvarchar TenLoai UK
    }
    SanPham {
        int MaSP PK
        nvarchar TenSP
        int MaLoai FK
        decimal GiaNhap
        decimal GiaBan
        int SoLuongTon
        int BaoHanhThang
    }
    KhachHang {
        int MaKH PK
        nvarchar TenKH
        varchar SoDienThoai UK
        nvarchar DiaChi
    }
    PhieuNhap {
        int MaPN PK
        datetime NgayNhap
        nvarchar NhaCungCap
        int MaTK FK
        decimal TongTien
    }
    ChiTietPhieuNhap {
        int MaPN PK,FK
        int MaSP PK,FK
        int SoLuong
        decimal GiaNhap
    }
    HoaDon {
        int MaHD PK
        datetime NgayLap
        int MaKH FK
        int MaTK FK
        decimal TongTien
    }
    ChiTietHoaDon {
        int MaCTHD PK
        int MaHD FK
        int MaSP FK
        varchar Serial UK
        decimal DonGia
    }
```

#### 2.5.2. Mô tả các bảng

**Bảng TaiKhoan** – tài khoản đăng nhập
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaTK | INT IDENTITY | PK | Mã tài khoản |
| TenDangNhap | VARCHAR(50) | NOT NULL, UNIQUE | Tên đăng nhập |
| MatKhau | VARCHAR(64) | NOT NULL | Mật khẩu đã băm SHA-256 |
| HoTen | NVARCHAR(100) | NOT NULL | Họ tên |
| VaiTro | NVARCHAR(20) | CHECK IN ('Admin','NhanVien') | Quyền |

**Bảng LoaiHang** – loại hàng
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaLoai | INT IDENTITY | PK | Mã loại |
| TenLoai | NVARCHAR(100) | NOT NULL, UNIQUE | Tên loại (Điện thoại, Laptop...) |

**Bảng SanPham** – sản phẩm
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaSP | INT IDENTITY | PK | Mã sản phẩm |
| TenSP | NVARCHAR(200) | NOT NULL | Tên sản phẩm |
| MaLoai | INT | FK → LoaiHang | Loại hàng |
| GiaNhap | DECIMAL(18,0) | CHECK ≥ 0 | Giá nhập gần nhất |
| GiaBan | DECIMAL(18,0) | CHECK ≥ 0 | Giá bán |
| SoLuongTon | INT | CHECK ≥ 0, mặc định 0 | Số lượng tồn |
| BaoHanhThang | INT | CHECK ≥ 0 | Số tháng bảo hành |

**Bảng KhachHang** – khách hàng
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaKH | INT IDENTITY | PK | Mã khách hàng |
| TenKH | NVARCHAR(100) | NOT NULL | Họ tên |
| SoDienThoai | VARCHAR(15) | NOT NULL, UNIQUE | Số điện thoại (dùng để tìm kiếm, tra cứu bảo hành) |
| DiaChi | NVARCHAR(200) | NULL | Địa chỉ |

**Bảng PhieuNhap** – phiếu nhập kho
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaPN | INT IDENTITY | PK | Mã phiếu nhập |
| NgayNhap | DATETIME | mặc định GETDATE() | Ngày nhập |
| NhaCungCap | NVARCHAR(200) | NOT NULL | Tên nhà cung cấp (nhập trực tiếp) |
| MaTK | INT | FK → TaiKhoan | Người lập phiếu |
| TongTien | DECIMAL(18,0) | CHECK ≥ 0 | Tổng tiền phiếu |

**Bảng ChiTietPhieuNhap** – chi tiết phiếu nhập
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaPN | INT | PK, FK → PhieuNhap | Mã phiếu |
| MaSP | INT | PK, FK → SanPham | Mã sản phẩm |
| SoLuong | INT | CHECK > 0 | Số lượng nhập |
| GiaNhap | DECIMAL(18,0) | CHECK ≥ 0 | Giá nhập |

**Bảng HoaDon** – hóa đơn bán
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaHD | INT IDENTITY | PK | Mã hóa đơn |
| NgayLap | DATETIME | mặc định GETDATE() | Ngày lập (= ngày mua, dùng tính bảo hành) |
| MaKH | INT | FK → KhachHang | Khách hàng |
| MaTK | INT | FK → TaiKhoan | Nhân viên lập |
| TongTien | DECIMAL(18,0) | CHECK ≥ 0 | Tổng tiền |

**Bảng ChiTietHoaDon** – chi tiết hóa đơn (mỗi dòng = 1 thiết bị)
| Cột | Kiểu | Ràng buộc | Ý nghĩa |
|---|---|---|---|
| MaCTHD | INT IDENTITY | PK | Mã dòng chi tiết |
| MaHD | INT | FK → HoaDon | Hóa đơn |
| MaSP | INT | FK → SanPham | Sản phẩm |
| Serial | VARCHAR(50) | NOT NULL, **UNIQUE** | Mã Serial/IMEI, không trùng với thiết bị đã bán |
| DonGia | DECIMAL(18,0) | CHECK ≥ 0 | Giá bán (thành tiền = đơn giá × 1) |

**Giải thích thiết kế:**
- ChiTietHoaDon dùng khóa chính riêng `MaCTHD`, không dùng (MaHD, MaSP), vì một hóa đơn có thể bán nhiều máy cùng loại, mỗi máy một Serial khác nhau.
- `UNIQUE(Serial)` đảm bảo ở mức CSDL rằng một thiết bị không thể bị bán hai lần.
- Không có bảng nhà cung cấp: theo yêu cầu, tên nhà cung cấp nhập trực tiếp vào phiếu nhập.
- Tồn kho lưu trong `SanPham.SoLuongTon`, được cập nhật trong Transaction khi nhập/bán.

### 2.6. Kiến trúc chương trình
Chương trình chia thành 4 nhóm thư mục:
- **Forms** (giao diện): nhận dữ liệu nhập, kiểm tra hợp lệ, gọi DAL, hiển thị kết quả.
- **DAL** (Data Access Layer): chứa toàn bộ câu lệnh SQL. `DbHelper` cung cấp hàm dùng chung, mỗi bảng/nghiệp vụ có một lớp DAL riêng.
- **Models**: lớp dữ liệu đơn giản (`Session` lưu người đăng nhập, `ChiTietNhap`, `ChiTietBan`).
- **Utils**: hàm tiện ích (thông báo, định dạng lưới, băm mật khẩu).

Luồng xử lý: `Form` → kiểm tra dữ liệu → `XxxDAL` → `DbHelper` / `SqlTransaction` → SQL Server.

---

## CHƯƠNG 3. CÀI ĐẶT CHƯƠNG TRÌNH

### 3.1. Kỹ thuật chính
**a) Truy vấn có tham số (chống SQL Injection)** – ví dụ đăng nhập (`DAL/TaiKhoanDAL.cs`):
```csharp
string sql = @"SELECT MaTK, TenDangNhap, HoTen, VaiTro FROM TaiKhoan
               WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
DataTable dt = DbHelper.ExecuteQuery(sql,
    new SqlParameter("@TenDangNhap", tenDangNhap),
    new SqlParameter("@MatKhau", MaHoa.Sha256(matKhau)));
```

**b) Transaction khi lưu hóa đơn** (`DAL/HoaDonDAL.cs` – hàm `LuuHoaDon`):
1. `BeginTransaction()`
2. INSERT HoaDon, lấy mã bằng `SCOPE_IDENTITY()`
3. Với từng thiết bị: kiểm tra Serial chưa bán → `UPDATE SanPham SET SoLuongTon = SoLuongTon - 1 WHERE MaSP = @MaSP AND SoLuongTon >= 1` (không đủ hàng thì 0 dòng bị ảnh hưởng, ném lỗi) → INSERT ChiTietHoaDon
4. Tất cả thành công thì `Commit()`, có lỗi thì `Rollback()` để không có hóa đơn "treo" và tồn kho không bị trừ sai.

**c) Transaction khi nhập kho** (`DAL/PhieuNhapDAL.cs` – hàm `LuuPhieuNhap`): INSERT PhieuNhap → INSERT ChiTietPhieuNhap → `UPDATE SanPham SET SoLuongTon = SoLuongTon + @SoLuong`, cùng Commit/Rollback.

**d) Phân quyền** (`Forms/FrmMain.cs`): sau khi đăng nhập, `Session.VaiTro` được lưu lại. Với Nhân viên, các nút Loại hàng, Sản phẩm, Nhập kho, Thống kê bị vô hiệu hóa; hàm `MoForm` kiểm tra quyền thêm một lần nữa.

**e) Tính hạn bảo hành** (`HoaDonDAL.TraCuuBaoHanh`):
```sql
DATEADD(MONTH, sp.BaoHanhThang, hd.NgayLap) AS NgayHetHan,
CASE WHEN CAST(DATEADD(MONTH, sp.BaoHanhThang, hd.NgayLap) AS DATE) >= CAST(GETDATE() AS DATE)
     THEN N'Còn bảo hành' ELSE N'Hết hạn bảo hành' END AS TrangThai
```

**f) Kiểm tra dữ liệu đầu vào:** không để trống trường bắt buộc; SĐT đúng định dạng `^0\d{9,10}$` và không trùng;
tên loại hàng không trùng; giá bán > 0; số lượng nhập > 0 (NumericUpDown không cho nhập số âm);
CSDL có thêm các ràng buộc CHECK ≥ 0 để chặn dữ liệu âm.

### 3.2. Giao diện chương trình
(Chèn ảnh chụp từng form, mỗi ảnh có 1–2 câu mô tả)
| Hình | Form | Mô tả |
|---|---|---|
| 3.1 | Đăng nhập | Nhập tài khoản và mật khẩu; Enter để đăng nhập |
| 3.2 | Màn hình chính | 3 nhóm nút: Quản lý (Admin), Bán hàng, Tra cứu; hiển thị người dùng và quyền |
| 3.3 | Loại hàng | Thông tin + Thêm/Sửa/Xóa/Làm mới/Tìm kiếm + DataGridView |
| 3.4 | Sản phẩm | Mã, tên, loại, giá nhập, giá bán, tồn kho (chỉ xem), bảo hành; tìm theo tên |
| 3.5 | Nhập kho | Nhà cung cấp, chọn sản phẩm, số lượng, giá nhập; danh sách phiếu đã lưu |
| 3.6 | Khách hàng | Thông tin khách hàng; tìm theo số điện thoại |
| 3.7 | Bán hàng | Chọn khách, chọn sản phẩm, nhập Serial/IMEI, giỏ hàng, tổng tiền, lưu hóa đơn |
| 3.8 | Lịch sử hóa đơn | Tìm theo mã hoặc ngày; chọn hóa đơn để xem chi tiết |
| 3.9 | Tra cứu bảo hành | Theo Serial/IMEI hoặc SĐT; trạng thái tô màu xanh/đỏ |
| 3.10 | Thống kê | Doanh thu theo khoảng ngày; sản phẩm tồn dưới 5 |

### 3.3. Kiểm thử
| STT | Trường hợp | Kết quả mong đợi |
|---|---|---|
| 1 | Đăng nhập sai mật khẩu | Báo "Sai tài khoản hoặc mật khẩu" |
| 2 | Đăng nhập `nhanvien` | Các nút Loại hàng, Sản phẩm, Nhập kho, Thống kê bị mờ |
| 3 | Thêm khách hàng trùng SĐT | Báo SĐT đã được dùng |
| 4 | Xóa sản phẩm đã bán | Báo không thể xóa |
| 5 | Nhập kho 3 "Laptop Asus" | Tồn kho tăng 3, phiếu nhập xuất hiện trong danh sách |
| 6 | Bán "MacBook Air M2" vượt tồn (tồn 2, thêm máy thứ 3) | Báo "Không đủ hàng" |
| 7 | Bán với Serial `MBA-M2-0001` (đã bán) | Báo Serial đã được bán |
| 8 | Nhập cùng 1 Serial 2 lần trong 1 hóa đơn | Báo trùng trong hóa đơn |
| 9 | Lưu hóa đơn hợp lệ | Thông báo mã HĐ, tồn kho giảm, tra được trong Lịch sử và Bảo hành |
| 10 | Tra bảo hành `IMEI356789100000001` | Trạng thái "Hết hạn bảo hành" (mua cách đây hơn 2 năm) |
| 11 | Thống kê từ đầu tháng đến hôm nay | Danh sách hóa đơn và tổng doanh thu đúng |

---

## CHƯƠNG 4. KẾT LUẬN

### 4.1. Kết quả đạt được
- Hoàn thành 8 chức năng phần mềm theo yêu cầu, kết nối SQL Server bằng ADO.NET.
- Đảm bảo đúng nghiệp vụ: tồn kho đồng bộ qua Transaction, quản lý thiết bị theo Serial/IMEI, tính hạn bảo hành tự động.
- Truy vấn có tham số, xử lý lỗi bằng try-catch, kiểm tra dữ liệu đầu vào.

### 4.2. Hạn chế
- Chưa có chức năng quản lý tài khoản trên giao diện.
- Chưa in hóa đơn, chưa xuất báo cáo ra Excel/PDF.
- Thống kê ở mức danh sách và tổng tiền, chưa có biểu đồ.
- Số tháng bảo hành lấy theo sản phẩm hiện tại; nếu sửa số tháng bảo hành của sản phẩm thì hạn bảo hành của máy đã bán cũng thay đổi theo.

### 4.3. Hướng phát triển
- In hóa đơn, xuất Excel, biểu đồ doanh thu.
- Quản lý tài khoản, đổi mật khẩu.
- Quét mã vạch / IMEI, quản lý nhà cung cấp, nhiều chi nhánh.
