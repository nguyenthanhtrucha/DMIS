/* ============================================================
   DMIS DATABASE v3.0 — 07_REPORT_QUERIES.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM

   MỤC ĐÍCH: Tập hợp các câu truy vấn phục vụ báo cáo nghiệp vụ,
   kiểm tra dữ liệu, và hỗ trợ xuất Excel/PDF trong ứng dụng WinForms.

   HƯỚNG DẪN SỬ DỤNG:
   - Mỗi query có thể được bọc vào Stored Procedure nếu cần tái dùng.
   - Tham số hóa bằng cách thay giá trị cứng thành biến @.
   - Trong EF6: có thể dùng db.Database.SqlQuery<T>() để gọi.

   DANH SÁCH:
   RQ01: Tổng quan KPI hệ thống
   RQ02: Danh sách SV đang ở kèm thông tin phòng
   RQ03: Báo cáo doanh thu tháng hiện tại
   RQ04: Báo cáo doanh thu theo năm (cho biểu đồ)
   RQ05: Danh sách hóa đơn quá hạn (BR-06)
   RQ06: Tình trạng phòng chi tiết từng phòng
   RQ07: Lịch sử lưu trú của một SV
   RQ08: Sự cố theo mức độ và trạng thái
   RQ09: Phân tích đơn đăng ký theo đợt
   RQ10: Thống kê SV theo tỉnh/thành (phục vụ xét ưu tiên)
   RQ11: So sánh doanh thu tháng này vs tháng trước
   RQ12: Danh sách SV sắp hết hạn hợp đồng (cần gia hạn)
============================================================ */

USE DMIS_database;
GO

PRINT N'=== DMIS REPORT QUERIES v3.0 ===';
PRINT N'=== Chạy từng block QUERY riêng lẻ trong SSMS ===';
GO

/* ============================================================
   RQ01: KPI TỔNG QUAN HỆ THỐNG (Dashboard Admin)
   Trả về: 1 dòng — các chỉ số quan trọng nhất
============================================================ */
-- [RQ01]
SELECT
    (SELECT COUNT(*) FROM SINHVIEN WHERE TrangThai = 'ACTIVE')                  AS TongSVDangO,
    (SELECT COUNT(*) FROM SINHVIEN WHERE TrangThai = 'TEMPORARY_ABSENT')        AS SVTamVang,
    (SELECT COUNT(*) FROM SINHVIEN WHERE TrangThai = 'LEFT')                    AS SVDaRoi,
    (SELECT COUNT(*) FROM PHONG   WHERE TrangThaiPHG = 'AVAILABLE')             AS PhongConTrong,
    (SELECT COUNT(*) FROM PHONG   WHERE TrangThaiPHG = 'FULL')                  AS PhongDay,
    (SELECT COUNT(*) FROM PHONG   WHERE TrangThaiPHG = 'MAINTENANCE')           AS PhongBaoTri,
    (SELECT COUNT(*) FROM HOADON  WHERE TrangThaiHD = 'UNPAID')                 AS HoaDonChuaThu,
    (SELECT COUNT(*) FROM HOADON  WHERE TrangThaiHD = 'OVERDUE')                AS HoaDonQuaHan,
    (SELECT ISNULL(SUM(TongTien),0) FROM HOADON WHERE TrangThaiHD = 'OVERDUE') AS TongTienNo,
    (SELECT COUNT(*) FROM SUCO    WHERE TrangThaiSC = 'PENDING')                AS SuCoPending,
    (SELECT COUNT(*) FROM SUCO    WHERE TrangThaiSC = 'PROCESSING')             AS SuCoDangXuLy,
    (SELECT COUNT(*) FROM DONDANGKY WHERE TrangThaiDK = 'PENDING')              AS DonDangKyChoXetDuyet,
    (SELECT COUNT(*) FROM TAMVANG   WHERE TrangThai  = 'PENDING')               AS DonTamVangChorDuyet,
    -- Tỷ lệ lấp đầy toàn khu
    CAST(
        (SELECT CAST(SUM(SoLuongHienTai) AS FLOAT) / NULLIF(SUM(SucChua),0) * 100
         FROM PHONG WHERE TrangThaiPHG != 'MAINTENANCE')
    AS DECIMAL(5,1))                                                             AS TyLeLapDay_Pct;
GO

/* ============================================================
   RQ02: DANH SÁCH SV ĐANG Ở — KÈM THÔNG TIN ĐẦY ĐỦ
   Sử dụng VIEW VW_SINHVIEN_DANG_O
   Tham số hóa: @MaKV để lọc theo khu
============================================================ */
-- [RQ02] Tất cả SV đang ở, sắp xếp theo Khu > Phòng > Tên
SELECT
    v.MaKV          AS Khu,
    v.MaPHG         AS Phong,
    v.MSSV,
    v.HoTen,
    v.GioiTinh,
    v.NamSinh,
    v.EmailEdu,
    v.SDT,
    v.DiaChi_Tinh,
    v.LoaiUuTien,
    v.TrangThaiSV
FROM VW_SINHVIEN_DANG_O v
ORDER BY v.MaKV, v.MaPHG, v.HoTen;
GO

-- [RQ02b] Lọc theo khu vực (ví dụ: Khu A)
DECLARE @MaKV_Filter VARCHAR(10) = 'A';
SELECT * FROM VW_SINHVIEN_DANG_O
WHERE MaKV = @MaKV_Filter
ORDER BY MaPHG, HoTen;
GO

/* ============================================================
   RQ03: BÁO CÁO DOANH THU THÁNG (chi tiết từng SV)
   Tham số: @Thang, @Nam
============================================================ */
-- [RQ03]
DECLARE @Thang_R3 INT = 5;
DECLARE @Nam_R3   INT = 2026;

SELECT
    hd.MaHD,
    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten    AS HoTen,
    sv.MaPHG,
    p.MaKV,
    hd.Thang,
    hd.Nam,
    hd.TienPhong,
    hd.TienDien,
    hd.TienNuoc,
    hd.TongTien,
    hd.TrangThaiHD,
    hd.NgayHH,
    ISNULL(tt.NgayTT, N'Chưa TT')  AS NgayThanhToan,
    ISNULL(tt.SoTien, 0)           AS SoTienDaThu
FROM HOADON    hd
JOIN SINHVIEN  sv ON hd.MSSV  = sv.MSSV
JOIN PHONG     p  ON sv.MaPHG = p.MaPHG
LEFT JOIN THANHTOAN tt ON tt.MaHoaDon = hd.MaHD
WHERE hd.Thang = @Thang_R3
  AND hd.Nam   = @Nam_R3
ORDER BY p.MaKV, sv.MaPHG, hd.TrangThaiHD;
GO

/* ============================================================
   RQ04: DOANH THU THEO NĂM — DỮ LIỆU BIỂU ĐỒ
   Sử dụng VIEW VW_BIEU_DO_DOANH_THU_QUY
============================================================ */
-- [RQ04a] Doanh thu từng tháng trong năm (cho line chart)
DECLARE @Nam_R4 INT = 2025;
SELECT
    Thang,
    Nam,
    DoanhThuThucThu,
    TongTienPhaiThu,
    TongChuaThu,
    TyLeThuDuoc_Pct
FROM VW_DOANH_THU_THANG
WHERE Nam = @Nam_R4
ORDER BY Thang;
GO

-- [RQ04b] Doanh thu theo quý (cho bar chart)
SELECT * FROM VW_BIEU_DO_DOANH_THU_QUY ORDER BY Nam, SoQuy;
GO

/* ============================================================
   RQ05: DANH SÁCH HÓA ĐƠN QUÁ HẠN — GỬI PHÒNG ĐÀO TẠO (BR-06)
============================================================ */
-- [RQ05] SV quá hạn > 10 ngày → cần khóa MSSV
SELECT
    MSSV,
    HoTen,
    EmailEdu,
    SDT,
    MaPHG,
    SoHoaDonNo,
    TongTienNo,
    SoNgayQuaHanLonNhat,
    DanhSachMaHD,
    N'CẦN GỬI PHÒNG ĐÀO TẠO ĐỂ KHÓA MSSV' AS HanhDong
FROM VW_TOP_SV_NO_HOA_DON
WHERE SoNgayQuaHanLonNhat > 10
ORDER BY SoNgayQuaHanLonNhat DESC, TongTienNo DESC;
GO

/* ============================================================
   RQ06: TÌNH TRẠNG PHÒNG CHI TIẾT (danh sách từng phòng)
============================================================ */
-- [RQ06]
SELECT
    pt.MaKV,
    pt.TenKV,
    pt.MaPHG,
    pt.GioiTinh,
    pt.SucChua,
    pt.SoLuongHienTai,
    pt.SoChoTrong,
    pt.TyLeLapDay_Pct,
    pt.TrangThaiPHG,
    -- Danh sách MSSV trong phòng (STRING_AGG)
    ISNULL(
        (SELECT STRING_AGG(sv.MSSV, ', ')
         FROM SINHVIEN sv
         WHERE sv.MaPHG = pt.MaPHG AND sv.TrangThai = 'ACTIVE'),
        N'(Trống)'
    )                                AS DanhSachMSSV
FROM VW_PHONG_TONG_QUAN pt
ORDER BY pt.MaKV, pt.MaPHG;
GO

/* ============================================================
   RQ07: LỊCH SỬ LƯU TRÚ CỦA MỘT SINH VIÊN
   Tham số: @MSSV_Filter
============================================================ */
-- [RQ07]
DECLARE @MSSV_R7 VARCHAR(20) = '2151060001';

SELECT
    lt.MaLT,
    lt.MaPHG,
    kv.TenKV,
    lt.NgayVao,
    lt.NgayRoi,
    lt.TrangThai,
    lt.SoNgayLuuTru,
    hd.MaHD        AS MaHopDong,
    hd.TrangThaiHD
FROM VW_LUUTRU_LICH_SU lt
JOIN KHUVUC kv ON lt.MaKV = kv.MaKV
LEFT JOIN HOPDONG hd ON hd.MSSV  = lt.MSSV
                     AND hd.MaPHG = lt.MaPHG
WHERE lt.MSSV = @MSSV_R7
ORDER BY lt.NgayVao DESC;
GO

/* ============================================================
   RQ08: SỰ CỐ THEO MỨC ĐỘ VÀ TRẠNG THÁI (báo cáo sự cố)
============================================================ */
-- [RQ08a] Tổng hợp theo mức độ
SELECT
    MucDo,
    COUNT(*) FILTER (WHERE TrangThaiSC = 'PENDING')    AS SoPending,
    COUNT(*) FILTER (WHERE TrangThaiSC = 'PROCESSING') AS SoProcessing,
    COUNT(*) FILTER (WHERE TrangThaiSC = 'DONE')       AS SoDone,
    COUNT(*)                                           AS Tong
FROM SUCO
GROUP BY MucDo
ORDER BY MucDo DESC;  -- URGENT trước
GO

-- [RQ08b] Chi tiết sự cố chưa xử lý
SELECT * FROM VW_SUCO_CHUA_XU_LY
ORDER BY ThuTuUuTien, NgayBC ASC;
GO

/* ============================================================
   RQ09: PHÂN TÍCH ĐƠN ĐĂNG KÝ THEO ĐỢT
============================================================ */
-- [RQ09]
SELECT
    YEAR(NgayDK)                        AS Nam,
    MONTH(NgayDK)                       AS ThangDK,
    COUNT(*)                            AS TongDon,
    COUNT(CASE WHEN TrangThaiDK = 'APPROVED' THEN 1 END) AS SoDuyet,
    COUNT(CASE WHEN TrangThaiDK = 'REJECTED' THEN 1 END) AS SoTuChoi,
    COUNT(CASE WHEN TrangThaiDK = 'PENDING'  THEN 1 END) AS SoChoXuLy,
    CAST(
        COUNT(CASE WHEN TrangThaiDK = 'APPROVED' THEN 1 END) * 100.0
        / NULLIF(COUNT(*), 0) AS DECIMAL(5,1)
    )                                   AS TyLeDuyet_Pct,
    AVG(DiemUT)                         AS DiemUTTrungBinh
FROM DONDANGKY
GROUP BY YEAR(NgayDK), MONTH(NgayDK)
ORDER BY Nam DESC, ThangDK DESC;
GO

/* ============================================================
   RQ10: THỐNG KÊ SV THEO TỈNH (phục vụ xét ưu tiên khoảng cách)
============================================================ */
-- [RQ10]
SELECT
    sv.DiaChi_Tinh,
    COUNT(*)                            AS TongSV,
    COUNT(CASE WHEN sv.MaLoaiUT = 'DISTANT' THEN 1 END) AS SVUuTienTinhXa,
    COUNT(CASE WHEN sv.TrangThai = 'ACTIVE' THEN 1 END) AS SVDangO,
    ut.DiemUT                           AS DiemUuTien
FROM SINHVIEN sv
LEFT JOIN DOITUONGUUTIEN ut ON sv.MaLoaiUT = ut.MaLoaiUT
WHERE sv.DiaChi_Tinh IS NOT NULL
GROUP BY sv.DiaChi_Tinh, ut.DiemUT
ORDER BY TongSV DESC;
GO

/* ============================================================
   RQ11: SO SÁNH DOANH THU THÁNG NÀY vs THÁNG TRƯỚC
============================================================ */
-- [RQ11]
DECLARE @ThangHienTai INT = MONTH(GETDATE());
DECLARE @NamHienTai   INT = YEAR(GETDATE());
DECLARE @ThangTruoc   INT = CASE WHEN @ThangHienTai = 1 THEN 12 ELSE @ThangHienTai - 1 END;
DECLARE @NamTruoc     INT = CASE WHEN @ThangHienTai = 1 THEN @NamHienTai - 1 ELSE @NamHienTai END;

SELECT
    v1.Thang                            AS ThangHienTai,
    v1.Nam                              AS NamHienTai,
    v1.DoanhThuThucThu                  AS DoanhThuThangNay,
    v2.DoanhThuThucThu                  AS DoanhThuThangTruoc,
    v1.DoanhThuThucThu - v2.DoanhThuThucThu AS ChenhLech,
    CAST(
        CASE WHEN v2.DoanhThuThucThu = 0 THEN 0
             ELSE (v1.DoanhThuThucThu - v2.DoanhThuThucThu) * 100.0 / v2.DoanhThuThucThu
        END AS DECIMAL(6,2)
    )                                   AS TangTruong_Pct,
    v1.TyLeThuDuoc_Pct                  AS TyLeThuThangNay
FROM VW_DOANH_THU_THANG v1
LEFT JOIN VW_DOANH_THU_THANG v2
    ON v2.Thang = @ThangTruoc AND v2.Nam = @NamTruoc
WHERE v1.Thang = @ThangHienTai AND v1.Nam = @NamHienTai;
GO

/* ============================================================
   RQ12: SV SẮP HẾT HẠN HỢP ĐỒNG (cần gia hạn trong 30 ngày)
   Business Rule BR-07: SV đang lưu trú được ưu tiên gia hạn trước 1 tháng
============================================================ */
-- [RQ12]
SELECT
    hd.MaHD,
    hd.MSSV,
    sv.HoLot + N' ' + sv.Ten        AS HoTen,
    sv.EmailEdu,
    sv.MaPHG,
    hd.NgayBD,
    hd.NgayKT,
    DATEDIFF(DAY, GETDATE(), hd.NgayKT) AS SoNgayConLai,
    hd.TrangThaiHD,
    CASE
        WHEN DATEDIFF(DAY, GETDATE(), hd.NgayKT) <= 7  THEN N'⚠️ Rất gấp (≤7 ngày)'
        WHEN DATEDIFF(DAY, GETDATE(), hd.NgayKT) <= 14 THEN N'Gấp (≤14 ngày)'
        WHEN DATEDIFF(DAY, GETDATE(), hd.NgayKT) <= 30 THEN N'Sắp hết hạn (≤30 ngày)'
    END                              AS MucUrgency
FROM HOPDONG hd
JOIN SINHVIEN sv ON hd.MSSV = sv.MSSV
WHERE hd.TrangThaiHD = 'ACTIVE'
  AND DATEDIFF(DAY, GETDATE(), hd.NgayKT) BETWEEN 0 AND 30
ORDER BY SoNgayConLai ASC;
GO

PRINT '=== DMIS REPORT QUERIES — 12 Queries sẵn sàng sử dụng ===';
GO
