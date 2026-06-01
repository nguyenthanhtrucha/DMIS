
--drop database if exists
USE master;
GO

IF DB_ID('DMIS_database') IS NOT NULL
BEGIN
    ALTER DATABASE DMIS_database
    SET SINGLE_USER
    WITH ROLLBACK IMMEDIATE;

    DROP DATABASE DMIS_database;
END
GO

--create database
CREATE DATABASE DMIS_database;
GO

USE DMIS_database;
GO

--create tables
/* =========================================================
   XÓA TABLE NẾU ĐÃ TỒN TẠI
========================================================= */

DROP TABLE IF EXISTS THANHTOAN;
DROP TABLE IF EXISTS HOADON;
DROP TABLE IF EXISTS TAMVANG;
DROP TABLE IF EXISTS DONTRAPHONG;
DROP TABLE IF EXISTS LUUTRU;
DROP TABLE IF EXISTS SUCO;
DROP TABLE IF EXISTS HOPDONG;
DROP TABLE IF EXISTS DONDANGKY;
DROP TABLE IF EXISTS SINHVIEN;
DROP TABLE IF EXISTS PHONG;
DROP TABLE IF EXISTS KHUVUC;
DROP TABLE IF EXISTS DOITUONGUUTIEN;
DROP TABLE IF EXISTS TAIKHOAN;

GO

/* =========================================================
   TAIKHOAN
========================================================= */

CREATE TABLE TAIKHOAN
(
    MaTK VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro VARCHAR(20) NOT NULL CHECK (VaiTro IN ('ADMIN', 'STUDENT')),

    CreatedAt DATETIME DEFAULT GETDATE()
);

GO

/* =========================================================
   DOI TUONG UU TIEN
========================================================= */

CREATE TABLE DOITUONGUUTIEN
(
    MaLoaiUT VARCHAR(20) PRIMARY KEY,

    TenLoaiUT NVARCHAR(100) NOT NULL,

    DiemUT FLOAT NOT NULL DEFAULT 0
);

GO

/* =========================================================
   KHU VUC
========================================================= */

CREATE TABLE KHUVUC
(
    MaKV VARCHAR(10) PRIMARY KEY,
    TenKV NVARCHAR(50) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ'))
);

GO

/* =========================================================
   PHONG
========================================================= */
CREATE TABLE PHONG
(
    MaPHG VARCHAR(20) PRIMARY KEY,
    MaKV VARCHAR(10) NOT NULL,

    SucChua INT NOT NULL DEFAULT 4
        CHECK (SucChua > 0),

    SoLuongHienTai INT NOT NULL DEFAULT 0,

    GiaPhong DECIMAL(18,0) NOT NULL DEFAULT 600000
        CHECK (GiaPhong > 0),

    TrangThaiPHG NVARCHAR(20)
    NOT NULL
    DEFAULT N'Còn trống'
    CHECK (
        TrangThaiPHG IN
        (
            N'Còn trống',
            N'Đã đầy',
            N'Bảo trì'
        )
    ),

    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT CK_PHONG_SOLUONG
    CHECK (SoLuongHienTai >= 0 AND SoLuongHienTai <= SucChua),

    CONSTRAINT CK_PHONG_TRANGTHAI_SOLUONG
    CHECK (
        (TrangThaiPHG = N'Còn trống' AND SoLuongHienTai < SucChua)
        OR
        (TrangThaiPHG = N'Đã đầy' AND SoLuongHienTai = SucChua)
        OR
        (TrangThaiPHG = N'Bảo trì' AND SoLuongHienTai = 0)
    ),

    FOREIGN KEY (MaKV) REFERENCES KHUVUC(MaKV)
);
GO

/* =========================================================
   SINHVIEN
========================================================= */

CREATE TABLE SINHVIEN
(
    MSSV VARCHAR(20) PRIMARY KEY,

    HoLot NVARCHAR(50) NOT NULL,

    Ten NVARCHAR(50) NOT NULL,

    GioiTinh NVARCHAR(10) NOT NULL
        CHECK (GioiTinh IN (N'Nam', N'Nữ')),

    NamSinh INT NOT NULL
        CHECK (NamSinh >= 1990),

    EmailEdu VARCHAR(100) UNIQUE
        CHECK (EmailEdu LIKE '%@ou.edu.vn'),

    DiaChi_ChiTiet NVARCHAR(300) NULL,
    DiaChi_Tinh NVARCHAR(100) NULL,

    SDT VARCHAR(15)
        CHECK (
            SDT IS NULL
            OR
            (
                LEN(SDT) = 10
                AND SDT LIKE '0%'
                AND SDT NOT LIKE '%[^0-9]%'
            )
        ),

    TrangThai NVARCHAR(20)
    NOT NULL
    DEFAULT N'Đang ở'
        CHECK (TrangThai IN (N'Đang ở', N'Tạm vắng', N'Đã rời')),

    NgaySinh DATE NULL,

    MaTK VARCHAR(50) UNIQUE,

    MaPHG VARCHAR(20),

    MaLoaiUT VARCHAR(20) NOT NULL DEFAULT 'NORMAL',

    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT CK_SINHVIEN_NAMSINH_NGAYSINH
    CHECK (
        NgaySinh IS NULL
        OR YEAR(NgaySinh) = NamSinh
    ),

    CONSTRAINT CK_SINHVIEN_TRANGTHAI_PHONG
    CHECK (
        (TrangThai IN (N'Đang ở', N'Tạm vắng') AND MaPHG IS NOT NULL)
        OR
        (TrangThai = N'Đã rời')
    ),

    FOREIGN KEY (MaTK) REFERENCES TAIKHOAN(MaTK),

    FOREIGN KEY (MaPHG) REFERENCES PHONG(MaPHG),

    FOREIGN KEY (MaLoaiUT) REFERENCES DOITUONGUUTIEN(MaLoaiUT)
);
GO



/* =========================================================
   DON DANG KY
========================================================= */
CREATE TABLE DONDANGKY
(
    MaDK VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    NgayDK DATE DEFAULT GETDATE(),

    DiemUT FLOAT DEFAULT 0 CHECK (DiemUT >= 0),

    MinhChung NVARCHAR(500) NULL,

    TrangThaiDK NVARCHAR(20)
    DEFAULT N'Chờ duyệt'
    CHECK (
        TrangThaiDK IN
        (
            N'Chờ duyệt',
            N'Đã duyệt',
            N'Từ chối'
        )
    ),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV) REFERENCES SINHVIEN(MSSV)
);

GO

/* =========================================================
   HOP DONG
========================================================= */
CREATE TABLE HOPDONG
(
    MaHD VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    MaPHG VARCHAR(20) NOT NULL,

    NgayBD DATE NOT NULL,

    NgayKT DATE NOT NULL,
    CONSTRAINT CK_HOPDONG_NGAY CHECK (NgayKT > NgayBD),

    MucPhi DECIMAL(12,2) NOT NULL DEFAULT 500000
        CHECK (MucPhi > 0),

    DieuKhoan NVARCHAR(MAX),

    TrangThaiHD NVARCHAR(20)
    DEFAULT N'Còn hiệu lực'
    CHECK (
        TrangThaiHD IN
        (
            N'Còn hiệu lực',
            N'Hết hạn',
            N'Đã chấm dứt'
        )
    ),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV) REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaPHG) REFERENCES PHONG(MaPHG),

    CONSTRAINT UQ_HOPDONG_MSSV UNIQUE (MSSV)
);
GO
/* =========================================================
   LUU TRU
========================================================= */

CREATE TABLE LUUTRU
(
    MaLT VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    MaPHG VARCHAR(20) NOT NULL,

    NgayVao DATE NOT NULL,

    NgayRoi DATE,
    CONSTRAINT CK_LUUTRU_NGAY CHECK (NgayRoi IS NULL OR NgayRoi >= NgayVao),

    TrangThai NVARCHAR(20)
    DEFAULT N'Đang ở'
    CHECK (
        TrangThai IN
        (
            N'Đang ở',
            N'Tạm vắng',
            N'Đã rời'
        )
    ),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaPHG)
        REFERENCES PHONG(MaPHG)
);

GO

/* =========================================================
   TAM VANG
========================================================= */

CREATE TABLE TAMVANG
(
    MaDonTV VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    LyDo NVARCHAR(500) NOT NULL,

    NgayBD DATE NOT NULL,

    NgayKT DATE NOT NULL,

    TrangThai NVARCHAR(20)
    DEFAULT N'Chờ duyệt'
    CHECK (
        TrangThai IN
        (
            N'Chờ duyệt',
            N'Đã duyệt',
            N'Từ chối'
        )
    ),

    CONSTRAINT CK_TAMVANG_NGAY CHECK (NgayKT >= NgayBD),
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV) REFERENCES SINHVIEN(MSSV)
);

GO
/* =========================================================
   DON TRA PHONG
========================================================= */
CREATE TABLE DONTRAPHONG
(
    MaTraPHG VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    NgayTraPHG DATE NOT NULL DEFAULT GETDATE(),

    DieuKienHpD NVARCHAR(500),

    KQTraPHG NVARCHAR(20)
    DEFAULT N'Chờ duyệt'
    CHECK (
        KQTraPHG IN
        (
            N'Chờ duyệt',
            N'Đã duyệt',
            N'Từ chối'
        )
    ),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV)
);

GO
/* =========================================================
   SU CO
========================================================= */
CREATE TABLE SUCO
(
    MaSC VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    MaPHG VARCHAR(20) NOT NULL,

    MoTa NVARCHAR(500) NOT NULL,

    ViTri NVARCHAR(200),

    HinhAnh VARBINARY(MAX) NULL,

    MucDo NVARCHAR(20)
    DEFAULT N'Bình thường'
    CHECK (
        MucDo IN
        (
            N'Bình thường',
            N'Khẩn cấp'
        )
    ),

    TrangThaiSC NVARCHAR(20)
    DEFAULT N'Chờ xử lý'
    CHECK (
        TrangThaiSC IN
        (
            N'Chờ xử lý',
            N'Đang xử lý',
            N'Đã xử lý'
        )
    ),

    NgayBC DATE DEFAULT GETDATE(),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaPHG)
        REFERENCES PHONG(MaPHG)
);

GO
--DIENNUOC_PHONG======================================================
 
CREATE TABLE DIENNUOC_PHONG
(
    MaDN VARCHAR(20) PRIMARY KEY,

    MaPHG VARCHAR(20) NOT NULL,

    Thang INT NOT NULL
    CHECK (Thang BETWEEN 1 AND 12),

    Nam INT NOT NULL CHECK (Nam >= 2024),

    SoDien DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (SoDien >= 0),

DonGiaDien DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (DonGiaDien >= 0),

SoNuoc DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (SoNuoc >= 0),

DonGiaNuoc DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (DonGiaNuoc >= 0),

    TienDienPhong AS (SoDien * DonGiaDien) PERSISTED,

    TienNuocPhong AS (SoNuoc * DonGiaNuoc) PERSISTED,

    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_DN_PHONG 
    FOREIGN KEY (MaPHG) REFERENCES PHONG(MaPHG),

    CONSTRAINT UQ_DN_PHONG_THANG_NAM 
    UNIQUE (MaPHG, Thang, Nam)
);

GO
/* =========================================================
   HOA DON
========================================================= */

CREATE TABLE HOADON
(
    MaHD VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    MaHopDong VARCHAR(20) NOT NULL,

    MaDN VARCHAR(20) NULL,

    Thang INT NOT NULL
    CHECK (Thang BETWEEN 1 AND 12),

    Nam INT NOT NULL
    CHECK (Nam >= 2024),

TienPhong DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (TienPhong >= 0),

TienDien DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (TienDien >= 0),

TienNuoc DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (TienNuoc >= 0),

TongTien AS(TienPhong + TienDien +  TienNuoc) PERSISTED,

    TrangThaiHD NVARCHAR(20)
    DEFAULT N'Chưa thanh toán'
    CHECK (
        TrangThaiHD IN
        (
            N'Chưa thanh toán',
            N'Đã thanh toán',
            N'Quá hạn'
        )
    ),

    NgayHH DATE NOT NULL,

    CONSTRAINT CK_HOADON_NGAYHH CHECK (NgayHH >= DATEFROMPARTS(Nam, Thang, 1)),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV) REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaHopDong) REFERENCES HOPDONG(MaHD),

    FOREIGN KEY (MaDN) REFERENCES DIENNUOC_PHONG(MaDN),

    CONSTRAINT UQ_HOADON UNIQUE (MSSV, Thang, Nam)
);

GO

/* =========================================================
   THANH TOAN
========================================================= */

CREATE TABLE THANHTOAN
(
    MaTT VARCHAR(20) PRIMARY KEY,

    MSSV VARCHAR(20) NOT NULL,

    MaHoaDon VARCHAR(20) NOT NULL,

    SoTien DECIMAL(12,2)
    NOT NULL
    CHECK (SoTien > 0),

    NgayTT DATE DEFAULT GETDATE()
    CHECK (NgayTT <= GETDATE()),

    CONSTRAINT UQ_THANHTOAN_HOADON UNIQUE (MaHoaDon),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaHoaDon)
        REFERENCES HOADON(MaHD)
);

GO
 
/* =========================================================
   TRIGGERS — enforce business rules
   Added to fix logical errors in data integrity
========================================================= */

-- TRIGGER: Khi insert THANHTOAN, tự động update TrangThaiHD = 'Đã thanh toán'
-- và đảm bảo SoTien = TongTien của HOADON tương ứng
CREATE OR ALTER TRIGGER trg_THANHTOAN_AfterInsert
ON THANHTOAN
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Cập nhật trạng thái hóa đơn sang 'Đã thanh toán'
    UPDATE HOADON
    SET TrangThaiHD = N'Đã thanh toán'
    WHERE MaHD IN (SELECT MaHoaDon FROM inserted);

    -- Rollback nếu SoTien != TongTien
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOADON hd ON hd.MaHD = i.MaHoaDon
        WHERE ABS(i.SoTien - hd.TongTien) > 0.01
    )
    BEGIN
        RAISERROR(N'SoTien trong THANHTOAN phải bằng TongTien của HOADON tương ứng.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- TRIGGER: Không cho thanh toán nếu SV còn hóa đơn Quá hạn tháng trước
CREATE OR ALTER TRIGGER trg_THANHTOAN_KiemTraNoTruoc
ON THANHTOAN
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOADON hd_new ON hd_new.MaHD = i.MaHoaDon
        WHERE EXISTS (
            SELECT 1
            FROM HOADON hd_old
            WHERE hd_old.MSSV = i.MSSV
              AND hd_old.TrangThaiHD = N'Quá hạn'
              AND (hd_old.Nam * 100 + hd_old.Thang) < (hd_new.Nam * 100 + hd_new.Thang)
        )
    )
    BEGIN
        RAISERROR(N'Sinh viên còn hóa đơn quá hạn từ tháng trước. Vui lòng thanh toán hóa đơn cũ trước.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- TRIGGER: Khi update TAMVANG.TrangThai -> sync lại SINHVIEN.TrangThai
CREATE OR ALTER TRIGGER trg_TAMVANG_SyncSinhVien
ON TAMVANG
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Nếu đơn tạm vắng bị TỪ CHỐI -> set SV về 'Đang ở'
    UPDATE SINHVIEN
    SET TrangThai = N'Đang ở'
    WHERE MSSV IN (
        SELECT i.MSSV FROM inserted i
        WHERE i.TrangThai = N'Từ chối'
    );

    -- Nếu đơn tạm vắng được DUYỆT -> set SV sang 'Tạm vắng'
    UPDATE SINHVIEN
    SET TrangThai = N'Tạm vắng'
    WHERE MSSV IN (
        SELECT i.MSSV FROM inserted i
        WHERE i.TrangThai = N'Đã duyệt'
    );
END;
GO

-- TRIGGER: Khi insert TAMVANG mới, validate ngày
CREATE OR ALTER TRIGGER trg_TAMVANG_ValidateNgay
ON TAMVANG
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE NgayKT < NgayBD
    )
    BEGIN
        RAISERROR(N'NgayKT của đơn tạm vắng phải >= NgayBD.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

---------------
CREATE OR ALTER TRIGGER trg_HOADON_KiemTraKyHopDong
ON HOADON
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted hd
        JOIN HOPDONG h ON h.MaHD = hd.MaHopDong
        WHERE 
            DATEFROMPARTS(hd.Nam, hd.Thang, 1)
            < DATEFROMPARTS(YEAR(h.NgayBD), MONTH(h.NgayBD), 1)
            OR
            DATEFROMPARTS(hd.Nam, hd.Thang, 1)
            > DATEFROMPARTS(YEAR(h.NgayKT), MONTH(h.NgayKT), 1)
    )
    BEGIN
        RAISERROR(N'Không được tạo hóa đơn ngoài thời gian hiệu lực của hợp đồng.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO