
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

    SoLuongHienTai INT NOT NULL DEFAULT 0
    CHECK (SoLuongHienTai >= 0),

    GiaPhong DECIMAL(18,0) NOT NULL DEFAULT 600000,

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

    GioiTinh NVARCHAR(10) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),

    NamSinh INT CHECK (NamSinh >= 1990),

    EmailEdu VARCHAR(100) UNIQUE CHECK (EmailEdu LIKE '%@ou.edu.vn'),

    DiaChi_ChiTiet NVARCHAR(300) NULL,
    DiaChi_Tinh    NVARCHAR(100) NULL,

    SDT VARCHAR(15),

    TrangThai NVARCHAR(20) DEFAULT N'Đang ở'
        CHECK (TrangThai IN (N'Đang ở', N'Tạm vắng', N'Đã rời')),

    NgaySinh DATE NULL,

    MaTK VARCHAR(50) UNIQUE,

    MaPHG VARCHAR(20),

    MaLoaiUT VARCHAR(20) DEFAULT 'NORMAL',

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaTK) REFERENCES TAIKHOAN(MaTK),

    FOREIGN KEY (MaPHG) REFERENCES PHONG(MaPHG),

    FOREIGN KEY (MaLoaiUT)REFERENCES DOITUONGUUTIEN(MaLoaiUT)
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

    DiemUT FLOAT DEFAULT 0,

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

    FOREIGN KEY (MaPHG) REFERENCES PHONG(MaPHG)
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

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV)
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

    SoDien DECIMAL(12,2) NOT NULL DEFAULT 0,

    DonGiaDien DECIMAL(12,2) NOT NULL DEFAULT 0,

    SoNuoc DECIMAL(12,2) NOT NULL DEFAULT 0,

    DonGiaNuoc DECIMAL(12,2) NOT NULL DEFAULT 0,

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

    TienPhong DECIMAL(12,2) NOT NULL DEFAULT 0,

    TienDien DECIMAL(12,2) NOT NULL DEFAULT 0,

    TienNuoc DECIMAL(12,2) NOT NULL DEFAULT 0,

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

    NgayTT DATE DEFAULT GETDATE(),

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MSSV)
        REFERENCES SINHVIEN(MSSV),

    FOREIGN KEY (MaHoaDon)
        REFERENCES HOADON(MaHD)
);

GO
 