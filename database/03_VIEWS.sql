/* ============================================================
   DMIS DATABASE v3.0 — 03_VIEWS.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM
   
   MỤC ĐÍCH: Tạo các VIEW phục vụ truy vấn thường xuyên,
   giảm độ phức tạp query ở tầng ứng dụng (BLL).
   
   DANH SÁCH VIEW:
   1.  VW_SINHVIEN_DANG_O          — SV đang cư trú ACTIVE
   2.  VW_PHONG_TONG_QUAN          — Tổng quan trạng thái phòng
   3.  VW_HOADON_CHUA_DONG         — Hóa đơn chưa thanh toán
   4.  VW_HOADON_QUA_HAN           — Hóa đơn quá hạn (BR-06)
   5.  VW_DOAN_THU_THANG           — Doanh thu theo tháng/năm
   6.  VW_SINHVIEN_TAM_VANG        — SV đang tạm vắng được duyệt
   7.  VW_DONDANGKY_CHO_DUYET      — Đơn đăng ký chờ xét duyệt
   8.  VW_SUCO_CHUA_XU_LY          — Sự cố chưa xử lý (ưu tiên URGENT)
   9.  VW_THONG_KE_PHONG_KHU       — Thống kê phòng theo khu vực
   10. VW_LUUTRU_LICH_SU           — Lịch sử lưu trú đầy đủ
   11. VW_TOP_SV_NO_HOA_DON        — Danh sách SV có nhiều HĐ nợ nhất
   12. VW_BIEU_DO_DOANH_THU_QUY   — Doanh thu theo quý (báo cáo)
============================================================ */

USE DMIS_database;
GO
DROP VIEW IF EXISTS VW_BIEU_DO_DOANH_THU_QUY;
DROP VIEW IF EXISTS VW_DOANH_THU_THANG;
DROP VIEW IF EXISTS VW_DONDANGKY_CHO_DUYET;
DROP VIEW IF EXISTS VW_HOADON_CHUA_DONG;
DROP VIEW IF EXISTS VW_HOADON_QUA_HAN;
DROP VIEW IF EXISTS VW_LUUTRU_LICH_SU;
DROP VIEW IF EXISTS VW_PHONG_TONG_QUAN;
DROP VIEW IF EXISTS VW_SINHVIEN_DANG_O;
DROP VIEW IF EXISTS VW_SINHVIEN_TAM_VANG;
DROP VIEW IF EXISTS VW_SUCO_CHUA_XU_LY;
DROP VIEW IF EXISTS VW_THONG_KE_PHONG_KHU;
DROP VIEW IF EXISTS VW_TOP_SV_NO_HOA_DON;
GO
/* ============================================================
   VIEW 1: VW_SINHVIEN_DANG_O
   Mục đích: Danh sách sinh viên đang cư trú ACTIVE,
   join đủ thông tin phòng, khu vực, đối tượng ưu tiên.
   Dùng bởi: FrmSinhVien (ADMIN), FrmStudentDashboard (STUDENT)
============================================================ */
CREATE OR ALTER VIEW VW_SINHVIEN_DANG_O AS
SELECT
    sv.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.GioiTinh,
    sv.NamSinh,
    sv.EmailEdu,
    sv.SDT,
    sv.DiaChi_Tinh,
    sv.TrangThai                         AS TrangThaiSV,
    sv.MaPHG,
    p.MaKV,
    kv.TenKV,
    p.SucChua,
    p.SoLuongHienTai,
    p.TrangThaiPHG,
    ut.TenLoaiUT                         AS LoaiUuTien,
    ut.DiemUT
FROM SINHVIEN sv
JOIN PHONG           p  ON sv.MaPHG   = p.MaPHG
JOIN KHUVUC          kv ON p.MaKV     = kv.MaKV
LEFT JOIN DOITUONGUUTIEN ut ON sv.MaLoaiUT = ut.MaLoaiUT
WHERE sv.TrangThai = 'ACTIVE'
  AND sv.MaPHG IS NOT NULL;
GO

/* ============================================================
   VIEW 2: VW_PHONG_TONG_QUAN
   Mục đích: Tổng quan từng phòng — sức chứa, số người hiện tại,
   tỷ lệ lấp đầy (%), danh sách MSSV trong phòng (JSON string).
   Dùng bởi: FrmPhong (ADMIN), Dashboard KPI
============================================================ */
CREATE OR ALTER VIEW VW_PHONG_TONG_QUAN AS
SELECT
    p.MaPHG,
    p.MaKV,
    kv.TenKV,
    kv.GioiTinh,
    p.SucChua,
    p.SoLuongHienTai,
    p.TrangThaiPHG,
    CAST(
        CASE WHEN p.SucChua = 0 THEN 0
             ELSE ROUND(p.SoLuongHienTai * 100.0 / p.SucChua, 1)
        END AS DECIMAL(5,1)
    )                                    AS TyLeLapDay_Pct,
    (p.SucChua - p.SoLuongHienTai)      AS SoChoTrong
FROM PHONG p
JOIN KHUVUC kv ON p.MaKV = kv.MaKV;
GO

/* ============================================================
   VIEW 3: VW_HOADON_CHUA_DONG
   Mục đích: Hóa đơn chưa thanh toán (UNPAID),
   kèm thông tin sinh viên và số ngày còn lại đến hạn.
   Dùng bởi: FrmHoaDon, thông báo nhắc nhở
============================================================ */
CREATE OR ALTER VIEW VW_HOADON_CHUA_DONG AS
SELECT
    hd.MaHD,
    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.EmailEdu,
    sv.MaPHG,
    hd.Thang,
    hd.Nam,
    hd.TienPhong,
    hd.TienDien,
    hd.TienNuoc,
    hd.TongTien,
    hd.NgayHH,
    hd.TrangThaiHD,
    DATEDIFF(DAY, GETDATE(), hd.NgayHH) AS SoNgayConLai,
    hd.MaHopDong
FROM HOADON hd
JOIN SINHVIEN sv ON hd.MSSV = sv.MSSV
WHERE hd.TrangThaiHD = 'UNPAID';
GO

/* ============================================================
   VIEW 4: VW_HOADON_QUA_HAN
   Mục đích: Hóa đơn QUÁ HẠN — phục vụ BR-06:
   "Quá hạn > 10 ngày → gửi danh sách Phòng Đào Tạo khóa MSSV"
   Dùng bởi: HoaDonService.KiemTraQuaHan(), báo cáo Admin
============================================================ */
CREATE OR ALTER VIEW VW_HOADON_QUA_HAN AS
SELECT
    hd.MaHD,
    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.EmailEdu,
    sv.SDT,
    sv.MaPHG,
    hd.Thang,
    hd.Nam,
    hd.TongTien,
    hd.NgayHH,
    hd.TrangThaiHD,
    DATEDIFF(DAY, hd.NgayHH, GETDATE()) AS SoNgayQuaHan,
    CASE
        WHEN DATEDIFF(DAY, hd.NgayHH, GETDATE()) > 10
        THEN N'CẦN KHÓA MSSV'
        ELSE N'Chưa đến ngưỡng'
    END                                  AS MucCanhBao
FROM HOADON hd
JOIN SINHVIEN sv ON hd.MSSV = sv.MSSV
WHERE hd.TrangThaiHD IN ('OVERDUE', 'UNPAID')
  AND DATEDIFF(DAY, hd.NgayHH, GETDATE()) > 0
GO

/* ============================================================
   VIEW 5: VW_DOANH_THU_THANG
   Mục đích: Tổng hợp doanh thu theo từng tháng/năm.
   Dùng bởi: FrmBaoCao, ReportService, xuất Excel
============================================================ */
CREATE OR ALTER VIEW VW_DOANH_THU_THANG AS
SELECT
    hd.Nam,
    hd.Thang,
    COUNT(*)                                    AS SoHoaDon,
    SUM(CASE WHEN hd.TrangThaiHD = 'PAID'
             THEN hd.TongTien ELSE 0 END)       AS DoanhThuThucThu,
    SUM(hd.TongTien)                            AS TongTienPhaiThu,
    SUM(CASE WHEN hd.TrangThaiHD = 'UNPAID'
             THEN hd.TongTien ELSE 0 END)       AS TongChuaThu,
    SUM(CASE WHEN hd.TrangThaiHD = 'OVERDUE'
             THEN hd.TongTien ELSE 0 END)       AS TongQuaHan,
    COUNT(CASE WHEN hd.TrangThaiHD = 'PAID'
               THEN 1 END)                      AS SoHDDaThu,
    COUNT(CASE WHEN hd.TrangThaiHD = 'UNPAID'
               THEN 1 END)                      AS SoHDChuaThu,
    COUNT(CASE WHEN hd.TrangThaiHD = 'OVERDUE'
               THEN 1 END)                      AS SoHDQuaHan,
    CAST(
        CASE WHEN SUM(hd.TongTien) = 0 THEN 0
             ELSE ROUND(
                SUM(CASE WHEN hd.TrangThaiHD = 'PAID'
                         THEN hd.TongTien ELSE 0 END)
                * 100.0 / SUM(hd.TongTien), 1)
        END AS DECIMAL(5,1)
    )                                           AS TyLeThuDuoc_Pct
FROM HOADON hd
GROUP BY hd.Nam, hd.Thang;
GO

/* ============================================================
   VIEW 6: VW_SINHVIEN_TAM_VANG
   Mục đích: Sinh viên đang tạm vắng được duyệt (trong khoảng ngày).
   Dùng bởi: FrmQuanLyLuuTru, Dashboard Admin
============================================================ */
CREATE OR ALTER VIEW VW_SINHVIEN_TAM_VANG AS
SELECT
    tv.MaDonTV,
    tv.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.MaPHG,
    tv.NgayBD,
    tv.NgayKT,
    tv.LyDo,
    tv.TrangThai,
    DATEDIFF(DAY, tv.NgayBD, tv.NgayKT) AS SoNgayVang,
    CASE
        WHEN GETDATE() BETWEEN tv.NgayBD AND tv.NgayKT
        THEN N'Đang vắng'
        WHEN GETDATE() > tv.NgayKT
        THEN N'Đã trở về'
        ELSE N'Chưa bắt đầu'
    END                                  AS TrangThaiHienTai
FROM TAMVANG tv
JOIN SINHVIEN sv ON tv.MSSV = sv.MSSV
WHERE tv.TrangThai = 'APPROVED';
GO

/* ============================================================
   VIEW 7: VW_DONDANGKY_CHO_DUYET
   Mục đích: Đơn đăng ký đang chờ xét duyệt,
   sắp xếp theo điểm ưu tiên giảm dần (BR-04).
   Dùng bởi: FrmDangKy (ADMIN) — danh sách xét duyệt
============================================================ */
CREATE OR ALTER VIEW VW_DONDANGKY_CHO_DUYET AS
SELECT
    dk.MaDK,
    dk.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.GioiTinh,
    sv.NamSinh,
    sv.EmailEdu,
    sv.DiaChi_Tinh,
    ut.TenLoaiUT                         AS LoaiUuTien,
    dk.DiemUT,
    dk.NgayDK,
    dk.MinhChung,
    dk.TrangThaiDK,
    CASE sv.GioiTinh
        WHEN 'Nam' THEN N'Khu A'
        WHEN 'Nu'  THEN N'Khu B'
    END                                  AS KhuVucSeDuocPhan
FROM DONDANGKY dk
JOIN SINHVIEN       sv ON dk.MSSV    = sv.MSSV
LEFT JOIN DOITUONGUUTIEN ut ON sv.MaLoaiUT = ut.MaLoaiUT
WHERE dk.TrangThaiDK = 'PENDING'
-- BR-04: Ưu tiên điểm UT cao hơn, cùng điểm thì ngày nộp sớm hơn

GO

/* ============================================================
   VIEW 8: VW_SUCO_CHUA_XU_LY
   Mục đích: Sự cố PENDING/PROCESSING, URGENT xếp đầu (BR-09).
   Dùng bởi: FrmSuCo (ADMIN)
============================================================ */
CREATE OR ALTER VIEW VW_SUCO_CHUA_XU_LY AS
SELECT
    sc.MaSC,
    sc.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS NguoiBaoCao,
    sv.EmailEdu,
    sc.MaPHG,
    p.MaKV,
    sc.MoTa,
    sc.ViTri,
    sc.MucDo,
    sc.TrangThaiSC,
    sc.NgayBC,
    DATEDIFF(DAY, sc.NgayBC, GETDATE()) AS SoNgayTuNgayBao,
    CASE sc.MucDo
        WHEN 'URGENT' THEN 1
        ELSE 2
    END                                  AS ThuTuUuTien
FROM SUCO sc
JOIN SINHVIEN sv ON sc.MSSV  = sv.MSSV
JOIN PHONG    p  ON sc.MaPHG = p.MaPHG
WHERE sc.TrangThaiSC IN ('PENDING', 'PROCESSING');
GO

/* ============================================================
   VIEW 9: VW_THONG_KE_PHONG_KHU
   Mục đích: Thống kê tổng hợp phòng theo khu vực.
   Dùng bởi: Dashboard Admin — KPI cards
============================================================ */
CREATE OR ALTER VIEW VW_THONG_KE_PHONG_KHU AS
SELECT
    kv.MaKV,
    kv.TenKV,
    kv.GioiTinh,
    COUNT(p.MaPHG)                              AS TongSoPhong,
    SUM(p.SucChua)                              AS TongSucChua,
    SUM(p.SoLuongHienTai)                       AS TongSVHienTai,
    SUM(p.SucChua - p.SoLuongHienTai)           AS TongChoTrong,
    COUNT(CASE WHEN p.TrangThaiPHG = 'FULL'
               THEN 1 END)                      AS SoPhongDay,
    COUNT(CASE WHEN p.TrangThaiPHG = 'AVAILABLE'
               THEN 1 END)                      AS SoPhongConCho,
    COUNT(CASE WHEN p.TrangThaiPHG = 'MAINTENANCE'
               THEN 1 END)                      AS SoPhongBaoTri,
    CAST(
        CASE WHEN SUM(p.SucChua) = 0 THEN 0
             ELSE ROUND(
                SUM(p.SoLuongHienTai) * 100.0 / SUM(p.SucChua), 1)
        END AS DECIMAL(5,1)
    )                                           AS TyLeLapDay_Pct
FROM KHUVUC kv
LEFT JOIN PHONG p ON kv.MaKV = p.MaKV
GROUP BY kv.MaKV, kv.TenKV, kv.GioiTinh;
GO

/* ============================================================
   VIEW 10: VW_LUUTRU_LICH_SU
   Mục đích: Lịch sử lưu trú đầy đủ, kèm thời gian ở (ngày).
   Dùng bởi: FrmQuanLyLuuTru, báo cáo thống kê
============================================================ */
CREATE OR ALTER VIEW VW_LUUTRU_LICH_SU AS
SELECT
    lt.MaLT,
    lt.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.GioiTinh,
    lt.MaPHG,
    p.MaKV,
    lt.NgayVao,
    lt.NgayRoi,
    lt.TrangThai,
    CASE
        WHEN lt.NgayRoi IS NULL
        THEN DATEDIFF(DAY, lt.NgayVao, GETDATE())
        ELSE DATEDIFF(DAY, lt.NgayVao, lt.NgayRoi)
    END                                  AS SoNgayLuuTru,
    CASE
    WHEN lt.NgayRoi IS NULL THEN N'Đang ở'
    ELSE N'Đã rời'
    END AS TrangThaiMoTa
FROM LUUTRU lt
JOIN SINHVIEN sv ON lt.MSSV  = sv.MSSV
JOIN PHONG    p  ON lt.MaPHG = p.MaPHG;
GO

/* ============================================================
   VIEW 11: VW_TOP_SV_NO_HOA_DON
   Mục đích: Sinh viên có nhiều hóa đơn nợ/quá hạn nhất.
   Dùng bởi: Dashboard Admin — cảnh báo, gửi Phòng Đào Tạo
============================================================ */
CREATE OR ALTER VIEW VW_TOP_SV_NO_HOA_DON AS
SELECT
    sv.MSSV,
    sv.HoLot + N' ' + sv.Ten            AS HoTen,
    sv.EmailEdu,
    sv.SDT,
    sv.MaPHG,
    COUNT(hd.MaHD)                       AS SoHoaDonNo,
    SUM(hd.TongTien)                     AS TongTienNo,
    MAX(DATEDIFF(DAY, hd.NgayHH, GETDATE())) AS SoNgayQuaHanLonNhat,
    STRING_AGG(hd.MaHD, ', ')           AS DanhSachMaHD
FROM SINHVIEN sv
JOIN HOADON hd ON sv.MSSV = hd.MSSV
WHERE hd.TrangThaiHD IN ('UNPAID', 'OVERDUE')
  AND DATEDIFF(DAY, hd.NgayHH, GETDATE()) > 0
GROUP BY sv.MSSV, sv.HoLot, sv.Ten, sv.EmailEdu, sv.SDT, sv.MaPHG;
GO

/* ============================================================
   VIEW 12: VW_BIEU_DO_DOANH_THU_QUY
   Mục đích: Tổng hợp doanh thu theo Quý để hiển thị biểu đồ.
   Dùng bởi: FrmBaoCao — biểu đồ cột, xuất Excel
============================================================ */
CREATE OR ALTER VIEW VW_BIEU_DO_DOANH_THU_QUY AS
SELECT
    hd.Nam,
    CASE
        WHEN hd.Thang BETWEEN 1 AND 3  THEN 'Q1'
        WHEN hd.Thang BETWEEN 4 AND 6  THEN 'Q2'
        WHEN hd.Thang BETWEEN 7 AND 9  THEN 'Q3'
        WHEN hd.Thang BETWEEN 10 AND 12 THEN 'Q4'
    END                                  AS Quy,
    CASE
        WHEN hd.Thang BETWEEN 1 AND 3  THEN 1
        WHEN hd.Thang BETWEEN 4 AND 6  THEN 2
        WHEN hd.Thang BETWEEN 7 AND 9  THEN 3
        WHEN hd.Thang BETWEEN 10 AND 12 THEN 4
    END                                  AS SoQuy,
    COUNT(DISTINCT hd.MSSV)              AS SoSVDongTien,
    SUM(CASE WHEN hd.TrangThaiHD = 'PAID'
             THEN hd.TongTien ELSE 0 END) AS DoanhThuThucThu,
    SUM(hd.TienPhong)                    AS TongTienPhong,
    SUM(hd.TienDien)                     AS TongTienDien,
    SUM(hd.TienNuoc)                     AS TongTienNuoc
FROM HOADON hd
WHERE hd.TrangThaiHD = 'PAID'
GROUP BY hd.Nam,
    CASE
        WHEN hd.Thang BETWEEN 1 AND 3  THEN 'Q1'
        WHEN hd.Thang BETWEEN 4 AND 6  THEN 'Q2'
        WHEN hd.Thang BETWEEN 7 AND 9  THEN 'Q3'
        WHEN hd.Thang BETWEEN 10 AND 12 THEN 'Q4'
    END,
    CASE
        WHEN hd.Thang BETWEEN 1 AND 3  THEN 1
        WHEN hd.Thang BETWEEN 4 AND 6  THEN 2
        WHEN hd.Thang BETWEEN 7 AND 9  THEN 3
        WHEN hd.Thang BETWEEN 10 AND 12 THEN 4
    END;
GO

-- ============================================================
-- KIỂM TRA: Liệt kê tất cả VIEW vừa tạo
-- ============================================================
SELECT TABLE_NAME AS TenView
FROM INFORMATION_SCHEMA.VIEWS
WHERE TABLE_CATALOG = 'DMIS_database'
ORDER BY TABLE_NAME;
GO

PRINT 'FILE 03_VIEWS.sql — Tạo 12 VIEW hoàn tất.';
GO
