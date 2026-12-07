# DÀN Ý SLIDE THUYẾT TRÌNH (khoảng 12–14 slide, 10–12 phút)

> Mỗi slide gồm: **nội dung trên slide** (ngắn, gạch đầu dòng) và *lời nói* (người trình bày đọc).
> Gợi ý: dùng 1 màu chủ đạo (xanh dương), chữ ≥ 20pt, mỗi slide ≤ 6 dòng, chèn ảnh chụp màn hình thật.

---

### Slide 1 – Trang bìa
- Tên trường / khoa, môn **Lập trình .NET**
- Đề tài: **XÂY DỰNG PHẦN MỀM QUẢN LÝ CỬA HÀNG THIẾT BỊ CÔNG NGHỆ**
- GVHD: [ ] – Nhóm: [ ] – Thành viên: [ ]

### Slide 2 – Nội dung trình bày
1. Giới thiệu đề tài
2. Phân tích chức năng (Use Case)
3. Thiết kế cơ sở dữ liệu (ERD)
4. Giao diện và demo
5. Kết luận

### Slide 3 – Giới thiệu đề tài
- Cửa hàng điện thoại, laptop: hàng giá trị cao, cần quản lý **từng máy theo Serial/IMEI**
- Quản lý thủ công dễ sai tồn kho, khó tra bảo hành
- Mục tiêu: tin học hóa nhập kho, bán hàng, bảo hành, thống kê

*Lời nói: "Mỗi chiếc điện thoại có một số IMEI riêng. Khi khách mang máy đến bảo hành, cửa hàng cần biết máy đó mua ngày nào, còn hạn hay không. Phần mềm của nhóm giải quyết bài toán này."*

### Slide 4 – Công nghệ sử dụng
- C# – Windows Forms (.NET 8)
- SQL Server
- ADO.NET: SqlConnection, SqlCommand, SqlTransaction
- Visual Studio 2022, SSMS

### Slide 5 – Tác nhân và phân quyền
| Admin | Nhân viên |
|---|---|
| Tất cả chức năng | Bán hàng, Khách hàng, Tra cứu |

*Chèn ảnh màn hình chính khi đăng nhập bằng nhanvien: các nút quản lý bị mờ.*

### Slide 6 – Biểu đồ Use Case
- Chèn ảnh Use Case (vẽ từ mã PlantUML trong `BaoCao.md`)

*Lời nói: đi lần lượt 9 chức năng; nhấn mạnh "Bán hàng" bao gồm (include) "Nhập Serial" và "Kiểm tra tồn kho".*

### Slide 7 – Thiết kế cơ sở dữ liệu
- Chèn ảnh ERD (8 bảng)
- TaiKhoan, LoaiHang, SanPham, KhachHang, PhieuNhap, ChiTietPhieuNhap, HoaDon, ChiTietHoaDon

*Lời nói: "Điểm đặc biệt: ChiTietHoaDon mỗi dòng là một thiết bị, cột Serial có ràng buộc UNIQUE nên một máy không thể bị bán hai lần, kể cả khi phần mềm có lỗi."*

### Slide 8 – Kiến trúc chương trình
```
Forms (giao diện)  →  DAL (truy vấn SQL)  →  DbHelper  →  SQL Server
                 Models, Utils (dùng chung)
```
- Mọi câu SQL dùng **tham số** (chống SQL Injection)
- try-catch, thông báo lỗi tiếng Việt

### Slide 9 – Nghiệp vụ Bán hàng (điểm nhấn)
- Chọn khách → chọn sản phẩm → nhập Serial/IMEI
- Kiểm tra: Serial trùng trong hóa đơn? Đã bán chưa? Còn hàng không?
- Lưu: **1 Transaction** = HoaDon + ChiTietHoaDon + trừ tồn kho
- Lỗi bất kỳ bước nào → **Rollback**

*Chèn ảnh form Bán hàng. Có thể chèn đoạn code `LuuHoaDon` rút gọn.*

### Slide 10 – Nhập kho và Bảo hành
- Nhập kho: phiếu nhập + chi tiết + cộng tồn trong 1 Transaction
- Bảo hành: **Ngày hết hạn = Ngày mua + Số tháng bảo hành**
- Trạng thái tô màu: xanh = còn hạn, đỏ = hết hạn

### Slide 11 – Thống kê
- Chọn từ ngày – đến ngày → danh sách hóa đơn, tổng doanh thu
- Danh sách sản phẩm tồn dưới 5 để nhập thêm hàng

### Slide 12 – DEMO
(Chuyển sang chạy chương trình theo kịch bản bên dưới)

### Slide 13 – Kết luận
- Đạt: đủ 8 chức năng phần mềm, đúng nghiệp vụ, dữ liệu đồng bộ
- Hạn chế: chưa in hóa đơn, chưa có biểu đồ, chưa quản lý tài khoản trên giao diện
- Hướng phát triển: in hóa đơn, xuất Excel, quét mã vạch

### Slide 14 – Cảm ơn và hỏi đáp

---

## KỊCH BẢN DEMO (5–6 phút)

> Chạy lại `Database/QuanLyCuaHang.sql` trước buổi bảo vệ để dữ liệu sạch.

1. **Đăng nhập sai** (admin / 111) → báo lỗi. Đăng nhập **admin / 123**.
2. **Sản phẩm:** tìm "macbook" → MacBook Air M2 tồn 2. Thêm sản phẩm mới "Loa JBL Flip 6" (Loại: Phụ kiện) → tồn = 0.
3. **Nhập kho:** NCC "Công ty ABC", chọn Loa JBL, SL 3, bấm Thêm → Lưu → quay lại Sản phẩm thấy tồn = 3.
4. **Đăng xuất**, đăng nhập **nhanvien / 123** → các nút quản lý bị mờ.
5. **Bán hàng:** chọn khách "Lê Văn An", chọn MacBook Air M2:
   - Nhập Serial `MBA-M2-0001` → báo **đã bán** (Serial có sẵn trong dữ liệu mẫu).
   - Nhập `MBA-M2-0101`, `MBA-M2-0102` → thêm được 2 dòng.
   - Nhập `MBA-M2-0103` → báo **không đủ hàng** (tồn chỉ có 2).
   - Bấm **Lưu hóa đơn** → thông báo mã hóa đơn.
6. **Lịch sử hóa đơn:** tích "Ngày lập" = hôm nay → thấy hóa đơn vừa lập, bấm vào xem chi tiết 2 Serial.
7. **Bảo hành:**
   - Serial `MBA-M2-0101` → **Còn bảo hành** (xanh).
   - Serial `IMEI356789100000001` → **Hết hạn bảo hành** (đỏ).
   - Theo SĐT `0901234567` → toàn bộ máy khách Lê Văn An đã mua.
8. Đăng nhập lại **admin** → **Thống kê**: từ đầu tháng đến hôm nay → tổng doanh thu; bảng dưới có MacBook Air M2 tồn 0.

## CÂU HỎI THƯỜNG GẶP KHI BẢO VỆ (chuẩn bị trước)

| Câu hỏi | Gợi ý trả lời |
|---|---|
| Vì sao dùng Transaction? | Lưu hóa đơn gồm nhiều lệnh SQL; nếu lỗi giữa chừng mà không Rollback thì có hóa đơn nhưng không trừ kho, hoặc trừ kho mà không có hóa đơn. |
| Làm sao không bán vượt tồn? | Kiểm tra ở giao diện (đếm số máy trong giỏ so với tồn), và trong Transaction dùng `UPDATE ... WHERE SoLuongTon >= 1`, nếu 0 dòng bị ảnh hưởng thì Rollback. Cột SoLuongTon còn có CHECK ≥ 0. |
| Làm sao không bán trùng Serial? | Kiểm tra trong giỏ, kiểm tra trong CSDL, và ràng buộc UNIQUE trên cột Serial. |
| Chống SQL Injection thế nào? | Tất cả truy vấn dùng SqlParameter, không nối chuỗi dữ liệu người dùng. |
| Vì sao ChiTietHoaDon không dùng khóa (MaHD, MaSP)? | Một hóa đơn có thể có 2 máy cùng mẫu, khác Serial, nên mỗi máy là 1 dòng với khóa MaCTHD riêng. |
| Mật khẩu lưu thế nào? | Băm SHA-256, không lưu dạng chữ thường. |
| Vì sao không sửa trực tiếp tồn kho trên form Sản phẩm? | Để tồn kho luôn khớp với lịch sử nhập và bán. |
