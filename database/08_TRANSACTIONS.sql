/* ============================================================
   DMIS DATABASE v3.0 — 08_TRANSACTIONS.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM

   MỤC ĐÍCH: Minh họa và kiểm thử các giao dịch (Transaction)
   quan trọng trong nghiệp vụ KTX, đảm bảo tính ACID:
   - Atomicity  : Toàn bộ hoặc không có gì được ghi.
   - Consistency: Dữ liệu luôn hợp lệ sau mỗi giao dịch.
   - Isolation  : Giao dịch độc lập với nhau (UPDLOCK).
   - Durability : Dữ liệu được commit bền vững.

   DANH SÁCH SCENARIO:
   TX01: Phân phòng đồng thời — tránh race condition
   TX02: Thanh toán hóa đơn — ghi nhận và cập nhật trạng thái
   TX03: Trả phòng — chuỗi thao tác nguyên tử
   TX04: Sinh hóa đơn tháng — batch insert an toàn
   TX05: SAVEPOINT — xử lý lỗi từng phần trong batch
============================================================ */

USE DMIS_database;
GO

PRINT N'=== DMIS TRANSACTIONS — Chạy từng SCENARIO riêng trong SSMS ===';
GO

/* ============================================================
   TX01: PHÂN PHÒNG ĐỒNG THỜI (Concurrent Room Assignment)
   Tình huống: 2 SV cùng lúc đăng ký phòng còn 1 chỗ → chỉ 1 người được.
   Kỹ thuật: UPDLOCK + ROWLOCK tránh dirty read và lost update.
   Gọi nội bộ: sp_PhanPhongChoSV đã xử lý, đây là ví dụ minh họa.
============================================================ */
-- [TX01] Mô phỏng phân phòng với khóa bi quan (Pessimistic Locking)
BEGIN TRY
    BEGIN TRANSACTION TX_PhanPhong;

    DECLARE @MSSV_TX1 VARCHAR(20)  = '2551060010'; -- SV cần phân phòng
    DECLARE @GioiTinh VARCHAR(10);
    DECLARE @MaKV     VARCHAR(10);
    DECLARE @MaPHG    VARCHAR(20);

    SELECT @GioiTinh = GioiTinh FROM SINHVIEN WHERE MSSV = @MSSV_TX1;
    SET @MaKV = CASE @GioiTinh WHEN 'Nam' THEN 'A' ELSE 'B' END;

    -- UPDLOCK: Khóa hàng được chọn để tránh 2 giao dịch cùng lấy phòng trống
    SELECT TOP 1 @MaPHG = MaPHG
    FROM PHONG WITH (UPDLOCK, ROWLOCK)
    WHERE MaKV         = @MaKV
      AND TrangThaiPHG = 'AVAILABLE'
      AND SoLuongHienTai < SucChua
    ORDER BY (SucChua - SoLuongHienTai) ASC;

    IF @MaPHG IS NULL
    BEGIN
        ROLLBACK TRANSACTION TX_PhanPhong;
        PRINT N'[TX01-ROLLBACK] Không còn phòng trống — giao dịch bị hủy.';
    END
    ELSE
    BEGIN
        -- Gán phòng cho SV
        UPDATE SINHVIEN SET MaPHG = @MaPHG WHERE MSSV = @MSSV_TX1;

        -- Tăng SoLuongHienTai (Trigger TR02 sẽ tự update TrangThaiPHG)
        UPDATE PHONG
        SET SoLuongHienTai = SoLuongHienTai + 1
        WHERE MaPHG = @MaPHG;

        COMMIT TRANSACTION TX_PhanPhong;
        PRINT N'[TX01-COMMIT] SV ' + @MSSV_TX1 + N' đã được phân vào phòng ' + @MaPHG;
    END;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[TX01-ERROR] ' + ERROR_MESSAGE();
END CATCH;
GO

/* ============================================================
   TX02: THANH TOÁN HÓA ĐƠN (Payment Transaction)
   Tình huống: SV thanh toán 1 hoặc nhiều hóa đơn trong 1 lần.
   Đảm bảo: Tiền và trạng thái HĐ luôn đồng bộ.
============================================================ */
-- [TX02] Thanh toán 1 hóa đơn
BEGIN TRY
    BEGIN TRANSACTION TX_ThanhToan;

    DECLARE @MSSV_TX2  VARCHAR(20)    = '2151060003';
    DECLARE @MaHD_TX2  VARCHAR(20)    = 'HD26050003'; -- HĐ tháng 5/2026 UNPAID
    DECLARE @SoTien_TX2 DECIMAL(12,2) = 673000;       -- TienPhong+Dien+Nuoc
    DECLARE @MaTT      VARCHAR(20);

    -- Kiểm tra HĐ tồn tại và thuộc về SV
    IF NOT EXISTS (
        SELECT 1 FROM HOADON
        WHERE MaHD = @MaHD_TX2 AND MSSV = @MSSV_TX2
          AND TrangThaiHD IN ('UNPAID','OVERDUE')
    )
    BEGIN
        ROLLBACK TRANSACTION TX_ThanhToan;
        PRINT N'[TX02-ROLLBACK] Hóa đơn không hợp lệ hoặc đã thanh toán.';
    END
    ELSE
    BEGIN
        SET @MaTT = 'TT' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');

        -- Ghi nhận thanh toán (Trigger TR03 tự cập nhật TrangThaiHD)
        INSERT INTO THANHTOAN (MaTT, MSSV, MaHoaDon, SoTien, NgayTT, CreatedAt)
        VALUES (@MaTT, @MSSV_TX2, @MaHD_TX2, @SoTien_TX2, CAST(GETDATE() AS DATE), GETDATE());

        -- Xác minh trigger đã cập nhật đúng
        DECLARE @TrangThaiSau VARCHAR(20);
        SELECT @TrangThaiSau = TrangThaiHD FROM HOADON WHERE MaHD = @MaHD_TX2;

        IF @TrangThaiSau != 'PAID'
        BEGIN
            ROLLBACK TRANSACTION TX_ThanhToan;
            PRINT N'[TX02-ROLLBACK] Trigger cập nhật trạng thái thất bại — hủy giao dịch.';
        END
        ELSE
        BEGIN
            COMMIT TRANSACTION TX_ThanhToan;
            PRINT N'[TX02-COMMIT] Thanh toán ' + @MaTT + N' thành công. HĐ ' + @MaHD_TX2 + N' → PAID.';
        END;
    END;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[TX02-ERROR] ' + ERROR_MESSAGE();
END CATCH;
GO

/* ============================================================
   TX03: TRẢ PHÒNG (Room Return — Chuỗi thao tác nguyên tử)
   Thứ tự: 1. Kết thúc HĐ → 2. Đóng LUUTRU → 3. Giảm SoLuong
            → 4. Gỡ phòng SV → 5. Set TrangThai = LEFT
   Bất kỳ bước nào lỗi → ROLLBACK toàn bộ.
============================================================ */
-- [TX03]
BEGIN TRY
    BEGIN TRANSACTION TX_TraPhong;

    DECLARE @MSSV_TX3  VARCHAR(20) = '2151060005'; -- SV trạng thái LEFT trong seed
    DECLARE @MaPHG_TX3 VARCHAR(20);

    SELECT @MaPHG_TX3 = MaPHG FROM SINHVIEN WHERE MSSV = @MSSV_TX3;

    IF @MaPHG_TX3 IS NULL
    BEGIN
        ROLLBACK TRANSACTION TX_TraPhong;
        PRINT N'[TX03-SKIP] SV ' + @MSSV_TX3 + N' không đang ở phòng nào.';
    END
    ELSE
    BEGIN
        -- Bước 1: Kết thúc HĐ ACTIVE
        UPDATE HOPDONG
        SET TrangThaiHD = 'TERMINATED', NgayKT = CAST(GETDATE() AS DATE)
        WHERE MSSV = @MSSV_TX3 AND TrangThaiHD = 'ACTIVE';

        -- Bước 2: Đóng LUUTRU
        UPDATE LUUTRU
        SET NgayRoi = CAST(GETDATE() AS DATE), TrangThai = 'LEFT'
        WHERE MSSV = @MSSV_TX3 AND TrangThai IN ('ACTIVE', 'TEMPORARY_ABSENT');

        -- Bước 3: Giảm SoLuongHienTai
        UPDATE PHONG
        SET SoLuongHienTai = SoLuongHienTai - 1
        WHERE MaPHG = @MaPHG_TX3 AND SoLuongHienTai > 0;

        -- Bước 4 & 5: Gỡ phòng, set trạng thái LEFT
        UPDATE SINHVIEN
        SET MaPHG     = NULL,
            TrangThai = 'LEFT'
        WHERE MSSV = @MSSV_TX3;

        COMMIT TRANSACTION TX_TraPhong;
        PRINT N'[TX03-COMMIT] SV ' + @MSSV_TX3 + N' đã trả phòng ' + @MaPHG_TX3 + N' thành công.';
    END;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[TX03-ERROR] ' + ERROR_MESSAGE();
    PRINT N'[TX03-ROLLBACK] Toàn bộ thao tác trả phòng đã bị hủy — dữ liệu không thay đổi.';
END CATCH;
GO

/* ============================================================
   TX04: SINH HÓA ĐƠN HÀNG THÁNG (Batch Insert)
   Tình huống: Chạy đầu tháng cho tất cả SV ACTIVE.
   Minh họa Implicit Transaction trong LOOP (giả lập sp_SinhHoaDonThang).
   Trong thực tế: Dùng sp_SinhHoaDonThang thay vì query này.
============================================================ */
-- [TX04]
BEGIN TRY
    BEGIN TRANSACTION TX_SinhHD;

    DECLARE @Thang_TX4 INT = 6;  -- Tháng cần sinh HĐ
    DECLARE @Nam_TX4   INT = 2026;
    DECLARE @NgayHH    DATE = DATEFROMPARTS(@Nam_TX4,
                                CASE WHEN @Thang_TX4 = 12 THEN 1 ELSE @Thang_TX4 + 1 END,
                                15);

    -- Batch INSERT tất cả SV ACTIVE chưa có HĐ tháng này
    INSERT INTO HOADON
        (MaHD, MSSV, MaHopDong, Thang, Nam, TienPhong, TienDien, TienNuoc, TrangThaiHD, NgayHH, CreatedAt)
    SELECT
        'HD' + FORMAT(GETDATE(),'yy')
             + RIGHT('0'+CAST(@Thang_TX4 AS VARCHAR),2)
             + '_' + sv.MSSV,
        sv.MSSV,
        hd.MaHD,
        @Thang_TX4,
        @Nam_TX4,
        550000,     -- TienPhong mặc định
        0,          -- TienDien (nhập chỉ số sau)
        0,          -- TienNuoc
        'UNPAID',
        @NgayHH,
        GETDATE()
    FROM SINHVIEN sv
    JOIN HOPDONG  hd ON sv.MSSV = hd.MSSV
    WHERE sv.TrangThai   = 'ACTIVE'
      AND sv.MaPHG IS NOT NULL
      AND hd.TrangThaiHD = 'ACTIVE'
      AND NOT EXISTS (
          SELECT 1 FROM HOADON ex
          WHERE ex.MSSV  = sv.MSSV
            AND ex.Thang = @Thang_TX4
            AND ex.Nam   = @Nam_TX4
      );

    DECLARE @SoHD INT = @@ROWCOUNT;

    COMMIT TRANSACTION TX_SinhHD;
    PRINT N'[TX04-COMMIT] Đã tạo ' + CAST(@SoHD AS VARCHAR)
        + N' hóa đơn cho tháng ' + CAST(@Thang_TX4 AS VARCHAR)
        + N'/' + CAST(@Nam_TX4 AS VARCHAR);
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[TX04-ERROR] ' + ERROR_MESSAGE();
    PRINT N'[TX04-ROLLBACK] Không có hóa đơn nào được tạo.';
END CATCH;
GO

/* ============================================================
   TX05: SAVEPOINT — Xử lý nhiều thao tác, rollback từng phần
   Tình huống: Duyệt hàng loạt đơn tạm vắng — nếu 1 đơn lỗi,
   chỉ rollback đơn đó, không ảnh hưởng các đơn trước.
============================================================ */
-- [TX05]
BEGIN TRANSACTION TX_BatchDuyetTV;

DECLARE @MaDonTV_Cursor VARCHAR(20);
DECLARE @SoThanhCong    INT = 0;
DECLARE @SoLoi          INT = 0;

DECLARE cur_tv CURSOR FOR
    SELECT MaDonTV FROM TAMVANG WHERE TrangThai = 'PENDING';

OPEN cur_tv;
FETCH NEXT FROM cur_tv INTO @MaDonTV_Cursor;

WHILE @@FETCH_STATUS = 0
BEGIN
    SAVE TRANSACTION SP_DuyetMot; -- SAVEPOINT cho từng đơn

    BEGIN TRY
        -- Thực hiện duyệt từng đơn
        EXEC sp_DuyetTamVang
            @MaDonTV = @MaDonTV_Cursor,
            @KetQua  = 'APPROVED';

        SET @SoThanhCong = @SoThanhCong + 1;
    END TRY
    BEGIN CATCH
        -- Chỉ rollback đến SAVEPOINT, không mất các đơn trước
        ROLLBACK TRANSACTION SP_DuyetMot;
        SET @SoLoi = @SoLoi + 1;
        PRINT N'[TX05-SP-ROLLBACK] Lỗi tại đơn ' + @MaDonTV_Cursor + N': ' + ERROR_MESSAGE();
    END CATCH;

    FETCH NEXT FROM cur_tv INTO @MaDonTV_Cursor;
END;

CLOSE cur_tv;
DEALLOCATE cur_tv;

COMMIT TRANSACTION TX_BatchDuyetTV;
PRINT N'[TX05-COMMIT] Batch duyệt tạm vắng: Thành công='
    + CAST(@SoThanhCong AS VARCHAR) + N', Lỗi=' + CAST(@SoLoi AS VARCHAR);
GO

PRINT '=== FILE 10_TRANSACTIONS.sql — 5 Transaction Scenarios hoàn tất ===';
GO
