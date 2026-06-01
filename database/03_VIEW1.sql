USE DMIS_database;
GO

/* ============================================================
   03_VIEW.sql — DMIS v3
   Module: THỐNG KÊ - BÁO CÁO
 
   Nguyên tắc:
   - File này chỉ CREATE OR ALTER VIEW.
   - Không INSERT / UPDATE / DELETE dữ liệu.
   - Thống kê theo tháng dùng LUUTRU.NgayVao - NgayRoi để lấy số SV thực tế.
   - Điện/nước theo phòng/tháng dùng DIENNUOC_PHONG và chia theo số SV thực tế
     của phòng trong tháng đó, không dùng cứng PHONG.SoLuongHienTai.
============================================================ */


/* ============================================================
   VIEW 1: Tổng quan phòng hiện tại
   Dùng cho màn hình quản lý phòng / dashboard hiện tại.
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

    CASE WHEN p.TrangThaiPHG = N'Bảo trì' THEN 1 ELSE 0 END AS LaPhongBaoTri,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì' AND p.SoLuongHienTai = 0
        THEN 1 ELSE 0
    END AS LaPhongTrong0Nguoi,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
             AND p.SoLuongHienTai > 0
             AND p.SoLuongHienTai < p.SucChua
        THEN 1 ELSE 0
    END AS LaPhongConThieuNguoi,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
             AND p.SoLuongHienTai = p.SucChua
        THEN 1 ELSE 0
    END AS LaPhongDay,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
        THEN p.SucChua - p.SoLuongHienTai
        ELSE 0
    END AS SoChoConTrong,

    CAST(
        CASE
            WHEN p.SucChua <= 0 THEN 0
            ELSE p.SoLuongHienTai * 100.0 / p.SucChua
        END
    AS DECIMAL(5,2)) AS TyLeLapDayPhong
FROM dbo.PHONG p
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV;
GO


/* ============================================================
   VIEW 2: Lưu trú theo phòng/tháng
   Dùng để biết mỗi tháng mỗi phòng có bao nhiêu SV ở thực tế.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_LUU_TRU_PHONG_THANG
AS
WITH KyBaoCao AS
(
    SELECT DISTINCT Thang, Nam FROM dbo.DIENNUOC_PHONG
    UNION
    SELECT DISTINCT Thang, Nam FROM dbo.HOADON
),
LuuTruPhong AS
(
    SELECT
        k.Thang,
        k.Nam,
        lt.MaPHG,
        COUNT(DISTINCT lt.MSSV) AS SoSinhVienThucTe
    FROM KyBaoCao k
    JOIN dbo.LUUTRU lt
        ON lt.NgayVao <= EOMONTH(DATEFROMPARTS(k.Nam, k.Thang, 1))
       AND (lt.NgayRoi IS NULL OR lt.NgayRoi >= DATEFROMPARTS(k.Nam, k.Thang, 1))
    GROUP BY
        k.Thang,
        k.Nam,
        lt.MaPHG
)
SELECT
    k.Thang,
    k.Nam,
    p.MaPHG,
    p.MaKV,
    kv.TenKV,
    kv.GioiTinh,
    p.SucChua,
    p.GiaPhong,
    p.TrangThaiPHG,
    ISNULL(ltp.SoSinhVienThucTe, 0) AS SoSinhVienThucTe,

    CASE
        WHEN p.TrangThaiPHG = N'Bảo trì' THEN 1 ELSE 0
    END AS LaPhongBaoTri,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
             AND ISNULL(ltp.SoSinhVienThucTe, 0) = 0
        THEN 1 ELSE 0
    END AS LaPhongTrong0Nguoi,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
             AND ISNULL(ltp.SoSinhVienThucTe, 0) > 0
             AND ISNULL(ltp.SoSinhVienThucTe, 0) < p.SucChua
        THEN 1 ELSE 0
    END AS LaPhongConThieuNguoi,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
             AND ISNULL(ltp.SoSinhVienThucTe, 0) >= p.SucChua
        THEN 1 ELSE 0
    END AS LaPhongDay,

    CASE
        WHEN p.TrangThaiPHG <> N'Bảo trì'
        THEN p.SucChua - ISNULL(ltp.SoSinhVienThucTe, 0)
        ELSE 0
    END AS SoChoConTrongTheoThang,

    CAST(
        CASE
            WHEN p.SucChua <= 0 THEN 0
            ELSE ISNULL(ltp.SoSinhVienThucTe, 0) * 100.0 / p.SucChua
        END
    AS DECIMAL(5,2)) AS TyLeLapDayPhongTheoThang
FROM KyBaoCao k
CROSS JOIN dbo.PHONG p
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV
LEFT JOIN LuuTruPhong ltp
       ON ltp.Thang = k.Thang
      AND ltp.Nam = k.Nam
      AND ltp.MaPHG = p.MaPHG;
GO


/* ============================================================
   VIEW 3: Điện nước phòng theo kỳ
   Dùng cho import/check điện nước và báo cáo điện nước.
   Điểm quan trọng:
   - SoSinhVienThucTe lấy theo LUUTRU trong tháng.
   - Tiền bình quân chia theo số SV thực tế tháng đó.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_DIEN_NUOC_PHONG
AS
WITH SoNguoiPhongThang AS
(
    SELECT
        dn.MaDN,
        COUNT(DISTINCT lt.MSSV) AS SoSinhVienThucTe
    FROM dbo.DIENNUOC_PHONG dn
    LEFT JOIN dbo.LUUTRU lt
        ON lt.MaPHG = dn.MaPHG
       AND lt.NgayVao <= EOMONTH(DATEFROMPARTS(dn.Nam, dn.Thang, 1))
       AND (lt.NgayRoi IS NULL OR lt.NgayRoi >= DATEFROMPARTS(dn.Nam, dn.Thang, 1))
    GROUP BY dn.MaDN
)
SELECT
    dn.MaDN,
    dn.Thang,
    dn.Nam,
    dn.MaPHG,
    p.MaKV,
    kv.TenKV,
    kv.GioiTinh,
    p.SucChua,
    ISNULL(s.SoSinhVienThucTe, 0) AS SoSinhVienThucTe,

    dn.SoDien,
    dn.DonGiaDien,
    dn.TienDienPhong,

    dn.SoNuoc,
    dn.DonGiaNuoc,
    dn.TienNuocPhong,

    dn.TienDienPhong + dn.TienNuocPhong AS TongTienDienNuocPhong,

    CAST(
        CASE
            WHEN ISNULL(s.SoSinhVienThucTe, 0) <= 0 THEN 0
            ELSE dn.TienDienPhong / s.SoSinhVienThucTe
        END
    AS DECIMAL(18,2)) AS TienDienBinhQuanMoiSV,

    CAST(
        CASE
            WHEN ISNULL(s.SoSinhVienThucTe, 0) <= 0 THEN 0
            ELSE dn.TienNuocPhong / s.SoSinhVienThucTe
        END
    AS DECIMAL(18,2)) AS TienNuocBinhQuanMoiSV,

    CASE
        WHEN ISNULL(s.SoSinhVienThucTe, 0) = 0 THEN N'Không có SV trong tháng'
        WHEN dn.SoDien <= 0 OR dn.SoNuoc <= 0 THEN N'Cần kiểm tra số điện/nước'
        ELSE N'Hợp lệ'
    END AS GhiChuKiemTra
FROM dbo.DIENNUOC_PHONG dn
JOIN dbo.PHONG p ON p.MaPHG = dn.MaPHG
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV
LEFT JOIN SoNguoiPhongThang s ON s.MaDN = dn.MaDN;
GO


/* ============================================================
   VIEW 4: Chi tiết hóa đơn
   Dùng cho màn hình hóa đơn, xuất báo cáo hóa đơn.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_CHI_TIET_HOA_DON
AS
WITH ThanhToanTheoHoaDon AS
(
    SELECT
        tt.MaHoaDon,
        SUM(tt.SoTien) AS DaThanhToan,
        MAX(tt.NgayTT) AS NgayThanhToanGanNhat
    FROM dbo.THANHTOAN tt
    GROUP BY tt.MaHoaDon
),
SoNguoiPhongThang AS
(
    SELECT
        hd.MaHD,
        COUNT(DISTINCT lt.MSSV) AS SoSinhVienThucTe
    FROM dbo.HOADON hd
    JOIN dbo.HOPDONG hdk ON hdk.MaHD = hd.MaHopDong
    LEFT JOIN dbo.LUUTRU lt
        ON lt.MaPHG = hdk.MaPHG
       AND lt.NgayVao <= EOMONTH(DATEFROMPARTS(hd.Nam, hd.Thang, 1))
       AND (lt.NgayRoi IS NULL OR lt.NgayRoi >= DATEFROMPARTS(hd.Nam, hd.Thang, 1))
    GROUP BY hd.MaHD
)
SELECT
    hd.MaHD,
    hd.Thang,
    hd.Nam,

    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten AS HoTen,
    sv.GioiTinh,
    sv.TrangThai AS TrangThaiSinhVien,

    hd.MaHopDong,
    hdk.MaPHG,
    p.MaKV,
    kv.TenKV,

    hd.MaDN,
    dn.SoDien,
    dn.DonGiaDien,
    dn.TienDienPhong,
    dn.SoNuoc,
    dn.DonGiaNuoc,
    dn.TienNuocPhong,
    ISNULL(s.SoSinhVienThucTe, 0) AS SoSinhVienThucTe,

    hd.TienPhong,
    hd.TienDien,
    hd.TienNuoc,
    hd.TongTien,

    ISNULL(tt.DaThanhToan, 0) AS DaThanhToan,
    CAST(
        CASE
            WHEN hd.TongTien - ISNULL(tt.DaThanhToan, 0) < 0 THEN 0
            ELSE hd.TongTien - ISNULL(tt.DaThanhToan, 0)
        END
    AS DECIMAL(18,2)) AS SoTienConNo,

    hd.TrangThaiHD,
    hd.NgayHH,
    tt.NgayThanhToanGanNhat,

    CASE
        WHEN hd.TrangThaiHD = N'Đã thanh toán'
             OR ISNULL(tt.DaThanhToan, 0) >= hd.TongTien
        THEN 1 ELSE 0
    END AS LaDaThanhToan,

    CASE
        WHEN hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn')
             AND ISNULL(tt.DaThanhToan, 0) < hd.TongTien
        THEN 1 ELSE 0
    END AS LaHoaDonNo,

    CASE
        WHEN hd.TrangThaiHD = N'Quá hạn'
             OR (hd.TrangThaiHD <> N'Đã thanh toán'
                 AND hd.NgayHH < CAST(GETDATE() AS DATE))
        THEN 1 ELSE 0
    END AS LaQuaHan,

    CASE
        WHEN DATEFROMPARTS(hd.Nam, hd.Thang, 1) < DATEFROMPARTS(YEAR(hdk.NgayBD), MONTH(hdk.NgayBD), 1)
          OR DATEFROMPARTS(hd.Nam, hd.Thang, 1) > DATEFROMPARTS(YEAR(hdk.NgayKT), MONTH(hdk.NgayKT), 1)
        THEN 1 ELSE 0
    END AS LaNgoaiThoiHanHopDong
FROM dbo.HOADON hd
JOIN dbo.SINHVIEN sv ON sv.MSSV = hd.MSSV
JOIN dbo.HOPDONG hdk ON hdk.MaHD = hd.MaHopDong
JOIN dbo.PHONG p ON p.MaPHG = hdk.MaPHG
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV
LEFT JOIN dbo.DIENNUOC_PHONG dn ON dn.MaDN = hd.MaDN
LEFT JOIN ThanhToanTheoHoaDon tt ON tt.MaHoaDon = hd.MaHD
LEFT JOIN SoNguoiPhongThang s ON s.MaHD = hd.MaHD;
GO


/* ============================================================
   VIEW 5: Tổng hợp báo cáo tháng
   Các cột chính khớp FrmADThongKeBaoCao:
   - SoLuongSinhVienLuuTru
   - SoLuongPhong
   - SoLuongPhongTrong0Nguoi
   - SoLuongPhongConThieuNguoi
   - TyLeLapDay
   - TongDoanhThu
   - SinhVienNo
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_BAO_CAO_THANG
AS
WITH KyBaoCao AS
(
    SELECT DISTINCT Thang, Nam FROM dbo.HOADON
    UNION
    SELECT DISTINCT Thang, Nam FROM dbo.DIENNUOC_PHONG
),
PhongTheoKy AS
(
    SELECT
        k.Thang,
        k.Nam,
        p.MaPHG,
        p.SucChua,
        p.TrangThaiPHG,
        COUNT(DISTINCT lt.MSSV) AS SoNguoiThucTe
    FROM KyBaoCao k
    CROSS JOIN dbo.PHONG p
    LEFT JOIN dbo.LUUTRU lt
        ON lt.MaPHG = p.MaPHG
       AND lt.NgayVao <= EOMONTH(DATEFROMPARTS(k.Nam, k.Thang, 1))
       AND (lt.NgayRoi IS NULL OR lt.NgayRoi >= DATEFROMPARTS(k.Nam, k.Thang, 1))
    GROUP BY
        k.Thang,
        k.Nam,
        p.MaPHG,
        p.SucChua,
        p.TrangThaiPHG
),
PhongTongHopTheoKy AS
(
    SELECT
        Thang,
        Nam,
        COUNT(*) AS SoLuongPhong,

        SUM(CASE WHEN TrangThaiPHG = N'Bảo trì' THEN 1 ELSE 0 END) AS SoLuongPhongBaoTri,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì' AND SoNguoiThucTe = 0
                THEN 1 ELSE 0
            END) AS SoLuongPhongTrong0Nguoi,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                     AND SoNguoiThucTe > 0
                     AND SoNguoiThucTe < SucChua
                THEN 1 ELSE 0
            END) AS SoLuongPhongConThieuNguoi,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                     AND SoNguoiThucTe >= SucChua
                THEN 1 ELSE 0
            END) AS SoLuongPhongDay,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                THEN SucChua ELSE 0
            END) AS TongSucChuaCoTheO,

        SUM(CASE
                WHEN TrangThaiPHG <> N'Bảo trì'
                THEN SoNguoiThucTe ELSE 0
            END) AS TongSoNguoiThucTe,

        CAST(
            CASE
                WHEN SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SucChua ELSE 0 END) = 0
                THEN 0
                ELSE
                    SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SoNguoiThucTe ELSE 0 END) * 100.0
                    / SUM(CASE WHEN TrangThaiPHG <> N'Bảo trì' THEN SucChua ELSE 0 END)
            END
        AS DECIMAL(5,2)) AS TyLeLapDay
    FROM PhongTheoKy
    GROUP BY Thang, Nam
),
HoaDonTheoKy AS
(
    SELECT
        hd.Thang,
        hd.Nam,
        COUNT(*) AS SoLuongHoaDon,
        SUM(hd.TongTien) AS TongTienHoaDon,
        SUM(CASE WHEN hd.TrangThaiHD = N'Đã thanh toán' THEN 1 ELSE 0 END) AS SoHoaDonDaThanhToan,
        SUM(CASE WHEN hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn') THEN 1 ELSE 0 END) AS SoHoaDonChuaThanhToan,
        COUNT(DISTINCT CASE
            WHEN hd.TrangThaiHD IN (N'Chưa thanh toán', N'Quá hạn')
            THEN hd.MSSV
        END) AS SinhVienNo
    FROM dbo.HOADON hd
    GROUP BY hd.Thang, hd.Nam
),
ThanhToanTheoKy AS
(
    SELECT
        hd.Thang,
        hd.Nam,
        SUM(tt.SoTien) AS TongTienDaThanhToan
    FROM dbo.HOADON hd
    JOIN dbo.THANHTOAN tt ON tt.MaHoaDon = hd.MaHD
    GROUP BY hd.Thang, hd.Nam
),
HoaDonDaThanhToanChuaCoDongTT AS
(
    SELECT
        hd.Thang,
        hd.Nam,
        SUM(hd.TongTien) AS TongTienHDThanhToanChuaCoTT
    FROM dbo.HOADON hd
    WHERE hd.TrangThaiHD = N'Đã thanh toán'
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.THANHTOAN tt
          WHERE tt.MaHoaDon = hd.MaHD
      )
    GROUP BY hd.Thang, hd.Nam
),
DienNuocTheoKy AS
(
    SELECT
        dn.Thang,
        dn.Nam,
        COUNT(*) AS SoPhongCoDienNuoc,
        SUM(dn.TienDienPhong) AS TongTienDienPhong,
        SUM(dn.TienNuocPhong) AS TongTienNuocPhong,
        SUM(dn.TienDienPhong + dn.TienNuocPhong) AS TongTienDienNuocPhong
    FROM dbo.DIENNUOC_PHONG dn
    GROUP BY dn.Thang, dn.Nam
)
SELECT
    k.Thang,
    k.Nam,

    ISNULL(ptk.TongSoNguoiThucTe, 0) AS SoLuongSinhVienLuuTru,

    ISNULL(ptk.SoLuongPhong, 0) AS SoLuongPhong,
    ISNULL(ptk.SoLuongPhongTrong0Nguoi, 0) AS SoLuongPhongTrong0Nguoi,
    ISNULL(ptk.SoLuongPhongConThieuNguoi, 0) AS SoLuongPhongConThieuNguoi,
    ISNULL(ptk.TyLeLapDay, 0) AS TyLeLapDay,

    CAST(
        ISNULL(ttk.TongTienDaThanhToan, 0)
        + ISNULL(hdpaid.TongTienHDThanhToanChuaCoTT, 0)
    AS DECIMAL(18,2)) AS TongDoanhThu,

    ISNULL(hdk.SinhVienNo, 0) AS SinhVienNo,

    /* Cột bổ sung cho báo cáo chi tiết */
    ISNULL(ptk.SoLuongPhongBaoTri, 0) AS SoLuongPhongBaoTri,
    ISNULL(ptk.SoLuongPhongDay, 0) AS SoLuongPhongDay,
    ISNULL(ptk.TongSucChuaCoTheO, 0) AS TongSucChuaCoTheO,
    ISNULL(ptk.TongSoNguoiThucTe, 0) AS TongSoNguoiThucTe,

    ISNULL(hdk.SoLuongHoaDon, 0) AS SoLuongHoaDon,
    ISNULL(hdk.SoHoaDonDaThanhToan, 0) AS SoHoaDonDaThanhToan,
    ISNULL(hdk.SoHoaDonChuaThanhToan, 0) AS SoHoaDonChuaThanhToan,
    ISNULL(hdk.TongTienHoaDon, 0) AS TongTienHoaDon,

    ISNULL(dn.SoPhongCoDienNuoc, 0) AS SoPhongCoDienNuoc,
    ISNULL(dn.TongTienDienPhong, 0) AS TongTienDienPhong,
    ISNULL(dn.TongTienNuocPhong, 0) AS TongTienNuocPhong,
    ISNULL(dn.TongTienDienNuocPhong, 0) AS TongTienDienNuocPhong
FROM KyBaoCao k
LEFT JOIN PhongTongHopTheoKy ptk
       ON ptk.Thang = k.Thang
      AND ptk.Nam = k.Nam
LEFT JOIN HoaDonTheoKy hdk
       ON hdk.Thang = k.Thang
      AND hdk.Nam = k.Nam
LEFT JOIN ThanhToanTheoKy ttk
       ON ttk.Thang = k.Thang
      AND ttk.Nam = k.Nam
LEFT JOIN HoaDonDaThanhToanChuaCoDongTT hdpaid
       ON hdpaid.Thang = k.Thang
      AND hdpaid.Nam = k.Nam
LEFT JOIN DienNuocTheoKy dn
       ON dn.Thang = k.Thang
      AND dn.Nam = k.Nam;
GO


/* ============================================================
   VIEW 6: Sự cố chi tiết
   Dùng cho thống kê xử lý sự cố.
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_SU_CO
AS
SELECT
    sc.MaSC,
    sc.NgayBC,
    MONTH(sc.NgayBC) AS Thang,
    YEAR(sc.NgayBC) AS Nam,
    sc.MSSV,
    sv.HoLot + N' ' + sv.Ten AS HoTen,
    sc.MaPHG,
    p.MaKV,
    kv.TenKV,
    sc.ViTri,
    sc.MucDo,
    sc.TrangThaiSC,
    CASE WHEN sc.MucDo = N'Khẩn cấp' THEN 1 ELSE 0 END AS LaKhanCap,
    CASE WHEN sc.TrangThaiSC = N'Đã xử lý' THEN 1 ELSE 0 END AS LaDaXuLy,
    sc.CreatedAt
FROM dbo.SUCO sc
JOIN dbo.SINHVIEN sv ON sv.MSSV = sc.MSSV
JOIN dbo.PHONG p ON p.MaPHG = sc.MaPHG
JOIN dbo.KHUVUC kv ON kv.MaKV = p.MaKV;
GO


/* ============================================================
   VIEW 7: Đơn tạm vắng chi tiết
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_TAM_VANG
AS
SELECT
    tv.MaDonTV,
    tv.MSSV,
    sv.HoLot + N' ' + sv.Ten AS HoTen,
    sv.MaPHG,
    tv.NgayBD,
    tv.NgayKT,
    DATEDIFF(DAY, tv.NgayBD, tv.NgayKT) + 1 AS SoNgayTamVang,
    tv.LyDo,
    tv.TrangThai,
    tv.CreatedAt
FROM dbo.TAMVANG tv
JOIN dbo.SINHVIEN sv ON sv.MSSV = tv.MSSV;
GO


/* ============================================================
   VIEW 8: Đơn trả phòng chi tiết
============================================================ */
CREATE OR ALTER VIEW dbo.VW_TK_DON_TRA_PHONG
AS
SELECT
    dtp.MaTraPHG,
    dtp.MSSV,
    sv.HoLot + N' ' + sv.Ten AS HoTen,
    sv.MaPHG,
    hd.MaHD AS MaHopDong,
    hd.NgayBD,
    hd.NgayKT,
    dtp.NgayTraPHG,
    dtp.DieuKienHpD,
    dtp.KQTraPHG,
    dtp.CreatedAt
FROM dbo.DONTRAPHONG dtp
JOIN dbo.SINHVIEN sv ON sv.MSSV = dtp.MSSV
LEFT JOIN dbo.HOPDONG hd ON hd.MSSV = dtp.MSSV;
GO


/* ============================================================
   TEST NHANH
   Đổi @Thang, @Nam theo kỳ muốn kiểm tra.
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

SELECT TOP 20
    MaDN,
    MaPHG,
    Thang,
    Nam,
    SoSinhVienThucTe,
    SoDien,
    SoNuoc,
    TienDienBinhQuanMoiSV,
    TienNuocBinhQuanMoiSV,
    GhiChuKiemTra
FROM dbo.VW_TK_DIEN_NUOC_PHONG
WHERE Thang = @Thang
  AND Nam = @Nam
ORDER BY MaPHG;

SELECT TOP 20
    MaHD,
    MSSV,
    HoTen,
    MaPHG,
    Thang,
    Nam,
    TongTien,
    DaThanhToan,
    SoTienConNo,
    TrangThaiHD
FROM dbo.VW_TK_CHI_TIET_HOA_DON
WHERE Thang = @Thang
  AND Nam = @Nam
ORDER BY MaPHG, MSSV;
GO
