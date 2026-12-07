/* =====================================================================
   CƠ SỞ DỮ LIỆU: QUẢN LÝ CỬA HÀNG THIẾT BỊ CÔNG NGHỆ
   Chạy toàn bộ file này trong SQL Server Management Studio (F5).
   Script sẽ XÓA database cũ (nếu có) rồi tạo lại từ đầu kèm dữ liệu mẫu.

   Tài khoản mẫu:   admin    / 123   (Admin)
                    nhanvien / 123   (Nhân viên)
   Mật khẩu được lưu dạng băm SHA-256 (chuỗi hex in hoa).
   ===================================================================== */

USE master;
GO

IF DB_ID(N'QuanLyCuaHangCongNghe') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyCuaHangCongNghe SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHangCongNghe;
END
GO

CREATE DATABASE QuanLyCuaHangCongNghe;
GO

USE QuanLyCuaHangCongNghe;
GO

/* ---------------------------------------------------------------------
   1. TÀI KHOẢN
   --------------------------------------------------------------------- */
CREATE TABLE TaiKhoan
(
    MaTK         INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap  VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau      VARCHAR(64)   NOT NULL,            -- SHA-256 dạng hex
    HoTen        NVARCHAR(100) NOT NULL,
    VaiTro       NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien'))
);
GO

/* ---------------------------------------------------------------------
   2. LOẠI HÀNG
   --------------------------------------------------------------------- */
CREATE TABLE LoaiHang
(
    MaLoai   INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai  NVARCHAR(100) NOT NULL UNIQUE
);
GO

/* ---------------------------------------------------------------------
   3. SẢN PHẨM
   --------------------------------------------------------------------- */
CREATE TABLE SanPham
(
    MaSP          INT IDENTITY(1,1) PRIMARY KEY,
    TenSP         NVARCHAR(200) NOT NULL,
    MaLoai        INT NOT NULL
        CONSTRAINT FK_SanPham_LoaiHang REFERENCES LoaiHang(MaLoai),
    GiaNhap       DECIMAL(18,0) NOT NULL CONSTRAINT CK_SanPham_GiaNhap CHECK (GiaNhap >= 0),
    GiaBan        DECIMAL(18,0) NOT NULL CONSTRAINT CK_SanPham_GiaBan  CHECK (GiaBan  >= 0),
    SoLuongTon    INT NOT NULL DEFAULT 0 CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0),
    BaoHanhThang  INT NOT NULL DEFAULT 12 CONSTRAINT CK_SanPham_BaoHanh CHECK (BaoHanhThang >= 0)
);
GO

/* ---------------------------------------------------------------------
   4. KHÁCH HÀNG
   --------------------------------------------------------------------- */
CREATE TABLE KhachHang
(
    MaKH         INT IDENTITY(1,1) PRIMARY KEY,
    TenKH        NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(15)   NOT NULL UNIQUE,
    DiaChi       NVARCHAR(200) NULL
);
GO

/* ---------------------------------------------------------------------
   5. PHIẾU NHẬP  (nhà cung cấp chỉ lưu dạng tên, không có bảng riêng)
   --------------------------------------------------------------------- */
CREATE TABLE PhieuNhap
(
    MaPN        INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap    DATETIME      NOT NULL DEFAULT GETDATE(),
    NhaCungCap  NVARCHAR(200) NOT NULL,
    MaTK        INT NOT NULL
        CONSTRAINT FK_PhieuNhap_TaiKhoan REFERENCES TaiKhoan(MaTK),
    TongTien    DECIMAL(18,0) NOT NULL DEFAULT 0 CONSTRAINT CK_PhieuNhap_TongTien CHECK (TongTien >= 0)
);
GO

/* ---------------------------------------------------------------------
   6. CHI TIẾT PHIẾU NHẬP
   --------------------------------------------------------------------- */
CREATE TABLE ChiTietPhieuNhap
(
    MaPN     INT NOT NULL
        CONSTRAINT FK_CTPN_PhieuNhap REFERENCES PhieuNhap(MaPN),
    MaSP     INT NOT NULL
        CONSTRAINT FK_CTPN_SanPham REFERENCES SanPham(MaSP),
    SoLuong  INT NOT NULL CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuong > 0),
    GiaNhap  DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTPN_GiaNhap CHECK (GiaNhap >= 0),
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaSP)
);
GO

/* ---------------------------------------------------------------------
   7. HÓA ĐƠN
   --------------------------------------------------------------------- */
CREATE TABLE HoaDon
(
    MaHD      INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap   DATETIME NOT NULL DEFAULT GETDATE(),
    MaKH      INT NOT NULL
        CONSTRAINT FK_HoaDon_KhachHang REFERENCES KhachHang(MaKH),
    MaTK      INT NOT NULL
        CONSTRAINT FK_HoaDon_TaiKhoan REFERENCES TaiKhoan(MaTK),
    TongTien  DECIMAL(18,0) NOT NULL DEFAULT 0 CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0)
);
GO

/* ---------------------------------------------------------------------
   8. CHI TIẾT HÓA ĐƠN
   Mỗi dòng = 1 thiết bị = 1 mã Serial/IMEI.
   Serial là UNIQUE => một thiết bị không thể bị bán 2 lần.
   --------------------------------------------------------------------- */
CREATE TABLE ChiTietHoaDon
(
    MaCTHD  INT IDENTITY(1,1) PRIMARY KEY,
    MaHD    INT NOT NULL
        CONSTRAINT FK_CTHD_HoaDon REFERENCES HoaDon(MaHD),
    MaSP    INT NOT NULL
        CONSTRAINT FK_CTHD_SanPham REFERENCES SanPham(MaSP),
    Serial  VARCHAR(50) NOT NULL CONSTRAINT UQ_CTHD_Serial UNIQUE,
    DonGia  DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTHD_DonGia CHECK (DonGia >= 0)
);
GO

/* =====================================================================
   DỮ LIỆU MẪU
   ===================================================================== */

-- Mật khẩu "123" => SHA-256 = A665A459...7AE3
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro) VALUES
('admin',    'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3', N'Nguyễn Quản Trị', N'Admin'),
('nhanvien', 'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3', N'Trần Bán Hàng',  N'NhanVien');

INSERT INTO LoaiHang (TenLoai) VALUES
(N'Điện thoại'), (N'Laptop'), (N'Máy tính bảng'),
(N'Tai nghe'), (N'Phụ kiện'), (N'Đồng hồ thông minh');

-- Số lượng tồn ban đầu = 0, sẽ được tính lại từ phiếu nhập và hóa đơn ở cuối script
INSERT INTO SanPham (TenSP, MaLoai, GiaNhap, GiaBan, SoLuongTon, BaoHanhThang) VALUES
(N'iPhone 15 128GB',            1, 18000000, 21990000, 0, 12),  -- 1
(N'Samsung Galaxy S24',         1, 16000000, 19990000, 0, 12),  -- 2
(N'Xiaomi Redmi Note 13',       1,  4200000,  5290000, 0, 18),  -- 3
(N'Laptop Dell Inspiron 15',    2, 14500000, 17490000, 0, 12),  -- 4
(N'MacBook Air M2',             2, 22000000, 25990000, 0, 12),  -- 5
(N'Laptop Asus Vivobook 14',    2, 11000000, 13490000, 0, 24),  -- 6
(N'iPad Gen 10 64GB',           3,  8500000, 10490000, 0, 12),  -- 7
(N'Tai nghe AirPods Pro 2',     4,  4800000,  5990000, 0, 12),  -- 8
(N'Tai nghe Sony WH-1000XM5',   4,  6500000,  7990000, 0, 12),  -- 9
(N'Sạc nhanh Anker 65W',        5,   550000,   790000, 0, 18),  -- 10
(N'Chuột Logitech MX Master 3S',5,  1900000,  2490000, 0, 12),  -- 11
(N'Apple Watch SE',             6,  5200000,  6490000, 0, 12);  -- 12

INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi) VALUES
(N'Lê Văn An',      '0901234567', N'12 Lê Lợi, Hà Nội'),
(N'Phạm Thị Bình',  '0912345678', N'45 Trần Phú, Hà Đông'),
(N'Hoàng Minh Cường','0987654321', N'78 Nguyễn Trãi, Thanh Xuân'),
(N'Đỗ Thu Dung',    '0934567890', N'9 Cầu Giấy, Hà Nội'),
(N'Vũ Quốc Em',     '0978123456', N'101 Giải Phóng, Hai Bà Trưng');

-- Phiếu nhập (ngày tính tương đối so với ngày chạy script)
INSERT INTO PhieuNhap (NgayNhap, NhaCungCap, MaTK) VALUES
(DATEADD(MONTH, -26, GETDATE()), N'Công ty FPT Trading', 1),   -- PN 1
(DATEADD(MONTH,  -3, GETDATE()), N'Công ty Digiworld',   1),   -- PN 2
(DATEADD(MONTH,  -1, GETDATE()), N'Công ty Synnex FPT',  1);   -- PN 3

INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, GiaNhap) VALUES
(1, 1, 10, 18000000), (1, 3, 8, 4200000), (1, 8, 5, 4800000),
(2, 2, 6, 16000000), (2, 4, 5, 14500000), (2, 5, 3, 22000000), (2, 6, 4, 11000000), (2, 7, 4, 8500000),
(3, 9, 3, 6500000), (3, 10, 15, 550000), (3, 11, 6, 1900000), (3, 12, 2, 5200000);

-- Hóa đơn (HĐ 1 đã quá 2 năm => dùng để minh họa "Hết hạn bảo hành")
INSERT INTO HoaDon (NgayLap, MaKH, MaTK) VALUES
(DATEADD(MONTH, -25, GETDATE()), 1, 2),   -- HD 1
(DATEADD(MONTH,  -2, GETDATE()), 2, 2),   -- HD 2
(DATEADD(DAY,  -20, GETDATE()), 3, 1),    -- HD 3
(DATEADD(DAY,   -5, GETDATE()), 1, 2),    -- HD 4
(GETDATE(),                     4, 2);    -- HD 5

INSERT INTO ChiTietHoaDon (MaHD, MaSP, Serial, DonGia) VALUES
(1, 1,  'IMEI356789100000001', 21990000),
(1, 8,  'AIRPODS-SN0001',       5990000),
(2, 4,  'DELL-SN-0001',        17490000),
(2, 10, 'ANKER-0001',            790000),
(3, 2,  'IMEI352222000000001', 19990000),
(3, 8,  'AIRPODS-SN0002',       5990000),
(4, 5,  'MBA-M2-0001',         25990000),
(5, 3,  'IMEI861111000000001',  5290000),
(5, 3,  'IMEI861111000000002',  5290000),
(5, 11, 'LOGI-MX-0001',         2490000);

-- Tính tổng tiền phiếu nhập và hóa đơn từ chi tiết
UPDATE pn SET TongTien = ISNULL((SELECT SUM(ct.SoLuong * ct.GiaNhap)
                                 FROM ChiTietPhieuNhap ct WHERE ct.MaPN = pn.MaPN), 0)
FROM PhieuNhap pn;

UPDATE hd SET TongTien = ISNULL((SELECT SUM(ct.DonGia)
                                 FROM ChiTietHoaDon ct WHERE ct.MaHD = hd.MaHD), 0)
FROM HoaDon hd;

-- Tồn kho = Tổng nhập - Tổng bán (để dữ liệu mẫu nhất quán)
UPDATE sp SET SoLuongTon =
      ISNULL((SELECT SUM(SoLuong) FROM ChiTietPhieuNhap WHERE MaSP = sp.MaSP), 0)
    - ISNULL((SELECT COUNT(*)     FROM ChiTietHoaDon    WHERE MaSP = sp.MaSP), 0)
FROM SanPham sp;
GO

-- Kiểm tra nhanh
SELECT MaSP, TenSP, SoLuongTon FROM SanPham;
GO
