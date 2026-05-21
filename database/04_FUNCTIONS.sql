/* ============================================================
   DMIS DATABASE v3.0 — 04_FUNCTIONS.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM

   MỤC ĐÍCH: Định nghĩa các hàm (User-Defined Functions) phục vụ
   tính toán nghiệp vụ và validate dữ liệu.

   DANH SÁCH:
   1. fn_TinhDiemUuTien       — Tính điểm ưu tiên từ mã loại UT
   2. fn_KiemTraEmailHopLe    — Validate email @ou.edu.vn
   3. fn_DemSVTrongPhong      — Đếm SV ACTIVE trong một phòng
   4. fn_PhongConCho           — Kiểm tra phòng còn chỗ không
   5. fn_GetPhongPhuHopChoSV  — Tìm phòng phù hợp theo giới tính
   6. fn_TinhTienDien          — Tính tiền điện từ số kWh
   7. fn_TinhTienNuoc          — Tính tiền nước từ số m³
   8. fn_LayTinhTuDiaChi       — Trích tỉnh từ chuỗi địa chỉ
   9. fn_KiemTraHopDongHoatDong — Kiểm tra SV có HĐ ACTIVE không
   10. fn_GetMaHoaDonMoi       — Sinh mã HĐ mới tự động
============================================================ */

USE DMIS_database;
GO
DROP FUNCTION IF EXISTS dbo.fn_TinhDiemUuTien;
DROP FUNCTION IF EXISTS dbo.fn_KiemTraEmailHopLe;
DROP FUNCTION IF EXISTS dbo.fn_DemSVTrongPhong;
DROP FUNCTION IF EXISTS dbo.fn_PhongConCho;
DROP FUNCTION IF EXISTS dbo.fn_GetPhongPhuHopChoSV;
DROP FUNCTION IF EXISTS dbo.fn_TinhTienDien;
DROP FUNCTION IF EXISTS dbo.fn_TinhTienNuoc;
DROP FUNCTION IF EXISTS dbo.fn_KiemTraHopDongHoatDong;
DROP FUNCTION IF EXISTS dbo.fn_GetMaHoaDonMoi;
DROP FUNCTION IF EXISTS dbo.fn_GetTongNoHoaDon;
GO
/* ============================================================
   FUNCTION 1: fn_TinhDiemUuTien
   Input : @MaLoaiUT VARCHAR(20)
   Output: Điểm ưu tiên (FLOAT)
   Dùng bởi: DangKyService, sp_XetDuyetDonDangKy
============================================================ */
CREATE OR ALTER FUNCTION fn_TinhDiemUuTien
(
    @MaLoaiUT VARCHAR(20)
)
RETURNS FLOAT
AS
BEGIN
    DECLARE @DiemUT FLOAT = 0;

    SELECT @DiemUT = DiemUT
    FROM DOITUONGUUTIEN
    WHERE MaLoaiUT = @MaLoaiUT;

    RETURN ISNULL(@DiemUT, 0);
END;
GO

-- Test: SELECT dbo.fn_TinhDiemUuTien('POOR');   -- 10
-- Test: SELECT dbo.fn_TinhDiemUuTien('NORMAL'); -- 0


/* ============================================================
   FUNCTION 2: fn_KiemTraEmailHopLe
   Input : @Email VARCHAR(100)
   Output: 1 = hợp lệ, 0 = không hợp lệ
   Business Rule BR-10: Email phải đúng định dạng @ou.edu.vn
============================================================ */
CREATE OR ALTER FUNCTION fn_KiemTraEmailHopLe
(
    @Email VARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    DECLARE @KetQua BIT = 0;

    -- Kiểm tra kết thúc bằng @ou.edu.vn
    IF @Email LIKE '%@ou.edu.vn'
       AND LEN(@Email) > LEN('@ou.edu.vn')  -- Phải có phần trước @
       AND @Email NOT LIKE '%@%@%'           -- Không được có 2 dấu @
       AND @Email NOT LIKE '% %'            -- Không được có khoảng trắng
        SET @KetQua = 1;

    RETURN @KetQua;
END;
GO

-- Test: SELECT dbo.fn_KiemTraEmailHopLe('2200001@ou.edu.vn'); -- 1
-- Test: SELECT dbo.fn_KiemTraEmailHopLe('test@gmail.com');    -- 0


/* ============================================================
   FUNCTION 3: fn_DemSVTrongPhong
   Input : @MaPHG VARCHAR(20)
   Output: Số SV đang ACTIVE trong phòng
   Dùng để đối chiếu với SoLuongHienTai (data integrity)
============================================================ */
CREATE OR ALTER FUNCTION fn_DemSVTrongPhong
(
    @MaPHG VARCHAR(20)
)
RETURNS INT
AS
BEGIN
    DECLARE @SoLuong INT;

    SELECT @SoLuong = COUNT(*)
    FROM SINHVIEN
    WHERE MaPHG    = @MaPHG
      AND TrangThai = 'ACTIVE';

    RETURN ISNULL(@SoLuong, 0);
END;
GO

-- Test: SELECT dbo.fn_DemSVTrongPhong('A101');


/* ============================================================
   FUNCTION 4: fn_PhongConCho
   Input : @MaPHG VARCHAR(20)
   Output: 1 = còn chỗ, 0 = đầy hoặc bảo trì
   Business Rule BR-03: SoLuongHienTai < SucChua
============================================================ */
CREATE OR ALTER FUNCTION fn_PhongConCho
(
    @MaPHG VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    DECLARE @ConCho BIT = 0;

    SELECT @ConCho =
        CASE WHEN SoLuongHienTai < SucChua
                  AND TrangThaiPHG = 'AVAILABLE'
             THEN 1 ELSE 0
        END
    FROM PHONG
    WHERE MaPHG = @MaPHG;

    RETURN ISNULL(@ConCho, 0);
END;
GO


/* ============================================================
   FUNCTION 5: fn_GetPhongPhuHopChoSV
   Input : @MSSV VARCHAR(20)
   Output: MaPHG phù hợp (theo giới tính, còn chỗ)
   Business Rule BR-01, BR-02, BR-03
   Trả về NULL nếu không có phòng phù hợp
============================================================ */
CREATE OR ALTER FUNCTION fn_GetPhongPhuHopChoSV
(
    @MSSV VARCHAR(20)
)
RETURNS VARCHAR(20)
AS
BEGIN
    DECLARE @GioiTinh VARCHAR(10);
    DECLARE @MaKV     VARCHAR(10);
    DECLARE @MaPHG    VARCHAR(20);

    -- Lấy giới tính SV
    SELECT @GioiTinh = GioiTinh
    FROM SINHVIEN
    WHERE MSSV = @MSSV;

    -- BR-02: Nam → Khu A, Nữ → Khu B
    SET @MaKV = CASE @GioiTinh WHEN 'Nam' THEN 'A' ELSE 'B' END;

    -- BR-03: Chọn phòng còn chỗ, sắp xếp theo số chỗ còn lại ít nhất
    -- (ưu tiên lấp đầy phòng trước)
    SELECT TOP 1 @MaPHG = p.MaPHG
    FROM PHONG p
    WHERE p.MaKV         = @MaKV
      AND p.TrangThaiPHG = 'AVAILABLE'
      AND p.SoLuongHienTai < p.SucChua
    ORDER BY (p.SucChua - p.SoLuongHienTai) ASC; -- Lấy phòng gần đầy nhất

    RETURN @MaPHG;
END;
GO

-- Test: SELECT dbo.fn_GetPhongPhuHopChoSV('2551060010');


/* ============================================================
   FUNCTION 6: fn_TinhTienDien
   Input : @SoKwh DECIMAL(10,2) — số kWh tiêu thụ
           @DonGia DECIMAL(12,2) — đơn giá (mặc định 3500đ/kWh)
   Output: Thành tiền điện
   Dùng bởi: sp_SinhHoaDonThang, FrmNhapChiSo
============================================================ */
CREATE OR ALTER FUNCTION fn_TinhTienDien
(
    @SoKwh  DECIMAL(10,2),
    @DonGia DECIMAL(12,2) = 3500
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN ISNULL(@SoKwh, 0) * ISNULL(@DonGia, 3500);
END;
GO

-- Test: SELECT dbo.fn_TinhTienDien(25, DEFAULT); -- 87500


/* ============================================================
   FUNCTION 7: fn_TinhTienNuoc
   Input : @SoM3   DECIMAL(10,2) — số m³ tiêu thụ
           @DonGia DECIMAL(12,2) — đơn giá (mặc định 15000đ/m³)
   Output: Thành tiền nước
============================================================ */
CREATE OR ALTER FUNCTION fn_TinhTienNuoc
(
    @SoM3   DECIMAL(10,2),
    @DonGia DECIMAL(12,2) = 15000
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN ISNULL(@SoM3, 0) * ISNULL(@DonGia, 15000);
END;
GO

-- Test: SELECT dbo.fn_TinhTienNuoc(3.5, DEFAULT); -- 52500


/* ============================================================
   FUNCTION 8: fn_KiemTraHopDongHoatDong
   Input : @MSSV VARCHAR(20)
   Output: 1 = có HĐ ACTIVE, 0 = không
   Business Rule BR-05: Chỉ SV đã ký HĐ mới được lưu trú
============================================================ */
CREATE OR ALTER FUNCTION fn_KiemTraHopDongHoatDong
(
    @MSSV VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    DECLARE @CoHopDong BIT = 0;

    IF EXISTS (
        SELECT 1 FROM HOPDONG
        WHERE MSSV        = @MSSV
          AND TrangThaiHD = 'ACTIVE'
          AND NgayKT      >= CAST(GETDATE() AS DATE)
    )
        SET @CoHopDong = 1;

    RETURN @CoHopDong;
END;
GO



/* ============================================================
   FUNCTION 9: fn_GetMaHoaDonMoi
   Input : @MSSV VARCHAR(20), @Thang INT, @Nam INT
   Output: Chuỗi mã hóa đơn định dạng HD[YY][MM][MSSV]
   Đảm bảo không trùng với ràng buộc UNIQUE (MSSV, Thang, Nam)
============================================================ */
CREATE OR ALTER FUNCTION fn_GetMaHoaDonMoi
(
    @MSSV  VARCHAR(20),
    @Thang INT,
    @Nam   INT
)
RETURNS VARCHAR(30)
AS
BEGIN
    DECLARE @MaHD VARCHAR(30);

    -- Format: HD + 2 số năm + 2 số tháng + MSSV
    -- Ví dụ: HD260501_2151060001
    SET @MaHD = 'HD'
              + RIGHT(CAST(@Nam AS VARCHAR(4)), 2)
              + RIGHT('0' + CAST(@Thang AS VARCHAR(2)), 2)
              + '_' + @MSSV;

    RETURN @MaHD;
END;
GO



/* ============================================================
   FUNCTION 10: fn_GetTongNoHoaDon
   Input : @MSSV VARCHAR(20)
   Output: Tổng số tiền hóa đơn còn nợ (UNPAID + OVERDUE)
   Dùng bởi: Dashboard SV, cảnh báo nợ
============================================================ */
CREATE OR ALTER FUNCTION fn_GetTongNoHoaDon
(
    @MSSV VARCHAR(20)
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @TongNo DECIMAL(15,2) = 0;

    SELECT @TongNo = ISNULL(SUM(TongTien), 0)
    FROM HOADON
    WHERE MSSV        = @MSSV
      AND TrangThaiHD IN ('UNPAID', 'OVERDUE');

    RETURN @TongNo;
END;
GO

-- Test: SELECT dbo.fn_GetTongNoHoaDon('2151060008');


/* ============================================================
   KIỂM TRA: Liệt kê tất cả Functions vừa tạo
============================================================ */
SELECT
    ROUTINE_NAME        AS TenFunction,
    ROUTINE_TYPE        AS LoaiRoutine,
    DATA_TYPE           AS KieuTraVe
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_CATALOG = 'DMIS_database'
  AND ROUTINE_TYPE    = 'FUNCTION'
ORDER BY ROUTINE_NAME;
GO

PRINT 'FILE 04_FUNCTIONS.sql — Tạo 10 Function hoàn tất.';
GO
