USE DMIS_database;
GO

/* ============================================================
   03_VIEW.sql
   Module: THỐNG KÊ - BÁO CÁO

   File này chỉ tạo VIEW, không thêm bảng, không INSERT/UPDATE/DELETE dữ liệu.

============================================================ */


/* ============================================================
   VIEW 1: Tổng quan phòng
   Dùng để tính:
   - Số lượng phòng
   - Số phòng trống 0 người ở
   - Số phòng còn thiếu người
   - Tỷ lệ lấp đầy
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_TONG_QUAN_PHONG
AS
SELECT
    p.MaPHG,
    p.MaKV,
    kv.TenKV,
    kv.GioiTinh,
    p.SucChua,
    p.SoLuongHienTai,
    p.GiaPhong,
    p.TrangThaiPHG,

    CASE
        WHEN p.SoLuongHienTai = 0
             AND p.TrangThaiPHG <> N'Bảo trì'
        THEN 1 ELSE 0
    END AS LaPhongTrong0Nguoi,

    CASE
        WHEN p.SoLuongHienTai > 0
             AND p.SoLuongHienTai < p.SucChua
             AND p.TrangThaiPHG <> N'Bảo trì'
        THEN 1 ELSE 0
    END AS LaPhongConThieuNguoi,

    CAST(
        CASE
            WHEN p.SucChua = 0 THEN 0
            ELSE p.SoLuongHienTai * 100.0 / p.SucChua
        END
    AS DECIMAL(5,2)) AS TyLeLapDayPhong,

    (p.SucChua - p.SoLuongHienTai) AS SoChoConTrong
FROM dbo.PHONG p
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV;
GO


/* ============================================================
   VIEW 2: Chi tiết hóa đơn theo tháng/năm
   Dùng khi cần xuất báo cáo chi tiết.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_CHI_TIET_HOA_DON
AS
SELECT
    hd.MaHD,
    hd.Thang,
    hd.Nam,
    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten AS HoTen,
    sv.MaPHG,
    p.MaKV,
    hd.MaHopDong,
    hd.MaDN,
    hd.TienPhong,
    hd.TienDien,
    hd.TienNuoc,
    hd.TongTien,
    hd.TrangThaiHD,
    hd.NgayHH,

    CASE
        WHEN hd.TrangThaiHD = N'Đã thanh toán'
        THEN hd.TongTien ELSE 0
    END AS DoanhThuDaThu,

    CASE
        WHEN hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn')
        THEN hd.TongTien ELSE 0
    END AS SoTienConNo,

    CASE
        WHEN hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn')
        THEN 1 ELSE 0
    END AS LaHoaDonNo
FROM dbo.HOADON hd
JOIN dbo.SINHVIEN sv ON sv.MSSV = hd.MSSV
LEFT JOIN dbo.PHONG p ON p.MaPHG = sv.MaPHG;
GO


/* ============================================================
   VIEW 3: Tổng hợp đúng cho form "Thống kê - Báo cáo"

   Các cột trả về khớp 7 textbox trên giao diện:
   - SoLuongSinhVienLuuTru
   - SoLuongPhong
   - SoLuongPhongTrong0Nguoi
   - SoLuongPhongConThieuNguoi
   - TyLeLapDay
   - TongDoanhThu
   - SinhVienNo

   Lưu ý:
   - View lấy Thang/Nam từ HOADON và DIENNUOC_PHONG.
   - Không tạo thêm bảng BAOCAO/THONGKE.
   - Không dùng trạng thái English.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_BAO_CAO_THANG
AS
WITH KyBaoCao AS
(
    SELECT DISTINCT Thang, Nam
    FROM dbo.HOADON

    UNION

    SELECT DISTINCT Thang, Nam
    FROM dbo.DIENNUOC_PHONG
),
PhongTongHop AS
(
    SELECT
        COUNT(*) AS SoLuongPhong,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                     AND SoLuongHienTai = 0
                THEN 1 ELSE 0
            END) AS SoLuongPhongTrong0Nguoi,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                     AND SoLuongHienTai > 0
                     AND SoLuongHienTai < SucChua
                THEN 1 ELSE 0
            END) AS SoLuongPhongConThieuNguoi,

        CAST(
            CASE
                WHEN SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SucChua ELSE 0 END) = 0
                THEN 0
                ELSE
                    SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SoLuongHienTai ELSE 0 END) * 100.0
                    / SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SucChua ELSE 0 END)
            END
        AS DECIMAL(5,2)) AS TyLeLapDay
    FROM dbo.PHONG
)
SELECT
    k.Thang,
    k.Nam,

    /* Sinh viên lưu trú trong kỳ:
       có bản ghi lưu trú bắt đầu trước/cuối tháng
       và chưa rời trước đầu tháng.
    */
    ISNULL((
        SELECT COUNT(DISTINCT lt.MSSV)
        FROM dbo.LUUTRU lt
        WHERE lt.TrangThai IN (N'Đang ở', N'Tạm vắng')
          AND lt.NgayVao <= EOMONTH(DATEFROMPARTS(k.Nam, k.Thang, 1))
          AND (lt.NgayRoi IS NULL OR lt.NgayRoi >= DATEFROMPARTS(k.Nam, k.Thang, 1))
    ), 0) AS SoLuongSinhVienLuuTru,

    pth.SoLuongPhong,
    pth.SoLuongPhongTrong0Nguoi,
    pth.SoLuongPhongConThieuNguoi,
    pth.TyLeLapDay,

    /* Doanh thu của kỳ: chỉ tính hóa đơn đã thanh toán */
    ISNULL((
        SELECT SUM(hd.TongTien)
        FROM dbo.HOADON hd
        WHERE hd.Thang = k.Thang
          AND hd.Nam = k.Nam
          AND hd.TrangThaiHD = N'Đã thanh toán'
    ), 0) AS TongDoanhThu,

    /* Sinh viên nợ: có hóa đơn chưa thanh toán hoặc quá hạn trong kỳ */
    ISNULL((
        SELECT COUNT(DISTINCT hd.MSSV)
        FROM dbo.HOADON hd
        WHERE hd.Thang = k.Thang
          AND hd.Nam = k.Nam
          AND hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn')
    ), 0) AS SinhVienNo
FROM KyBaoCao k
CROSS JOIN PhongTongHop pth;
GO


/* ============================================================
   TEST NHANH
   Đổi @Thang, @Nam theo dữ liệu trong 02_DATA.sql
============================================================ */
 DECLARE @Thang INT = 5;
 DECLARE @Nam INT = 2026;

 SELECT
     SoLuongSinhVienLuuTru,
     SoLuongPhong,
     SoLuongPhongTrong0Nguoi,
     SoLuongPhongConThieuNguoi,
     TyLeLapDay,
     TongDoanhThu,
     SinhVienNo
 FROM dbo.VW_TK_BAO_CAO_THANG
 WHERE Thang = @Thang
   AND Nam = @Nam;
 GO
