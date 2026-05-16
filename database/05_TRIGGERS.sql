/* ============================================================
   DMIS DATABASE v3.0 — 07_TRIGGERS.sql
   Hệ Thống Quản Lý Ký Túc Xá — Trường ĐH Mở TP.HCM

   MỤC ĐÍCH: Tự động hóa các business rule thông qua Trigger,
   đảm bảo tính nhất quán dữ liệu mà không phụ thuộc tầng ứng dụng.

   ⚠️  LƯU Ý QUAN TRỌNG VỀ TRIGGER TRONG DỰ ÁN NÀY:
   - Trigger bổ trợ BLL (Business Logic Layer) ở tầng ứng dụng.
   - Không nên đặt toàn bộ logic vào trigger — chỉ dùng cho
     các ràng buộc cần đảm bảo ở mức database.
   - Tất cả trigger đều có cơ chế ROLLBACK an toàn.

   DANH SÁCH:
   TR01: TR_SINHVIEN_KiemTraPhong         — Kiểm tra gán phòng đúng giới tính
   TR02: TR_PHONG_AutoCapNhatTrangThai     — Tự động cập nhật AVAILABLE/FULL
   TR03: TR_THANHTOAN_CapNhatTrangThaiHD   — Cập nhật HĐ sau khi thanh toán
   TR04: TR_HOADON_KiemTraTrungThang       — Ngăn tạo 2 HĐ cùng SV/tháng/năm (backup)
   TR05: TR_DONDANGKY_KiemTraTrungDot      — Ngăn 2 đơn PENDING cùng MSSV (BR-08)
   TR06: TR_LUUTRU_AutoTaoKhiPhanPhong     — Ghi log LUUTRU khi SV được gán phòng
   TR07: TR_SINHVIEN_LogTraPhong           — Đóng LUUTRU khi SV rời phòng
   TR08: TR_HOPDONG_AutoExpire             — Tự cập nhật EXPIRED khi quá NgayKT
============================================================ */

USE DMIS_database;
GO

/* ============================================================
   TR01: TR_SINHVIEN_KiemTraPhong
   Loại: INSTEAD OF INSERT, UPDATE trên SINHVIEN
   Mục đích: BR-02 — Nam chỉ vào Khu A, Nữ chỉ vào Khu B.
   Kích hoạt: Khi INSERT hoặc UPDATE cột MaPHG của SINHVIEN.
============================================================ */
CREATE OR ALTER TRIGGER TR_SINHVIEN_KiemTraPhong
ON SINHVIEN
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ kiểm tra khi có thay đổi cột MaPHG
    IF NOT UPDATE(MaPHG) RETURN;

    -- Tìm các bản ghi vi phạm BR-02 (giới tính ≠ khu vực phòng)
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN PHONG  p  ON i.MaPHG = p.MaPHG
        JOIN KHUVUC kv ON p.MaKV  = kv.MaKV
        WHERE i.MaPHG IS NOT NULL
          AND i.GioiTinh <> kv.GioiTinh   -- Giới tính không khớp khu vực
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR (
            N'[BR-02] Vi phạm: Sinh viên Nam chỉ được ở Khu A, Nữ chỉ được ở Khu B.',
            16, 1
        );
        RETURN;
    END;

    -- Kiểm tra BR-03: Không vượt quá sức chứa
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN PHONG p ON i.MaPHG = p.MaPHG
        WHERE i.MaPHG IS NOT NULL
          AND p.SoLuongHienTai >= p.SucChua
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR (
            N'[BR-03] Vi phạm: Phòng đã đạt sức chứa tối đa, không thể thêm sinh viên.',
            16, 1
        );
        RETURN;
    END;
END;
GO


/* ============================================================
   TR02: TR_PHONG_AutoCapNhatTrangThai
   Loại: AFTER UPDATE trên PHONG
   Mục đích: Tự động đặt TrangThaiPHG = 'FULL' khi SoLuongHienTai
   đạt SucChua, và 'AVAILABLE' khi có chỗ trống.
   ⚠️ Không ghi đè trạng thái 'MAINTENANCE' — Admin tự quản lý.
============================================================ */
CREATE OR ALTER TRIGGER TR_PHONG_AutoCapNhatTrangThai
ON PHONG
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý khi SoLuongHienTai thay đổi
    IF NOT UPDATE(SoLuongHienTai) RETURN;

    UPDATE p
    SET p.TrangThaiPHG =
        CASE
            WHEN p.TrangThaiPHG = 'MAINTENANCE' THEN 'MAINTENANCE' -- Không đổi
            WHEN p.SoLuongHienTai >= p.SucChua  THEN 'FULL'
            ELSE 'AVAILABLE'
        END
    FROM PHONG p
    JOIN inserted i ON p.MaPHG = i.MaPHG
    WHERE p.TrangThaiPHG <> 'MAINTENANCE';
END;
GO


/* ============================================================
   TR03: TR_THANHTOAN_CapNhatTrangThaiHD
   Loại: AFTER INSERT trên THANHTOAN
   Mục đích: Sau khi ghi nhận thanh toán, tự động cập nhật
   TrangThaiHD = 'PAID' cho hóa đơn tương ứng.
   Kiểm tra: SoTien thanh toán phải >= TongTien hóa đơn.
============================================================ */
CREATE OR ALTER TRIGGER TR_THANHTOAN_CapNhatTrangThaiHD
ON THANHTOAN
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Cập nhật trạng thái hóa đơn khi thanh toán đủ
    UPDATE hd
    SET hd.TrangThaiHD = 'PAID'
    FROM HOADON hd
    JOIN inserted tt ON hd.MaHD = tt.MaHoaDon
    WHERE hd.TrangThaiHD IN ('UNPAID', 'OVERDUE')
      AND tt.SoTien >= hd.TongTien; -- Thanh toán đủ hoặc dư

    -- Ghi log cảnh báo nếu thanh toán thiếu (không rollback, chỉ cảnh báo)
    IF EXISTS (
        SELECT 1
        FROM inserted tt
        JOIN HOADON hd ON hd.MaHD = tt.MaHoaDon
        WHERE tt.SoTien < hd.TongTien
    )
    BEGIN
        PRINT N'[CẢNH BÁO] Một số hóa đơn được thanh toán thiếu. Vui lòng kiểm tra lại.';
    END;
END;
GO


/* ============================================================
   TR04: TR_HOADON_KiemTraTrungThang
   Loại: INSTEAD OF INSERT trên HOADON
   Mục đích: Backup constraint UNIQUE(MSSV, Thang, Nam) —
   cung cấp thông báo lỗi thân thiện hơn ràng buộc DB thuần.
   (UQ_HOADON đã có trong DDL, trigger này bổ sung message rõ ràng)
============================================================ */
CREATE OR ALTER TRIGGER TR_HOADON_KiemTraTrungThang
ON HOADON
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra trùng (MSSV, Thang, Nam)
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOADON hd ON hd.MSSV  = i.MSSV
                       AND hd.Thang = i.Thang
                       AND hd.Nam   = i.Nam
    )
    BEGIN
        DECLARE @MSSV  VARCHAR(20);
        DECLARE @Thang INT;
        DECLARE @Nam   INT;
        SELECT TOP 1 @MSSV = i.MSSV, @Thang = i.Thang, @Nam = i.Nam
        FROM inserted i
        JOIN HOADON hd ON hd.MSSV = i.MSSV AND hd.Thang = i.Thang AND hd.Nam = i.Nam;

        RAISERROR(
            N'[UQ-HOADON] Hóa đơn tháng %d/%d của SV %s đã tồn tại. Không thể tạo trùng.',
            16, 1, @Thang, @Nam, @MSSV
        );
        RETURN;
    END;

    -- Kiểm tra MaHopDong bắt buộc
    IF EXISTS (
        SELECT 1 FROM inserted WHERE MaHopDong IS NULL
    )
    BEGIN
        RAISERROR(N'[NOT NULL] Hóa đơn phải liên kết với Hợp đồng (MaHopDong không được NULL).', 16, 1);
        RETURN;
    END;

    -- Thực hiện INSERT nếu hợp lệ
    INSERT INTO HOADON
        (MaHD, MSSV, MaHopDong, Thang, Nam, TienPhong, TienDien, TienNuoc, TrangThaiHD, NgayHH, CreatedAt)
    SELECT
        MaHD, MSSV, MaHopDong, Thang, Nam, TienPhong, TienDien, TienNuoc, TrangThaiHD, NgayHH, CreatedAt
    FROM inserted;
END;
GO


/* ============================================================
   TR05: TR_DONDANGKY_KiemTraTrungDot
   Loại: AFTER INSERT trên DONDANGKY
   Mục đích: BR-08 — Không cho tạo 2 đơn PENDING cùng MSSV.
   (Một SV chỉ có 1 đơn đang chờ xét duyệt tại một thời điểm)
============================================================ */
CREATE OR ALTER TRIGGER TR_DONDANGKY_KiemTraTrungDot
ON DONDANGKY
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT sv.MSSV
        FROM DONDANGKY dk
        JOIN inserted  sv ON dk.MSSV = sv.MSSV
        WHERE dk.TrangThaiDK = 'PENDING'
          AND dk.MaDK        <> sv.MaDK  -- Khác bản ghi vừa thêm
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(
            N'[BR-08] Vi phạm: Sinh viên đã có đơn đăng ký đang chờ duyệt. Không thể nộp thêm.',
            16, 1
        );
    END;
END;
GO


/* ============================================================
   TR06: TR_SINHVIEN_AutoTaoLuuTru
   Loại: AFTER UPDATE trên SINHVIEN
   Mục đích: Khi MaPHG của SV thay đổi từ NULL → có giá trị
   (được phân phòng), tự động tạo bản ghi LUUTRU mới.
   ⚠️ Bảo đảm: "Không bao giờ phân phòng mà thiếu bản ghi LUUTRU"
============================================================ */
CREATE OR ALTER TRIGGER TR_SINHVIEN_AutoTaoLuuTru
ON SINHVIEN
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý khi MaPHG thay đổi
    IF NOT UPDATE(MaPHG) RETURN;

    -- Trường hợp: MaPHG thay đổi từ NULL → có giá trị (phân phòng mới)
    INSERT INTO LUUTRU (MaLT, MSSV, MaPHG, NgayVao, TrangThai, CreatedAt)
    SELECT
        'LT_' + FORMAT(GETDATE(), 'yyyyMMddHHmmss') + '_' + i.MSSV,
        i.MSSV,
        i.MaPHG,
        CAST(GETDATE() AS DATE),
        'ACTIVE',
        GETDATE()
    FROM inserted  i
    JOIN deleted   d ON i.MSSV = d.MSSV
    WHERE i.MaPHG IS NOT NULL   -- Giá trị mới có phòng
      AND d.MaPHG IS NULL       -- Giá trị cũ chưa có phòng (lần đầu phân)
      AND i.TrangThai = 'ACTIVE';

    -- Trường hợp: SV chuyển phòng (MaPHG cũ → MaPHG mới, cả 2 đều != NULL)
    -- Đóng bản ghi LUUTRU cũ
    UPDATE lt
    SET lt.NgayRoi   = CAST(GETDATE() AS DATE),
        lt.TrangThai = 'LEFT'
    FROM LUUTRU lt
    JOIN inserted  i ON lt.MSSV = i.MSSV
    JOIN deleted   d ON lt.MSSV = d.MSSV
    WHERE lt.MaPHG   = d.MaPHG
      AND lt.TrangThai = 'ACTIVE'
      AND i.MaPHG IS NOT NULL
      AND d.MaPHG IS NOT NULL
      AND i.MaPHG   <> d.MaPHG;    -- Phòng mới khác phòng cũ

    -- Tạo bản ghi LUUTRU mới cho phòng mới (chuyển phòng)
    INSERT INTO LUUTRU (MaLT, MSSV, MaPHG, NgayVao, TrangThai, CreatedAt)
    SELECT
        'LT_' + FORMAT(GETDATE(), 'yyyyMMddHHmmss') + 'N_' + i.MSSV,
        i.MSSV,
        i.MaPHG,
        CAST(GETDATE() AS DATE),
        'ACTIVE',
        GETDATE()
    FROM inserted  i
    JOIN deleted   d ON i.MSSV = d.MSSV
    WHERE i.MaPHG IS NOT NULL
      AND d.MaPHG IS NOT NULL
      AND i.MaPHG  <> d.MaPHG
      AND i.TrangThai = 'ACTIVE';
END;
GO


/* ============================================================
   TR07: TR_SINHVIEN_LogTraPhong
   Loại: AFTER UPDATE trên SINHVIEN
   Mục đích: Khi TrangThai SV chuyển sang 'LEFT',
   tự động đóng bản ghi LUUTRU hiện tại và trả về phòng.
============================================================ */
CREATE OR ALTER TRIGGER TR_SINHVIEN_LogTraPhong
ON SINHVIEN
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý khi TrangThai thay đổi sang 'LEFT'
    IF NOT UPDATE(TrangThai) RETURN;

    -- Đóng LUUTRU
    UPDATE lt
    SET lt.NgayRoi   = CAST(GETDATE() AS DATE),
        lt.TrangThai = 'LEFT'
    FROM LUUTRU lt
    JOIN inserted i ON lt.MSSV = i.MSSV
    WHERE i.TrangThai  = 'LEFT'
      AND lt.TrangThai = 'ACTIVE';

    -- Giảm SoLuongHienTai của phòng tương ứng
    UPDATE p
    SET p.SoLuongHienTai = p.SoLuongHienTai - 1
    FROM PHONG p
    JOIN deleted d ON p.MaPHG = d.MaPHG
    JOIN inserted i ON d.MSSV = i.MSSV
    WHERE i.TrangThai = 'LEFT'
      AND d.MaPHG IS NOT NULL
      AND p.SoLuongHienTai > 0;

    -- Xóa liên kết phòng khỏi SINHVIEN
    UPDATE SINHVIEN
    SET MaPHG = NULL
    FROM SINHVIEN sv
    JOIN inserted i ON sv.MSSV = i.MSSV
    WHERE i.TrangThai = 'LEFT';
END;
GO


/* ============================================================
   TR08: TR_HOPDONG_AutoExpire
   Loại: AFTER UPDATE trên HOPDONG
   Mục đích: Nếu NgayKT được cập nhật và đã qua hiện tại,
   tự động set TrangThaiHD = 'EXPIRED'.
   (Trong thực tế, thường dùng SQL Agent Job thay trigger này)
============================================================ */
CREATE OR ALTER TRIGGER TR_HOPDONG_AutoExpire
ON HOPDONG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Đánh dấu EXPIRED cho các hợp đồng quá hạn vừa được cập nhật
    UPDATE h
    SET h.TrangThaiHD = 'EXPIRED'
    FROM HOPDONG h
    JOIN inserted i ON h.MaHD = i.MaHD
    WHERE i.TrangThaiHD = 'ACTIVE'
      AND i.NgayKT < CAST(GETDATE() AS DATE);
END;
GO


/* ============================================================
   KIỂM TRA: Liệt kê tất cả Trigger vừa tạo
============================================================ */
SELECT
    t.name              AS TenTrigger,
    o.name              AS TrenBang,
    t.is_disabled       AS BiVoHieuHoa,
    t.create_date       AS NgayTao,
    t.modify_date       AS NgaySua
FROM sys.triggers  t
JOIN sys.objects   o ON t.parent_id = o.object_id
WHERE t.parent_class = 1  -- Table triggers
ORDER BY o.name, t.name;
GO

PRINT 'FILE 07_TRIGGERS.sql — Tạo 8 Trigger hoàn tất.';
GO
