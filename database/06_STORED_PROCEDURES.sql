/* ============================================================
   DMIS DATABASE v3.0 — 06_STORED_PROCEDURES.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM

   MỤC ĐÍCH: Đóng gói các nghiệp vụ phức tạp thành Stored Procedure,
   cải thiện bảo mật (không expose SQL thuần), tái sử dụng logic,
   và cho phép kiểm soát Transaction ở tầng DB.

   DANH SÁCH:
   SP01: sp_DangKyKTX              — SV nộp đơn đăng ký
   SP02: sp_XetDuyetDonDangKy      — Admin duyệt/từ chối đơn
   SP03: sp_PhanPhongChoSV         — Phân phòng tự động (có Transaction)
   SP04: sp_TaoHopDong             — Tạo hợp đồng lưu trú mới
   SP05: sp_SinhHoaDonThang        — Sinh hóa đơn hàng tháng (batch)
   SP06: sp_ThanhToanHoaDon        — Ghi nhận thanh toán
   SP07: sp_KiemTraVaCapNhatQuaHan — Cập nhật OVERDUE và cảnh báo
   SP08: sp_XuLyTraPhong           — Xử lý đơn trả phòng
   SP09: sp_DuyetTamVang           — Admin duyệt/từ chối tạm vắng
   SP10: sp_BaoCaoTongHop          — Báo cáo tổng hợp cho Admin
============================================================ */

USE DMIS_database;
GO

DROP PROCEDURE IF EXISTS sp_DangKyKTX;
DROP PROCEDURE IF EXISTS sp_XetDuyetDonDangKy;
DROP PROCEDURE IF EXISTS sp_PhanPhongChoSV;
DROP PROCEDURE IF EXISTS sp_TaoHopDong;
DROP PROCEDURE IF EXISTS sp_SinhHoaDonThang;
DROP PROCEDURE IF EXISTS sp_ThanhToanHoaDon;
DROP PROCEDURE IF EXISTS sp_KiemTraVaCapNhatQuaHan;
DROP PROCEDURE IF EXISTS sp_XuLyTraPhong;
DROP PROCEDURE IF EXISTS sp_DuyetTamVang;
DROP PROCEDURE IF EXISTS sp_BaoCaoTongHop;
GO

USE DMIS_database;
GO
/* ============================================================
   SP01: sp_DangKyKTX
   Mục đích: Sinh viên nộp đơn đăng ký KTX trực tuyến.
   Input   : MSSV, MaLoaiUT, MinhChung
   Output  : MaDK vừa tạo (OUTPUT param) + result message
   BR-08   : Kiểm tra không trùng đơn PENDING cùng MSSV
   BR-10   : Email phải đúng định dạng @ou.edu.vn
============================================================ */
CREATE OR ALTER PROCEDURE sp_DangKyKTX
    @MSSV       VARCHAR(20),
    @MaLoaiUT   VARCHAR(20) = 'NORMAL',
    @MinhChung  NVARCHAR(255) = NULL,
    @MaDK_OUT   VARCHAR(20)   OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Kiểm tra SV tồn tại
    IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MSSV = @MSSV)
    BEGIN
        RAISERROR(N'[SP01-E01] Sinh viên %s không tồn tại trong hệ thống.', 16, 1, @MSSV);
        SET @MaDK_OUT = NULL;
        RETURN;
    END;

    -- 2. BR-10: Kiểm tra email hợp lệ
    IF (SELECT dbo.fn_KiemTraEmailHopLe(EmailEdu) FROM SINHVIEN WHERE MSSV = @MSSV) = 0
    BEGIN
        RAISERROR(N'[BR-10] Email sinh viên không đúng định dạng @ou.edu.vn.', 16, 1);
        SET @MaDK_OUT = NULL;
        RETURN;
    END;

    -- 3. BR-08: Kiểm tra không có đơn PENDING
    IF EXISTS (
        SELECT 1 FROM DONDANGKY
        WHERE MSSV = @MSSV AND TrangThaiDK = 'PENDING'
    )
    BEGIN
        RAISERROR(N'[BR-08] Sinh viên %s đã có đơn đăng ký đang chờ duyệt.', 16, 1, @MSSV);
        SET @MaDK_OUT = NULL;
        RETURN;
    END;

    -- 4. Kiểm tra SV chưa đang ở (có MaPHG rồi thì không đăng ký lại)
    DECLARE @MaPHGHienTai VARCHAR(20);
    SELECT @MaPHGHienTai = MaPHG FROM SINHVIEN WHERE MSSV = @MSSV;
    IF @MaPHGHienTai IS NOT NULL
    BEGIN
        RAISERROR(N'[SP01-E02] Sinh viên %s đang cư trú tại phòng %s, không cần đăng ký lại.', 16, 1, @MSSV, @MaPHGHienTai);
        SET @MaDK_OUT = NULL;
        RETURN;
    END;

    -- 5. Tính điểm ưu tiên
    DECLARE @DiemUT FLOAT = dbo.fn_TinhDiemUuTien(@MaLoaiUT);

    -- 6. Sinh mã đơn đăng ký
    DECLARE @MaDK VARCHAR(20);
    SET @MaDK = 'DK' + FORMAT(GETDATE(), 'yyyyMMddHHmmss') + '_' + RIGHT(@MSSV, 4);

    -- 7. INSERT đơn đăng ký
    INSERT INTO DONDANGKY (MaDK, MSSV, NgayDK, DiemUT, MinhChung, TrangThaiDK, CreatedAt)
    VALUES (@MaDK, @MSSV, CAST(GETDATE() AS DATE), @DiemUT, @MinhChung, 'PENDING', GETDATE());

    -- 8. Cập nhật MaLoaiUT cho SV nếu thay đổi
    UPDATE SINHVIEN SET MaLoaiUT = @MaLoaiUT WHERE MSSV = @MSSV;

    SET @MaDK_OUT = @MaDK;
    PRINT N'[SP01-OK] Đơn đăng ký ' + @MaDK + N' đã được tạo thành công.';
END;
GO


/* ============================================================
   SP02: sp_PhanPhongChoSV
   Mục đích: Phân phòng tự động cho SV sau khi đơn được duyệt.
   Input   : MSSV
   Output  : @KetQua_OUT — 'OK:MaPHG' hoặc 'LOI:...'
   BR-01,02,03 áp dụng đầy đủ. Dùng Transaction để rollback an toàn.
============================================================ */
CREATE OR ALTER PROCEDURE sp_PhanPhongChoSV
    @MSSV        VARCHAR(20),
    @KetQua_OUT  VARCHAR(100) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @GioiTinh   VARCHAR(10);
    DECLARE @MaKV       VARCHAR(10);
    DECLARE @MaPHG      VARCHAR(20);

    -- Lấy giới tính SV
    SELECT @GioiTinh = GioiTinh FROM SINHVIEN WHERE MSSV = @MSSV;

    IF @GioiTinh IS NULL
    BEGIN
        SET @KetQua_OUT = 'LOI: Không tìm thấy sinh viên ' + @MSSV;
        RETURN;
    END;

    -- BR-01: Kiểm tra SV chưa có phòng
    IF EXISTS (SELECT 1 FROM SINHVIEN WHERE MSSV = @MSSV AND MaPHG IS NOT NULL)
    BEGIN
        SET @KetQua_OUT = 'LOI: Sinh viên ' + @MSSV + ' đã được phân phòng rồi.';
        RETURN;
    END;

    -- BR-02: Xác định khu vực
    SET @MaKV = CASE @GioiTinh WHEN 'Nam' THEN 'A' ELSE 'B' END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Tìm phòng phù hợp (lock row để tránh race condition)
        SELECT TOP 1 @MaPHG = MaPHG
        FROM PHONG WITH (UPDLOCK, ROWLOCK)
        WHERE MaKV         = @MaKV
          AND TrangThaiPHG = 'AVAILABLE'
          AND SoLuongHienTai < SucChua
        ORDER BY (SucChua - SoLuongHienTai) ASC;

        IF @MaPHG IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            SET @KetQua_OUT = 'LOI: Không còn phòng trống tại Khu ' + @MaKV + ' phù hợp.';
            RETURN;
        END;

        -- Cập nhật SV — gán phòng
        UPDATE SINHVIEN SET MaPHG = @MaPHG WHERE MSSV = @MSSV;

        -- Tăng SoLuongHienTai của phòng
        UPDATE PHONG
        SET SoLuongHienTai = SoLuongHienTai + 1
        WHERE MaPHG = @MaPHG;

        -- Trigger TR02 sẽ tự cập nhật TrangThaiPHG

        COMMIT TRANSACTION;

        SET @KetQua_OUT = 'OK:' + @MaPHG;
        PRINT N'[SP03-OK] Sinh viên ' + @MSSV + N' đã được phân vào phòng ' + @MaPHG;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @KetQua_OUT = 'LOI: ' + ERROR_MESSAGE();
    END CATCH;
END;
GO

/* ============================================================
   SP03: sp_XetDuyetDonDangKy
   Mục đích: Admin xét duyệt đơn đăng ký (APPROVED / REJECTED).
   Input   : MaDK, KetQua ('APPROVED' | 'REJECTED'), LyDoTuChoi
   BR-04   : Sau khi duyệt → gọi sp_PhanPhongChoSV tự động
============================================================ */
CREATE OR ALTER PROCEDURE sp_XetDuyetDonDangKy
    @MaDK        VARCHAR(20),
    @KetQua      VARCHAR(20),   -- 'APPROVED' hoặc 'REJECTED'
    @LyDoTuChoi  NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate input
    IF @KetQua NOT IN ('APPROVED', 'REJECTED')
    BEGIN
        RAISERROR(N'[SP02-E01] KetQua phải là APPROVED hoặc REJECTED.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM DONDANGKY WHERE MaDK = @MaDK AND TrangThaiDK = 'PENDING')
    BEGIN
        RAISERROR(N'[SP02-E02] Đơn %s không tồn tại hoặc đã được xử lý.', 16, 1, @MaDK);
        RETURN;
    END;

    DECLARE @MSSV VARCHAR(20);
    SELECT @MSSV = MSSV FROM DONDANGKY WHERE MaDK = @MaDK;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Cập nhật trạng thái đơn
        UPDATE DONDANGKY
        SET TrangThaiDK = @KetQua
        WHERE MaDK = @MaDK;

        IF @KetQua = 'APPROVED'
        BEGIN
            -- Tự động phân phòng sau khi duyệt
            DECLARE @KetQuaPhanPhong VARCHAR(100);
            EXEC sp_PhanPhongChoSV @MSSV = @MSSV, @KetQua_OUT = @KetQuaPhanPhong OUTPUT;

            IF LEFT(@KetQuaPhanPhong, 3) = 'LOI'
            BEGIN
                ROLLBACK TRANSACTION;
                RAISERROR(N'[SP02-E03] Duyệt thành công nhưng phân phòng thất bại: %s', 16, 1, @KetQuaPhanPhong);
                RETURN;
            END;

            PRINT N'[SP02-OK] Đơn ' + @MaDK + N' đã được DUYỆT. ' + @KetQuaPhanPhong;
        END
        ELSE
        BEGIN
            PRINT N'[SP02-OK] Đơn ' + @MaDK + N' đã bị TỪ CHỐI. Lý do: ' + ISNULL(@LyDoTuChoi, N'Không đủ điều kiện');
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrMsg NVARCHAR(500) = ERROR_MESSAGE();
        RAISERROR(N'[SP02-ERR] %s', 16, 1, @ErrMsg);
    END CATCH;
END;
GO


/* ============================================================
   SP04: sp_TaoHopDong
   Mục đích: Tạo hợp đồng lưu trú cho SV sau khi đã phân phòng.
   Input   : MSSV, NgayBD, NgayKT, MucPhi, DieuKhoan
   BR-05   : Chỉ SV đã có phòng mới được tạo hợp đồng
============================================================ */
CREATE OR ALTER PROCEDURE sp_TaoHopDong
    @MSSV       VARCHAR(20),
    @NgayBD     DATE,
    @NgayKT     DATE,
    @MucPhi     DECIMAL(12,2) = 500000,
    @DieuKhoan  NVARCHAR(MAX) = NULL,
    @MaHD_OUT   VARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MucPhi IS NULL OR @MucPhi <= 0
        SET @MucPhi = 500000;

    DECLARE @MaPHG VARCHAR(20);
    SELECT @MaPHG = MaPHG FROM SINHVIEN WHERE MSSV = @MSSV;

    IF @MaPHG IS NULL
    BEGIN
        RAISERROR(N'[BR-05] SV %s chưa được phân phòng, không thể tạo hợp đồng.', 16, 1, @MSSV);
        SET @MaHD_OUT = NULL;
        RETURN;
    END;

    IF @NgayKT <= @NgayBD
    BEGIN
        RAISERROR(N'[SP04-E01] NgayKT phải sau NgayBD.', 16, 1);
        SET @MaHD_OUT = NULL;
        RETURN;
    END;

    IF EXISTS (
        SELECT 1 FROM HOPDONG
        WHERE MSSV = @MSSV AND TrangThaiHD = 'ACTIVE'
    )
    BEGIN
        RAISERROR(N'[SP04-E02] SV %s đang có hợp đồng ACTIVE. Không tạo trùng.', 16, 1, @MSSV);
        SET @MaHD_OUT = NULL;
        RETURN;
    END;

    DECLARE @MaHD VARCHAR(20);
    SET @MaHD = 'HD' + FORMAT(GETDATE(), 'yyyyMMddHHmmss') + '_' + RIGHT(@MSSV, 6);

    INSERT INTO HOPDONG
    (
        MaHD, MSSV, MaPHG, NgayBD, NgayKT,
        MucPhi, DieuKhoan, TrangThaiHD, CreatedAt
    )
    VALUES
    (
        @MaHD, @MSSV, @MaPHG, @NgayBD, @NgayKT,
        @MucPhi, @DieuKhoan, 'ACTIVE', GETDATE()
    );

    SET @MaHD_OUT = @MaHD;
END;
GO
/* ============================================================
   SP05: sp_SinhHoaDonThang
   Mục đích: Sinh hàng loạt hóa đơn tháng cho TẤT CẢ SV ACTIVE.
   Input   : @Thang, @Nam, @MucPhiPhong, @DonGiaDien, @DonGiaNuoc
   ⚠️ KHÔNG gán TongTien — đây là computed column (SQL Server tự tính)
============================================================ */
CREATE OR ALTER PROCEDURE sp_SinhHoaDonThang
    @Thang       INT,
    @Nam         INT,
    @MucPhiPhong DECIMAL(12,2) = 550000,
    @DonGiaDien  DECIMAL(12,2) = 3500,
    @DonGiaNuoc  DECIMAL(12,2) = 15000,
    @NgayHH      DATE = NULL   -- Ngày hết hạn thanh toán
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate tháng/năm
    IF @Thang NOT BETWEEN 1 AND 12
    BEGIN
        RAISERROR(N'[SP05-E01] Tháng không hợp lệ (%d). Phải từ 1 đến 12.', 16, 1, @Thang);
        RETURN;
    END;

    -- Mặc định NgayHH = ngày 15 của tháng sau
    IF @NgayHH IS NULL
        SET @NgayHH = DATEFROMPARTS(
            CASE WHEN @Thang = 12 THEN @Nam + 1 ELSE @Nam END,
            CASE WHEN @Thang = 12 THEN 1 ELSE @Thang + 1 END,
            15
        );

    DECLARE @SoHDTao   INT = 0;
    DECLARE @SoHDBoQua INT = 0;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Lấy danh sách SV ACTIVE có phòng và HĐ ACTIVE
        -- Bỏ qua các SV đã có HĐ tháng này (UNIQUE constraint backup)
        INSERT INTO HOADON
            (MaHD, MSSV, MaHopDong, Thang, Nam, TienPhong, TienDien, TienNuoc, TrangThaiHD, NgayHH, CreatedAt)
        SELECT
            dbo.fn_GetMaHoaDonMoi(sv.MSSV, @Thang, @Nam),
            sv.MSSV,
            hd.MaHD,    -- MaHopDong từ HĐ ACTIVE
            @Thang,
            @Nam,
            @MucPhiPhong,
            0,          -- TienDien nhập sau khi có chỉ số
            0,          -- TienNuoc nhập sau khi có chỉ số
            -- KHÔNG gán TongTien — SQL Server tự tính (Computed Column)
            'UNPAID',
            @NgayHH,
            GETDATE()
        FROM SINHVIEN sv
        JOIN HOPDONG  hd ON sv.MSSV = hd.MSSV
        WHERE sv.TrangThai  = 'ACTIVE'
          AND sv.MaPHG IS NOT NULL
          AND hd.TrangThaiHD = 'ACTIVE'
          AND NOT EXISTS (
              SELECT 1 FROM HOADON ex
              WHERE ex.MSSV  = sv.MSSV
                AND ex.Thang = @Thang
                AND ex.Nam   = @Nam
          );

        SET @SoHDTao = @@ROWCOUNT;

        COMMIT TRANSACTION;

        -- Đếm SV bị bỏ qua (đã có HĐ)
        SELECT @SoHDBoQua = COUNT(DISTINCT MSSV)
        FROM HOADON
        WHERE Thang = @Thang AND Nam = @Nam;
        SET @SoHDBoQua = @SoHDBoQua - @SoHDTao;

        PRINT N'[SP05-OK] Tháng ' + CAST(@Thang AS VARCHAR) + '/' + CAST(@Nam AS VARCHAR)
            + N': Đã tạo ' + CAST(@SoHDTao AS VARCHAR) + N' hóa đơn.'
            + CASE WHEN @SoHDBoQua > 0
                   THEN N' Bỏ qua ' + CAST(@SoHDBoQua AS VARCHAR) + N' (đã tồn tại).'
                   ELSE '' END;

    END TRY
    BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrMsg NVARCHAR(4000);
    SET @ErrMsg = ERROR_MESSAGE();

    RAISERROR(N'[SP05-ERR] %s', 16, 1, @ErrMsg);
    END CATCH;
END;
GO


/* ============================================================
   SP06: sp_ThanhToanHoaDon
   Mục đích: Ghi nhận sinh viên thanh toán hóa đơn.
   Input   : MSSV, MaHD, SoTien
   Trigger TR03 sẽ tự cập nhật TrangThaiHD → PAID
============================================================ */
CREATE OR ALTER PROCEDURE sp_ThanhToanHoaDon
    @MSSV    VARCHAR(20),
    @MaHD    VARCHAR(20),
    @SoTien  DECIMAL(12,2),
    @MaTT_OUT VARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate hóa đơn thuộc về SV
    IF NOT EXISTS (
        SELECT 1 FROM HOADON
        WHERE MaHD = @MaHD AND MSSV = @MSSV
          AND TrangThaiHD IN ('UNPAID', 'OVERDUE')
    )
    BEGIN
        RAISERROR(N'[SP06-E01] Hóa đơn %s không tồn tại hoặc đã được thanh toán.', 16, 1, @MaHD);
        SET @MaTT_OUT = NULL; RETURN;
    END;

    -- Validate số tiền
    IF @SoTien <= 0
    BEGIN
        RAISERROR(N'[SP06-E02] Số tiền thanh toán phải lớn hơn 0.', 16, 1);
        SET @MaTT_OUT = NULL; RETURN;
    END;

    DECLARE @MaTT VARCHAR(20);
    SET @MaTT = 'TT' + FORMAT(GETDATE(), 'yyyyMMddHHmmss') + '_' + RIGHT(@MSSV, 4);

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO THANHTOAN (MaTT, MSSV, MaHoaDon, SoTien, NgayTT, CreatedAt)
        VALUES (@MaTT, @MSSV, @MaHD, @SoTien, CAST(GETDATE() AS DATE), GETDATE());
        -- Trigger TR03 sẽ tự cập nhật TrangThaiHD = 'PAID'

        COMMIT TRANSACTION;

        SET @MaTT_OUT = @MaTT;
        PRINT N'[SP06-OK] Thanh toán ' + @MaTT + N' ghi nhận thành công.';

    END TRY
   BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrMsg NVARCHAR(4000);
    SET @ErrMsg = ERROR_MESSAGE();

    RAISERROR(N'[SP06-ERR] %s', 16, 1, @ErrMsg);
    END CATCH;
END;
GO


/* ============================================================
   SP07: sp_KiemTraVaCapNhatQuaHan
   Mục đích: Job hàng ngày — cập nhật OVERDUE và lấy danh sách
   SV quá hạn > 10 ngày để gửi Phòng Đào Tạo (BR-06).
   Thường được gọi bởi SQL Server Agent Job hàng ngày lúc 00:00.
============================================================ */
CREATE OR ALTER PROCEDURE sp_KiemTraVaCapNhatQuaHan
AS
BEGIN
    SET NOCOUNT ON;

    -- Bước 1: Cập nhật UNPAID → OVERDUE nếu quá NgayHH
    UPDATE HOADON
    SET TrangThaiHD = 'OVERDUE'
    WHERE TrangThaiHD = 'UNPAID'
      AND NgayHH < CAST(GETDATE() AS DATE);

    DECLARE @SoHDCapNhat INT = @@ROWCOUNT;

    -- Bước 2: Lấy danh sách SV cần gửi Phòng Đào Tạo (BR-06: > 10 ngày)
    SELECT
        sv.MSSV,
        sv.HoLot + N' ' + sv.Ten    AS HoTen,
        sv.EmailEdu,
        sv.MaPHG,
        COUNT(hd.MaHD)              AS SoHoaDonQuaHan,
        SUM(hd.TongTien)            AS TongTienNo,
        MAX(DATEDIFF(DAY, hd.NgayHH, GETDATE())) AS SoNgayQuaHanMax
    FROM SINHVIEN sv
    JOIN HOADON   hd ON sv.MSSV = hd.MSSV
    WHERE hd.TrangThaiHD = 'OVERDUE'
      AND DATEDIFF(DAY, hd.NgayHH, GETDATE()) > 10
    GROUP BY sv.MSSV, sv.HoLot, sv.Ten, sv.EmailEdu, sv.MaPHG
    ORDER BY SoNgayQuaHanMax DESC;

    PRINT N'[SP07-OK] Đã cập nhật ' + CAST(@SoHDCapNhat AS VARCHAR)
        + N' hóa đơn sang OVERDUE. Xem danh sách SV cần xử lý ở trên.';
END;
GO


/* ============================================================
   SP08: sp_XuLyTraPhong
   Mục đích: Admin xử lý đơn trả phòng (APPROVED/REJECTED).
   Nếu APPROVED: Kết thúc HĐ, đóng LUUTRU, giảm SoLuongHienTai.
============================================================ */
CREATE OR ALTER PROCEDURE sp_XuLyTraPhong
    @MSSV    VARCHAR(20),
    @KetQua  VARCHAR(20)  -- 'APPROVED' | 'REJECTED'
AS
BEGIN
    SET NOCOUNT ON;

    IF @KetQua NOT IN ('APPROVED', 'REJECTED')
    BEGIN
        RAISERROR(N'[SP08-E01] KetQua phải là APPROVED hoặc REJECTED.', 16, 1);
        RETURN;
    END;

    DECLARE @MaPHG VARCHAR(20);
    SELECT @MaPHG = MaPHG FROM SINHVIEN WHERE MSSV = @MSSV;

    IF @MaPHG IS NULL
    BEGIN
        RAISERROR(N'[SP08-E02] SV %s không đang ở phòng nào.', 16, 1, @MSSV);
        RETURN;
    END;

    IF @KetQua = 'APPROVED'
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;

            -- Kết thúc hợp đồng ACTIVE
            UPDATE HOPDONG
            SET TrangThaiHD = 'TERMINATED', NgayKT = CAST(GETDATE() AS DATE)
            WHERE MSSV = @MSSV AND TrangThaiHD = 'ACTIVE';

            -- Đóng LUUTRU (Trigger TR07 cũng xử lý, nhưng explicit ở đây rõ hơn)
            UPDATE LUUTRU
            SET NgayRoi = CAST(GETDATE() AS DATE), TrangThai = 'LEFT'
            WHERE MSSV = @MSSV AND TrangThai = 'ACTIVE';

            -- Giảm SoLuongHienTai
            UPDATE PHONG
            SET SoLuongHienTai = SoLuongHienTai - 1
            WHERE MaPHG = @MaPHG AND SoLuongHienTai > 0;

            -- Gỡ phòng khỏi SV, set LEFT
            UPDATE SINHVIEN
            SET MaPHG = NULL, TrangThai = 'LEFT'
            WHERE MSSV = @MSSV;

            COMMIT TRANSACTION;
            PRINT N'[SP08-OK] SV ' + @MSSV + N' đã trả phòng ' + @MaPHG + N' thành công.';

        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;

            DECLARE @ErrMsg NVARCHAR(4000);
            SET @ErrMsg = ERROR_MESSAGE();

            RAISERROR(N'[SP08-ERR] %s', 16, 1, @ErrMsg);
        END CATCH;
    END
    ELSE
    BEGIN
        PRINT N'[SP08-OK] Đơn trả phòng của SV ' + @MSSV + N' đã bị TỪ CHỐI.';
    END;
END;
GO


/* ============================================================
   SP09: sp_DuyetTamVang
   Mục đích: Admin duyệt/từ chối đơn tạm vắng.
   Nếu APPROVED: cập nhật TrangThai SV → TEMPORARY_ABSENT.
============================================================ */
CREATE OR ALTER PROCEDURE sp_DuyetTamVang
    @MaDonTV VARCHAR(20),
    @KetQua  VARCHAR(20)   -- 'APPROVED' | 'REJECTED'
AS
BEGIN
    SET NOCOUNT ON;

    IF @KetQua NOT IN ('APPROVED', 'REJECTED')
    BEGIN
        RAISERROR(N'[SP09-E01] KetQua phải là APPROVED hoặc REJECTED.', 16, 1);
        RETURN;
    END;

    DECLARE @MSSV VARCHAR(20);
    SELECT @MSSV = MSSV FROM TAMVANG WHERE MaDonTV = @MaDonTV AND TrangThai = 'PENDING';

    IF @MSSV IS NULL
    BEGIN
        RAISERROR(N'[SP09-E02] Đơn tạm vắng %s không tồn tại hoặc đã xử lý.', 16, 1, @MaDonTV);
        RETURN;
    END;

    UPDATE TAMVANG SET TrangThai = @KetQua WHERE MaDonTV = @MaDonTV;

    IF @KetQua = 'APPROVED'
    BEGIN
        UPDATE SINHVIEN SET TrangThai = 'TEMPORARY_ABSENT' WHERE MSSV = @MSSV;

        -- Cập nhật bản ghi LUUTRU
        UPDATE LUUTRU SET TrangThai = 'TEMPORARY_ABSENT'
        WHERE MSSV = @MSSV AND TrangThai = 'ACTIVE';

        PRINT N'[SP09-OK] Đơn tạm vắng ' + @MaDonTV + N' đã được DUYỆT cho SV ' + @MSSV;
    END
    ELSE
        PRINT N'[SP09-OK] Đơn tạm vắng ' + @MaDonTV + N' đã bị TỪ CHỐI.';
END;
GO


/* ============================================================
   SP10: sp_BaoCaoTongHop
   Mục đích: Trả về bộ dữ liệu báo cáo tổng hợp cho Admin.
   Input   : @Thang, @Nam (NULL = tất cả các tháng trong năm)
   Output  : 4 result sets:
             1. KPI tổng quan
             2. Doanh thu theo tháng
             3. Thống kê phòng theo khu
             4. Top sự cố chưa xử lý
============================================================ */
CREATE OR ALTER PROCEDURE sp_BaoCaoTongHop
    @Nam   INT,
    @Thang INT = NULL   -- NULL = báo cáo cả năm
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: KPI Tổng quan
    SELECT
        (SELECT COUNT(*) FROM SINHVIEN WHERE TrangThai = 'ACTIVE')          AS TongSVDangO,
        (SELECT COUNT(*) FROM PHONG     WHERE TrangThaiPHG = 'AVAILABLE')   AS SoPhongConTrong,
        (SELECT COUNT(*) FROM PHONG     WHERE TrangThaiPHG = 'FULL')        AS SoPhongDay,
        (SELECT COUNT(*) FROM SUCO      WHERE TrangThaiSC IN ('PENDING','PROCESSING')) AS SuCoChuaXuLy,
        (SELECT COUNT(*) FROM HOADON    WHERE TrangThaiHD = 'OVERDUE')      AS HoaDonQuaHan,
        (SELECT ISNULL(SUM(TongTien),0) FROM HOADON
         WHERE TrangThaiHD = 'PAID'
           AND Nam = @Nam
           AND (@Thang IS NULL OR Thang = @Thang))                          AS DoanhThuKyNay;

    -- Result Set 2: Doanh thu theo tháng (trong năm @Nam)
    SELECT * FROM VW_DOANH_THU_THANG
    WHERE Nam = @Nam
      AND (@Thang IS NULL OR Thang = @Thang)
    ORDER BY Thang;

    -- Result Set 3: Thống kê phòng theo khu
    SELECT * FROM VW_THONG_KE_PHONG_KHU;

    -- Result Set 4: Sự cố chưa xử lý (ưu tiên URGENT)
    SELECT TOP 10 * FROM VW_SUCO_CHUA_XU_LY
    ORDER BY ThuTuUuTien, SoNgayTuNgayBao DESC;
END;
GO


/* ============================================================
   KIỂM TRA: Liệt kê tất cả Stored Procedure vừa tạo
============================================================ */
SELECT
    ROUTINE_NAME    AS TenStoredProcedure,
    CREATED         AS NgayTao,
    LAST_ALTERED    AS NgaySuaDoi
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_CATALOG = 'DMIS_database'
  AND ROUTINE_TYPE    = 'PROCEDURE'
  AND ROUTINE_NAME   LIKE 'sp_%'
ORDER BY ROUTINE_NAME;
GO

PRINT 'FILE 08_STORED_PROCEDURES.sql — Tạo 10 Stored Procedure hoàn tất.';
GO
