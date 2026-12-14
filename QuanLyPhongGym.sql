/* =====================================================
   CSDL: QuanLyPhongGym (SQL Server)
   Nhóm LT.NET - D19QTANM1
   File chạy khởi tạo CSDL, bảng, dữ liệu mẫu và các truy vấn
   hỗ trợ phát triển & kiểm thử cho các phần chức năng.
   ===================================================== */

USE master;
GO

IF DB_ID(N'QuanLyPhongGym') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyPhongGym SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyPhongGym;
END
GO

CREATE DATABASE QuanLyPhongGym;
GO

USE QuanLyPhongGym;
GO

/* ---------- 1. TẠO CÁC BẢNG ---------- */

CREATE TABLE HoiVien (
    MaHV        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    GioiTinh    NVARCHAR(10)  NOT NULL
                CONSTRAINT CK_HoiVien_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    NgaySinh    DATE NULL,
    SoDienThoai VARCHAR(15)   NOT NULL UNIQUE,
    Email       VARCHAR(100)  NULL,
    DiaChi      NVARCHAR(200) NULL,
    NgayDangKy  DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    TrangThai   BIT  NOT NULL DEFAULT 1      -- 1: đang hoạt động, 0: ngừng (xóa mềm)
);

CREATE TABLE GoiTap (
    MaGoi     INT IDENTITY(1,1) PRIMARY KEY,
    TenGoi    NVARCHAR(100) NOT NULL,
    SoNgay    INT NOT NULL CONSTRAINT CK_GoiTap_SoNgay CHECK (SoNgay > 0),
    GiaTien   DECIMAL(12,0) NOT NULL CONSTRAINT CK_GoiTap_GiaTien CHECK (GiaTien >= 0),
    MoTa      NVARCHAR(300) NULL,
    TrangThai BIT NOT NULL DEFAULT 1
);

CREATE TABLE HuanLuyenVien (
    MaHLV       INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15)   NOT NULL UNIQUE,
    ChuyenMon   NVARCHAR(100) NULL,
    TrangThai   BIT NOT NULL DEFAULT 1
);

CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau     VARCHAR(64)   NOT NULL,      -- lưu chuỗi HASH SHA-256
    VaiTro      NVARCHAR(20)  NOT NULL
                CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'QuanLy', N'LeTan')),
    TrangThai   BIT NOT NULL DEFAULT 1
);

CREATE TABLE DangKyGoi (
    MaDK        INT IDENTITY(1,1) PRIMARY KEY,
    MaHV        INT NOT NULL,
    MaGoi       INT NOT NULL,
    MaHLV       INT NULL,                    -- có thể không có HLV riêng
    MaNV        INT NOT NULL,
    NgayBatDau  DATE NOT NULL,
    NgayHetHan  DATE NOT NULL,
    TrangThai   NVARCHAR(20) NOT NULL DEFAULT N'ConHan'
                CONSTRAINT CK_DangKyGoi_TrangThai CHECK (TrangThai IN (N'ConHan', N'HetHan', N'Huy')),
    CONSTRAINT CK_DangKyGoi_Ngay CHECK (NgayHetHan >= NgayBatDau),
    CONSTRAINT FK_DangKyGoi_HoiVien FOREIGN KEY (MaHV)  REFERENCES HoiVien(MaHV),
    CONSTRAINT FK_DangKyGoi_GoiTap  FOREIGN KEY (MaGoi) REFERENCES GoiTap(MaGoi),
    CONSTRAINT FK_DangKyGoi_HLV     FOREIGN KEY (MaHLV) REFERENCES HuanLuyenVien(MaHLV),
    CONSTRAINT FK_DangKyGoi_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE HoaDon (
    MaHD       INT IDENTITY(1,1) PRIMARY KEY,
    MaDK       INT NOT NULL,
    MaNV       INT NOT NULL,
    NgayLap    DATETIME NOT NULL DEFAULT GETDATE(),
    SoTien     DECIMAL(12,0) NOT NULL CONSTRAINT CK_HoaDon_SoTien CHECK (SoTien >= 0),
    HinhThucTT NVARCHAR(30) NOT NULL
               CONSTRAINT CK_HoaDon_HinhThuc CHECK (HinhThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')),
    CONSTRAINT FK_HoaDon_DangKyGoi FOREIGN KEY (MaDK) REFERENCES DangKyGoi(MaDK),
    CONSTRAINT FK_HoaDon_NhanVien  FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE DiemDanh (
    MaDD   INT IDENTITY(1,1) PRIMARY KEY,
    MaHV   INT NOT NULL,
    GioVao DATETIME NOT NULL DEFAULT GETDATE(),
    GioRa  DATETIME NULL,
    CONSTRAINT CK_DiemDanh_Gio CHECK (GioRa IS NULL OR GioRa >= GioVao),
    CONSTRAINT FK_DiemDanh_HoiVien FOREIGN KEY (MaHV) REFERENCES HoiVien(MaHV)
);
GO

/* ---------- 2. DỮ LIỆU MẪU ĐẦY ĐỦ ĐỂ TEST ---------- */
/* Mật khẩu mặc định của các tài khoản nhân viên: 123456 */

INSERT INTO NhanVien (HoTen, TenDangNhap, MatKhau, VaiTro) VALUES
(N'Quản lý phòng gym', 'admin',  CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'QuanLy'),
(N'Lễ tân 1',          'letan1', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'LeTan'),
(N'Lễ tân 2',          'letan2', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'LeTan');

INSERT INTO GoiTap (TenGoi, SoNgay, GiaTien, MoTa) VALUES
(N'Gói 1 tháng',  30,  500000,  N'Tập tự do trong 1 tháng'),
(N'Gói 3 tháng',  90,  1300000, N'Tập tự do trong 3 tháng'),
(N'Gói 6 tháng',  180, 2400000, N'Tập tự do trong 6 tháng'),
(N'Gói 12 tháng', 365, 4500000, N'Tập tự do trong 1 năm');

INSERT INTO HuanLuyenVien (HoTen, SoDienThoai, ChuyenMon) VALUES
(N'Trần Minh Quân', '0900000001', N'Tăng cơ, thể hình'),
(N'Lê Thu Hà',      '0900000002', N'Yoga, giảm cân'),
(N'Phạm Hoàng Nam', '0900000003', N'Cardio, sức bền');

INSERT INTO HoiVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi) VALUES
(N'Nguyễn Văn An',   N'Nam', '2002-05-10', '0911111111', 'an@example.com',    N'Hà Nội'),
(N'Phạm Thị Bình',   N'Nữ',  '2000-08-21', '0922222222', 'binh@example.com',  N'Hà Nội'),
(N'Hoàng Đức Cường', N'Nam', '1999-12-02', '0933333333', NULL,                N'Hà Nội'),
(N'Vũ Minh Tâm',     N'Nữ',  '2001-03-15', '0944444444', 'tam@example.com',   N'Hà Nội'),
(N'Đặng Quốc Bảo',   N'Nam', '1998-09-28', '0955555555', 'bao@example.com',   N'Hà Nội');

INSERT INTO DangKyGoi (MaHV, MaGoi, MaHLV, MaNV, NgayBatDau, NgayHetHan, TrangThai) VALUES
(1, 1, 1,    2, '2026-11-15', '2026-12-15', N'ConHan'),
(2, 2, 2,    2, '2026-10-15', '2027-01-13', N'ConHan'),
(3, 1, NULL, 2, '2026-09-01', '2026-10-01', N'HetHan'),
(4, 4, 3,    3, '2026-06-01', '2027-06-01', N'ConHan'),
(5, 3, NULL, 2, '2026-05-01', '2026-10-28', N'HetHan');

INSERT INTO HoaDon (MaDK, MaNV, NgayLap, SoTien, HinhThucTT) VALUES
(1, 2, '2026-11-15 09:30:00', 500000,  N'Tiền mặt'),
(2, 2, '2026-10-15 14:15:00', 1300000, N'Chuyển khoản'),
(3, 2, '2026-09-01 10:00:00', 500000,  N'Tiền mặt'),
(4, 3, '2026-06-01 16:45:00', 4500000, N'Thẻ'),
(5, 2, '2026-05-01 11:20:00', 2400000, N'Chuyển khoản');

INSERT INTO DiemDanh (MaHV, GioVao, GioRa) VALUES
(1, '2026-12-01 17:30:00', '2026-12-01 19:00:00'),
(2, '2026-12-01 18:00:00', '2026-12-01 19:30:00'),
(4, '2026-12-02 06:30:00', '2026-12-02 08:00:00'),
(1, '2026-12-02 14:15:00', NULL); -- Đang tập chưa check-out
GO

/* ---------- 3. TRUY VẤN KIỂM TRA NHANH ---------- */
SELECT hv.MaHV, hv.HoTen, gt.TenGoi, hlv.HoTen AS TenHLV, dk.NgayBatDau, dk.NgayHetHan, dk.TrangThai
FROM DangKyGoi dk
JOIN HoiVien hv ON hv.MaHV = dk.MaHV
JOIN GoiTap gt ON gt.MaGoi = dk.MaGoi
LEFT JOIN HuanLuyenVien hlv ON hlv.MaHLV = dk.MaHLV;
GO
