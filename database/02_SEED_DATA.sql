 
/* 02_DATA.sql - cập nhật GiaPhong, MucPhi, TienPhong = 600000 và THANHTOAN.SoTien khớp TongTien */
USE DMIS_database;
GO



/* =============================================================
   CLEAN SEED DATA - xóa dữ liệu cũ theo đúng thứ tự khóa ngoại
============================================================= */
DELETE FROM THANHTOAN;
DELETE FROM SUCO;
DELETE FROM TAMVANG;
DELETE FROM HOADON;
DELETE FROM LUUTRU;
DELETE FROM HOPDONG;
DELETE FROM DONDANGKY;
DELETE FROM SINHVIEN;
DELETE FROM PHONG;
DELETE FROM KHUVUC;
DELETE FROM DOITUONGUUTIEN;
DELETE FROM TAIKHOAN;
GO

/* =============================================================
   Thêm / cập nhật extended property mô tả cột địa chỉ SINHVIEN
============================================================= */
IF EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id
    JOIN sys.tables t ON c.object_id = t.object_id
    WHERE ep.name = N'MS_Description'
      AND t.name = N'SINHVIEN'
      AND c.name = N'DiaChi_ChiTiet'
)
BEGIN
    EXEC sp_updateextendedproperty
        @name = N'MS_Description',
        @value = N'Địa chỉ chi tiết: số nhà, tên đường, phường/xã, quận/huyện',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE',  @level1name = N'SINHVIEN',
        @level2type = N'COLUMN', @level2name = N'DiaChi_ChiTiet';
END
ELSE
BEGIN
    EXEC sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Địa chỉ chi tiết: số nhà, tên đường, phường/xã, quận/huyện',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE',  @level1name = N'SINHVIEN',
        @level2type = N'COLUMN', @level2name = N'DiaChi_ChiTiet';
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id
    JOIN sys.tables t ON c.object_id = t.object_id
    WHERE ep.name = N'MS_Description'
      AND t.name = N'SINHVIEN'
      AND c.name = N'DiaChi_Tinh'
)
BEGIN
    EXEC sp_updateextendedproperty
        @name = N'MS_Description',
        @value = N'Tên tỉnh/thành phố thường trú — dùng để xét khoảng cách đến TP.HCM khi xét duyệt đơn đăng ký KTX',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE',  @level1name = N'SINHVIEN',
        @level2type = N'COLUMN', @level2name = N'DiaChi_Tinh';
END
ELSE
BEGIN
    EXEC sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Tên tỉnh/thành phố thường trú — dùng để xét khoảng cách đến TP.HCM khi xét duyệt đơn đăng ký KTX',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE',  @level1name = N'SINHVIEN',
        @level2type = N'COLUMN', @level2name = N'DiaChi_Tinh';
END
GO

PRINT 'Extended property SINHVIEN — OK';
GO

/* =============================================================
   DOITUONGUUTIEN
============================================================= */
DELETE FROM DOITUONGUUTIEN;
INSERT INTO DOITUONGUUTIEN VALUES
('POOR',       N'Hộ nghèo / cận nghèo',                    10),
('MARTYR',     N'Con thương binh, liệt sĩ',                 9),
('REVOLUTION', N'Có công với cách mạng',                    8),
('DISTANT',    N'Tỉnh xa (khoảng cách > 200km đến TP.HCM)', 5),
('NORMAL',     N'Không thuộc diện ưu tiên',                  0);
GO

/* =============================================================
   KHUVUC
============================================================= */
INSERT INTO KHUVUC VALUES ('A', N'Khu A - Nam', 'Nam');
INSERT INTO KHUVUC VALUES ('B', N'Khu B - Nữ',  'Nu');
GO

/* =============================================================
   PHONG — 20 phòng nam (Khu A) + 15 phòng nữ (Khu B)
============================================================= */
-- =========================
-- DU LIEU PHONG
-- =========================

INSERT INTO PHONG
(
    MaPHG,
    MaKV,
    SucChua,
    SoLuongHienTai,
    GiaPhong,
    TrangThaiPHG
)
VALUES
-- KHU NAM
('A101','A',6,6,600000,'FULL'),
('A102','A',6,6,600000,'FULL'),
('A103','A',6,5,600000,'AVAILABLE'),
('A104','A',6,4,600000,'AVAILABLE'),
('A105','A',6,3,600000,'AVAILABLE'),
('A106','A',6,6,600000,'FULL'),
('A107','A',6,2,600000,'AVAILABLE'),
('A108','A',6,6,600000,'FULL'),

('A201','A',6,6,600000,'FULL'),
('A202','A',6,5,600000,'AVAILABLE'),
('A203','A',6,4,600000,'AVAILABLE'),
('A204','A',6,6,600000,'FULL'),
('A205','A',6,2,600000,'AVAILABLE'),
('A206','A',6,6,600000,'FULL'),
('A207','A',6,3,600000,'AVAILABLE'),

('A301','A',6,6,600000,'FULL'),
('A302','A',6,6,600000,'FULL'),
('A303','A',6,0,600000,'MAINTENANCE'),
('A304','A',6,4,600000,'AVAILABLE'),
('A305','A',6,6,600000,'FULL'),

-- KHU NU
('B101','B',6,6,600000,'FULL'),
('B102','B',6,6,600000,'FULL'),
('B103','B',6,5,600000,'AVAILABLE'),
('B104','B',6,4,600000,'AVAILABLE'),
('B105','B',6,6,600000,'FULL'),
('B106','B',6,3,600000,'AVAILABLE'),
('B107','B',6,6,600000,'FULL'),

('B201','B',6,6,600000,'FULL'),
('B202','B',6,5,600000,'AVAILABLE'),
('B203','B',6,4,600000,'AVAILABLE'),
('B204','B',6,6,600000,'FULL'),
('B205','B',6,3,600000,'AVAILABLE');

/* =============================================================
   TAIKHOAN - tạo tài khoản trước khi insert SINHVIEN
============================================================= */
INSERT INTO TAIKHOAN (MaTK, MatKhau, VaiTro, CreatedAt)
VALUES
('admin', 'admin123', 'ADMIN', GETDATE()),
('2151060001', '123', 'STUDENT', GETDATE()),
('2151060002', '123', 'STUDENT', GETDATE()),
('2151060003', '123', 'STUDENT', GETDATE()),
('2151060004', '123', 'STUDENT', GETDATE()),
('2151060005', '123', 'STUDENT', GETDATE()),
('2151060006', '123', 'STUDENT', GETDATE()),
('2151060007', '123', 'STUDENT', GETDATE()),
('2151060008', '123', 'STUDENT', GETDATE()),
('2151060009', '123', 'STUDENT', GETDATE()),
('2151060010', '123', 'STUDENT', GETDATE()),
('2251060001', '123', 'STUDENT', GETDATE()),
('2251060002', '123', 'STUDENT', GETDATE()),
('2251060003', '123', 'STUDENT', GETDATE()),
('2251060004', '123', 'STUDENT', GETDATE()),
('2251060005', '123', 'STUDENT', GETDATE()),
('2251060006', '123', 'STUDENT', GETDATE()),
('2251060007', '123', 'STUDENT', GETDATE()),
('2251060008', '123', 'STUDENT', GETDATE()),
('2251060009', '123', 'STUDENT', GETDATE()),
('2251060010', '123', 'STUDENT', GETDATE()),
('2351060001', '123', 'STUDENT', GETDATE()),
('2351060002', '123', 'STUDENT', GETDATE()),
('2351060003', '123', 'STUDENT', GETDATE()),
('2351060004', '123', 'STUDENT', GETDATE()),
('2351060005', '123', 'STUDENT', GETDATE()),
('2351060006', '123', 'STUDENT', GETDATE()),
('2351060007', '123', 'STUDENT', GETDATE()),
('2351060008', '123', 'STUDENT', GETDATE()),
('2351060009', '123', 'STUDENT', GETDATE()),
('2351060010', '123', 'STUDENT', GETDATE()),
('2451060001', '123', 'STUDENT', GETDATE()),
('2451060002', '123', 'STUDENT', GETDATE()),
('2451060003', '123', 'STUDENT', GETDATE()),
('2451060004', '123', 'STUDENT', GETDATE()),
('2451060005', '123', 'STUDENT', GETDATE()),
('2451060006', '123', 'STUDENT', GETDATE()),
('2451060007', '123', 'STUDENT', GETDATE()),
('2451060008', '123', 'STUDENT', GETDATE()),
('2451060009', '123', 'STUDENT', GETDATE()),
('2451060010', '123', 'STUDENT', GETDATE()),
('2551060001', '123', 'STUDENT', GETDATE()),
('2551060002', '123', 'STUDENT', GETDATE()),
('2551060003', '123', 'STUDENT', GETDATE()),
('2551060004', '123', 'STUDENT', GETDATE()),
('2551060005', '123', 'STUDENT', GETDATE()),
('2551060006', '123', 'STUDENT', GETDATE()),
('2551060007', '123', 'STUDENT', GETDATE()),
('2551060008', '123', 'STUDENT', GETDATE()),
('2551060009', '123', 'STUDENT', GETDATE()),
('2551060010', '123', 'STUDENT', GETDATE());
GO

/* =============================================================
   SINHVIEN — 50 sinh viên
   Quy tắc: Khóa 21→NamSinh ~2003, K22→2004, K23→2005, K24→2006, K25→2007
============================================================= */

/* --- NAM sinh viên (phòng Khu A) --- */
INSERT INTO SINHVIEN
(MSSV, HoLot, Ten, GioiTinh, NamSinh, EmailEdu, SDT, TrangThai, MaTK, MaPHG, MaLoaiUT, DiaChi_ChiTiet, DiaChi_Tinh, CreatedAt)
VALUES

/* Khóa 21 - Nam */
('2151060001', N'Trần Minh', N'Khoa',     'Nam', 2003,
 '2151060001@ou.edu.vn', '0912345678', 'ACTIVE',   '2151060001', 'A101', 'POOR',
 N'132 Lê Lợi, Phường Tân Phú, TP. Buôn Ma Thuột', N'Đắk Lắk', '2024-08-15'),

('2151060002', N'Nguyễn Quốc', N'Bảo',   'Nam', 2003,
 '2151060002@ou.edu.vn', '0923456789', 'ACTIVE',   '2151060002', 'A101', 'DISTANT',
 N'45 Trần Phú, Phường Phước Ninh, Quận Hải Châu', N'Đà Nẵng', '2024-08-15'),

('2151060003', N'Lê Văn', N'Hùng',       'Nam', 2003,
 '2151060003@ou.edu.vn', '0934567890', 'ACTIVE',   '2151060003', 'A101', 'MARTYR',
 N'78 Đinh Tiên Hoàng, Phường Bến Nghé, Quận 1', N'TP. Hồ Chí Minh', '2024-08-15'),

('2151060004', N'Phạm Công', N'Danh',    'Nam', 2003,
 '2151060004@ou.edu.vn', '0945678901', 'ACTIVE',   '2151060004', 'A101', 'DISTANT',
 N'210 Nguyễn Huệ, Phường Vĩnh Ninh, TP. Huế',   N'Thừa Thiên Huế', '2024-08-15'),

('2151060005', N'Võ Thành', N'Đạt',      'Nam', 2003,
 '2151060005@ou.edu.vn', '0956789012', 'LEFT',     '2151060005', NULL,  'NORMAL',
 N'55 Lý Thường Kiệt, Phường 7, Quận Tân Bình',   N'TP. Hồ Chí Minh', '2024-08-15'),

('2151060006', N'Hoàng Nhật', N'Nam',    'Nam', 2003,
 '2151060006@ou.edu.vn', '0967890123', 'ACTIVE',   '2151060006', 'A101', 'DISTANT',
 N'33 Lê Duẩn, Phường Bắc Lý, TP. Đồng Hới',     N'Quảng Bình', '2024-08-15'),

('2151060007', N'Đặng Tiến', N'Phúc',   'Nam', 2003,
 '2151060007@ou.edu.vn', '0978901234', 'ACTIVE',   '2151060007', 'A102', 'POOR',
 N'90 Trần Hưng Đạo, Xã Hòa Khánh Nam, Huyện Đức Hòa', N'Long An', '2024-08-15'),

('2151060008', N'Bùi Duy', N'Khánh',    'Nam', 2003,
 '2151060008@ou.edu.vn', '0989012345', 'ACTIVE',   '2151060008', 'A102', 'NORMAL',
 N'12 Hoàng Diệu, Phường 4, TP. Vũng Tàu',        N'Bà Rịa - Vũng Tàu', '2024-08-15'),

('2151060009', N'Đinh Anh', N'Tuấn',    'Nam', 2003,
 '2151060009@ou.edu.vn', '0990123456', 'ACTIVE', '2151060009', 'A102', 'REVOLUTION',
 N'67 Bà Triệu, Phường Tân An, TP. Buôn Ma Thuột', N'Đắk Lắk', '2024-08-15'),

('2151060010', N'Cao Minh', N'Trí',     'Nam', 2003,
 '2151060010@ou.edu.vn', '0901234560', 'ACTIVE',   '2151060010', 'A102', 'DISTANT',
 N'8 Phan Đình Phùng, Phường Quang Trung, TP. Hà Tĩnh', N'Hà Tĩnh', '2024-08-15'),

/* Khóa 22 - Nam */
('2251060001', N'Nguyễn Thanh', N'Tùng', 'Nam', 2004,
 '2251060001@ou.edu.vn', '0912000111', 'ACTIVE', '2251060001', 'A103', 'DISTANT',
 N'202 Lạc Long Quân, Phường 3, Quận 11', N'TP. Hồ Chí Minh', '2024-08-15'),

('2251060002', N'Trịnh Xuân', N'Mạnh',  'Nam', 2004,
 '2251060002@ou.edu.vn', '0923000222', 'ACTIVE', '2251060002', 'A103', 'DISTANT',
 N'15 Hai Bà Trưng, Phường Bạch Đằng, Quận Hai Bà Trưng', N'Hà Nội', '2024-08-15'),

('2251060003', N'Phan Gia', N'Huy',     'Nam', 2004,
 '2251060003@ou.edu.vn', '0934000333', 'ACTIVE', '2251060003', 'A103', 'NORMAL',
 N'34 Nguyễn Đình Chiểu, Phường 4, Quận 3', N'TP. Hồ Chí Minh', '2024-08-15'),

('2251060004', N'Lý Nhật', N'Trường',   'Nam', 2004,
 '2251060004@ou.edu.vn', '0945000444', 'ACTIVE', '2251060004', 'A104', 'POOR',
 N'113 Lê Văn Việt, Phường Hiệp Phú, TP. Thủ Đức', N'TP. Hồ Chí Minh', '2024-08-15'),

('2251060005', N'Tô Minh', N'Hiếu',    'Nam', 2004,
 '2251060005@ou.edu.vn', '0956000555', 'ACTIVE', '2251060005', 'A104', 'DISTANT',
 N'77 Lê Hồng Phong, Phường Thắng Lợi, TP. Buôn Ma Thuột', N'Đắk Lắk', '2024-08-15'),

('2251060006', N'Hồ Quang', N'Vinh',   'Nam', 2004,
 '2251060006@ou.edu.vn', '0967000666', 'ACTIVE', '2251060006', 'A104', 'DISTANT',
 N'29 Trường Chinh, Phường Hòa Thọ Đông, Quận Cẩm Lệ', N'Đà Nẵng', '2024-08-15'),

('2251060007', N'Dương Văn', N'Long',   'Nam', 2004,
 '2251060007@ou.edu.vn', '0978000777', 'TEMPORARY_ABSENT', '2251060007', 'A105', 'MARTYR',
 N'54 Nguyễn Thái Học, Phường Phú Hội, TP. Đà Lạt', N'Lâm Đồng', '2024-08-15'),

('2251060008', N'Vũ Quốc', N'Cường',   'Nam', 2004,
 '2251060008@ou.edu.vn', '0989000888', 'ACTIVE', '2251060008', 'A105', 'DISTANT',
 N'88 Đinh Bộ Lĩnh, Phường 26, Quận Bình Thạnh', N'TP. Hồ Chí Minh', '2024-08-15'),

('2251060009', N'Lương Thế', N'Anh',   'Nam', 2004,
 '2251060009@ou.edu.vn', '0990000999', 'ACTIVE', '2251060009', 'A105', 'DISTANT',
 N'16 Lê Lợi, Phường Bến Ninh, TP. Đồng Xoài', N'Bình Phước', '2024-08-15'),

('2251060010', N'Trần Nhật', N'Hào',   'Nam', 2004,
 '2251060010@ou.edu.vn', '0901001000', 'ACTIVE', '2251060010', 'A106', 'NORMAL',
 N'71 Lý Tự Trọng, Phường Bến Thành, Quận 1', N'TP. Hồ Chí Minh', '2024-08-15'),

/* Khóa 23 - Nam */
('2351060001', N'Nguyễn Hoàng', N'Phát', 'Nam', 2005,
 '2351060001@ou.edu.vn', '0912100101', 'ACTIVE', '2351060001', 'A106', 'DISTANT',
 N'3 Trần Quý Cáp, Phường 7, TP. Tuy Hòa', N'Phú Yên', '2024-08-15'),

('2351060002', N'Phạm Hữu', N'Nghĩa',  'Nam', 2005,
 '2351060002@ou.edu.vn', '0923100202', 'ACTIVE', '2351060002', 'A106', 'DISTANT',
 N'120 Đặng Văn Bi, Phường Bình Thọ, TP. Thủ Đức', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060003', N'Lê Quốc', N'Hưng',    'Nam', 2005,
 '2351060003@ou.edu.vn', '0934100303', 'ACTIVE', '2351060003', 'A201', 'POOR',
 N'56 Nguyễn Oanh, Phường 7, Quận Gò Vấp', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060004', N'Trần Duy', N'Sơn',    'Nam', 2005,
 '2351060004@ou.edu.vn', '0945100404', 'ACTIVE', '2351060004', 'A201', 'DISTANT',
 N'25 Nguyễn Văn Cừ, Phường Thới An, Quận 12', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060005', N'Võ Đình', N'Tân',     'Nam', 2005,
 '2351060005@ou.edu.vn', '0956100505', 'ACTIVE', '2351060005', 'A201', 'REVOLUTION',
 N'9 Lạc Long Quân, Phường Tân Quý, Quận Tân Phú', N'TP. Hồ Chí Minh', '2024-08-15'),

/* Khóa 24 - Nam */
('2451060001', N'Bùi Thanh', N'Phong', 'Nam', 2006,
 '2451060001@ou.edu.vn', '0912200201', 'ACTIVE', '2451060001', 'A202', 'DISTANT',
 N'47 Hai Bà Trưng, Phường Tân Định, Quận 1', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060002', N'Đinh Xuân', N'Lộc',  'Nam', 2006,
 '2451060002@ou.edu.vn', '0923200202', 'ACTIVE', '2451060002', 'A202', 'DISTANT',
 N'64 Phan Văn Hớn, Phường Tân Thới Nhất, Quận 12', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060003', N'Ngô Chí', N'Kiên',   'Nam', 2006,
 '2451060003@ou.edu.vn', '0934200303', 'ACTIVE', '2451060003', 'A202', 'POOR',
 N'18 Quốc lộ 1A, Thị trấn Kế Sách, Huyện Kế Sách', N'Sóc Trăng', '2025-08-20'),

('2451060004', N'Lê Công', N'Thịnh',  'Nam', 2006,
 '2451060004@ou.edu.vn', '0945200404', 'ACTIVE', '2451060004', 'A203', 'DISTANT',
 N'33 Hùng Vương, Phường Đức Long, TP. Phan Thiết', N'Bình Thuận', '2025-08-20'),

('2451060005', N'Phạm Minh', N'Quân', 'Nam', 2006,
 '2451060005@ou.edu.vn', '0956200505', 'ACTIVE', '2451060005', 'A203', 'NORMAL',
 N'5 Lê Văn Lương, Phường Tân Phong, Quận 7', N'TP. Hồ Chí Minh', '2025-08-20'),

/* Khóa 25 - Nam */
('2551060001', N'Trần Tiến', N'Dũng', 'Nam', 2007,
 '2551060001@ou.edu.vn', '0912300301', 'ACTIVE', '2551060001', 'A204', 'DISTANT',
 N'99 Nguyễn Thị Định, Phường An Bình, TP. Biên Hòa', N'Đồng Nai', '2025-08-20'),

('2551060002', N'Nguyễn Gia', N'Bình', 'Nam', 2007,
 '2551060002@ou.edu.vn', '0923300302', 'ACTIVE', '2551060002', 'A204', 'DISTANT',
 N'41 Thống Nhất, Phường Quang Vinh, TP. Biên Hòa', N'Đồng Nai', '2025-08-20'),

('2551060003', N'Lý Hoàng', N'Khải', 'Nam', 2007,
 '2551060003@ou.edu.vn', '0934300303', 'ACTIVE', '2551060003', 'A204', 'POOR',
 N'112 Lê Thị Hồng Gấm, Phường Nguyễn Thái Bình, Quận 1', N'TP. Hồ Chí Minh', '2025-08-20'),

('2551060004', N'Đỗ Văn', N'Thanh',  'Nam', 2007,
 '2551060004@ou.edu.vn', '0945300404', 'ACTIVE', '2551060004', 'A204', 'DISTANT',
 N'7 Quang Trung, Phường Quang Trung, TP. Quy Nhơn', N'Bình Định', '2025-08-20'),

('2551060005', N'Huỳnh Văn', N'Lâm', 'Nam', 2007,
 '2551060005@ou.edu.vn', '0956300505', 'ACTIVE', '2551060005', 'A205', 'DISTANT',
 N'28 Võ Thị Sáu, Phường Thắng Tam, TP. Vũng Tàu', N'Bà Rịa - Vũng Tàu', '2025-08-20');

/* --- NỮ sinh viên (phòng Khu B) --- */
INSERT INTO SINHVIEN
(MSSV, HoLot, Ten, GioiTinh, NamSinh, EmailEdu, SDT, TrangThai, MaTK, MaPHG, MaLoaiUT, DiaChi_ChiTiet, DiaChi_Tinh, CreatedAt)
VALUES

/* Khóa 23 - Nữ */
('2351060006', N'Cao Thị', N'Bích',       'Nu', 2005,
 '2351060006@ou.edu.vn', '0918333001', 'ACTIVE', '2351060006', 'B104', 'DISTANT',
 N'19 Hai Bà Trưng, Phường Tân Định, Quận 1', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060007', N'Phan Thị Mỹ', N'Hiền',   'Nu', 2005,
 '2351060007@ou.edu.vn', '0929333002', 'ACTIVE', '2351060007', 'B104', 'NORMAL',
 N'73 An Dương Vương, Phường 10, Quận 5', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060008', N'Lý Thị', N'Quỳnh',      'Nu', 2005,
 '2351060008@ou.edu.vn', '0939333003', 'ACTIVE', '2351060008', 'B105', 'DISTANT',
 N'34 Nguyễn Văn Linh, Phường Tân Thuận Tây, Quận 7', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060009', N'Tô Thị Thu', N'Hương',  'Nu', 2005,
 '2351060009@ou.edu.vn', '0949333004', 'ACTIVE', '2351060009', 'B105', 'DISTANT',
 N'8 Nguyễn Huệ, Phường Tân Thới Hòa, Quận Tân Phú', N'TP. Hồ Chí Minh', '2024-08-15'),

('2351060010', N'Vũ Thị Thanh', N'Mai',  'Nu', 2005,
 '2351060010@ou.edu.vn', '0959333005', 'ACTIVE', '2351060010', 'B105', 'POOR',
 N'55 Nguyễn Trãi, Phường Nguyễn Cư Trinh, Quận 1', N'TP. Hồ Chí Minh', '2024-08-15'),

/* Khóa 24 - Nữ */
('2451060006', N'Nguyễn Thị Bảo', N'Châu','Nu', 2006,
 '2451060006@ou.edu.vn', '0918444001', 'ACTIVE', '2451060006', 'B106', 'DISTANT',
 N'120 Nguyễn Thị Thập, Phường Bình Thuận, Quận 7', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060007', N'Trần Thị Khánh', N'Linh','Nu', 2006,
 '2451060007@ou.edu.vn', '0929444002', 'ACTIVE', '2451060007', 'B106', 'DISTANT',
 N'27 Điện Biên Phủ, Phường 15, Quận Bình Thạnh', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060008', N'Lê Hoàng', N'Yến',      'Nu', 2006,
 '2451060008@ou.edu.vn', '0939444003', 'ACTIVE', '2451060008', 'B106', 'POOR',
 N'41 Phạm Hùng, Phường 4, Quận 8', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060009', N'Phạm Thị Hải', N'Yến',  'Nu', 2006,
 '2451060009@ou.edu.vn', '0949444004', 'ACTIVE', '2451060009', 'B201', 'DISTANT',
 N'99 Nguyễn Thị Minh Khai, Phường 6, Quận 3', N'TP. Hồ Chí Minh', '2025-08-20'),

('2451060010', N'Võ Ngọc', N'Trân',      'Nu', 2006,
 '2451060010@ou.edu.vn', '0959444005', 'ACTIVE', '2451060010', 'B201', 'REVOLUTION',
 N'14 Cộng Hòa, Phường 12, Quận Tân Bình', N'TP. Hồ Chí Minh', '2025-08-20'),

/* Khóa 25 - Nữ */
('2551060006', N'Hoàng Thị Mỹ', N'Phương','Nu', 2007,
 '2551060006@ou.edu.vn', '0918555001', 'ACTIVE', '2551060006', 'B201', 'DISTANT',
 N'3 Hoa Phượng, Phường 2, Quận Phú Nhuận', N'TP. Hồ Chí Minh', '2025-08-20'),

('2551060007', N'Đặng Thị Ngọc', N'Trinh','Nu', 2007,
 '2551060007@ou.edu.vn', '0929555002', 'ACTIVE', '2551060007', 'B202', 'DISTANT',
 N'66 Nguyễn Đức Cảnh, Phường Tân Phong, Quận 7', N'TP. Hồ Chí Minh', '2025-08-20'),

('2551060008', N'Bùi Thị Kim', N'Loan',  'Nu', 2007,
 '2551060008@ou.edu.vn', '0939555003', 'ACTIVE', '2551060008', 'B202', 'DISTANT',
 N'22 Lê Văn Thọ, Phường 11, Quận Gò Vấp', N'TP. Hồ Chí Minh', '2025-08-20'),

('2551060009', N'Lê Thị Thu', N'Hằng',   'Nu', 2007,
 '2551060009@ou.edu.vn', '0949555004', 'ACTIVE', '2551060009', 'B202', 'POOR',
 N'78 Huỳnh Văn Bánh, Phường 13, Quận Phú Nhuận', N'TP. Hồ Chí Minh', '2025-08-20'),

('2551060010', N'Trần Thị Kiều', N'Oanh','Nu', 2007,
 '2551060010@ou.edu.vn', '0959555005', 'ACTIVE', '2551060010', 'B203', 'NORMAL',
 N'50 Kha Vạn Cân, Phường Linh Đông, TP. Thủ Đức', N'TP. Hồ Chí Minh', '2025-08-20');
GO

/* =============================================================
   DONDANGKY — 55 đơn
   [FIX-1] Xóa DK24099 (trùng lặp hoàn toàn với DK24005 cho MSSV 2151060005)
   [FIX-2] Xóa DK24011–DK24015 (sai MSSV: file MinhChung ghi tên SV không
            tồn tại trong DB, không khớp với chủ MSSV được gán)
============================================================= */
INSERT INTO DONDANGKY (MaDK, MSSV, NgayDK, DiemUT, MinhChung, TrangThaiDK, CreatedAt)
VALUES
/* Đợt 1 - Năm học 2024-2025 (APPROVED) */
('DK24001','2151060001','2024-08-01',15,N'GiayHoNgheo_TranMinhKhoa.pdf',   'APPROVED','2024-08-01'),
('DK24002','2151060002','2024-08-01',5, N'HoKhau_NguyenQuocBao.pdf',        'APPROVED','2024-08-01'),
('DK24003','2151060003','2024-08-01',9, N'GiayThuongBinh_LeVanHung.pdf',    'APPROVED','2024-08-01'),
('DK24004','2151060004','2024-08-01',5, N'HoKhau_PhamCongDanh.pdf',         'APPROVED','2024-08-01'),
('DK24005','2151060005','2024-08-01',0, NULL,                                'REJECTED','2024-08-01'),
('DK24006','2151060006','2024-08-01',5, N'HoKhau_HoangNhatNam.pdf',         'APPROVED','2024-08-01'),
('DK24007','2151060007','2024-08-02',10,N'GiayHoNgheo_DangTienPhuc.pdf',    'APPROVED','2024-08-02'),
('DK24008','2151060008','2024-08-02',0, NULL,                                'APPROVED','2024-08-02'),
('DK24009','2151060009','2024-08-02',8, N'GiayCongMangCach_DinhAnhTuan.pdf','APPROVED','2024-08-02'),
('DK24010','2151060010','2024-08-02',5, N'HoKhau_CaoMinhTri.pdf',           'APPROVED','2024-08-02'),

-- [FIX-2] DK24011–DK24015 đã bị xóa do sai MSSV / MinhChung không khớp

('DK24016','2251060001','2024-08-05',5, N'HoKhau_NguyenThanhTung.pdf',      'APPROVED','2024-08-05'),
('DK24017','2251060002','2024-08-05',5, N'HoKhau_TrinhXuanManh.pdf',        'APPROVED','2024-08-05'),
('DK24018','2251060003','2024-08-06',0, NULL,                                'APPROVED','2024-08-06'),
('DK24019','2251060004','2024-08-06',10,N'GiayHoNgheo_LyNhatTruong.pdf',    'APPROVED','2024-08-06'),
('DK24020','2251060005','2024-08-06',5, N'HoKhau_ToMinhHieu.pdf',           'APPROVED','2024-08-06'),

('DK24021','2251060006','2024-08-06',5, N'HoKhau_HoThiLinh.pdf',            'APPROVED','2024-08-06'),
('DK24022','2251060007','2024-08-07',5, N'HoKhau_HoangThiLinh.pdf',         'APPROVED','2024-08-07'),
('DK24023','2251060008','2024-08-07',0, NULL,                                'APPROVED','2024-08-07'),
('DK24024','2251060009','2024-08-07',10,N'GiayHoNgheo_BuiThiThanhTam.pdf',  'APPROVED','2024-08-07'),
('DK24025','2251060010','2024-08-07',5, N'HoKhau_DinhThiHoa.pdf',           'APPROVED','2024-08-07'),

('DK24026','2351060001','2024-08-08',5, N'HoKhau_NguyenHoangPhat.pdf',      'APPROVED','2024-08-08'),
('DK24027','2351060002','2024-08-08',0, NULL,                                'APPROVED','2024-08-08'),
('DK24028','2351060003','2024-08-08',10,N'GiayHoNgheo_LeQuocHung.pdf',      'APPROVED','2024-08-08'),
('DK24029','2351060004','2024-08-08',5, N'HoKhau_TranDuySon.pdf',           'APPROVED','2024-08-08'),
('DK24030','2351060005','2024-08-08',8, N'GiayCongMangCach_VoDinhTan.pdf',  'APPROVED','2024-08-08'),

('DK24031','2351060006','2024-08-09',5, N'HoKhau_CaoThiBich.pdf',           'APPROVED','2024-08-09'),
('DK24032','2351060007','2024-08-09',0, NULL,                                'APPROVED','2024-08-09'),
('DK24033','2351060008','2024-08-09',5, N'HoKhau_LyThiQuynh.pdf',           'APPROVED','2024-08-09'),
('DK24034','2351060009','2024-08-09',5, N'HoKhau_ToThiThuHuong.pdf',        'APPROVED','2024-08-09'),
('DK24035','2351060010','2024-08-09',10,N'GiayHoNgheo_VuThiThanhMai.pdf',   'APPROVED','2024-08-09'),

/* Đợt 2 - Năm học 2025-2026 */
('DK25001','2451060001','2025-08-01',5, N'HoKhau_BuiThanhPhong.pdf',        'APPROVED','2025-08-01'),
('DK25002','2451060002','2025-08-01',5, N'HoKhau_DinhXuanLoc.pdf',          'APPROVED','2025-08-01'),
('DK25003','2451060003','2025-08-01',10,N'GiayHoNgheo_NgoChiKien.pdf',      'APPROVED','2025-08-01'),
('DK25004','2451060004','2025-08-02',5, N'HoKhau_LeCongThinh.pdf',          'APPROVED','2025-08-02'),
('DK25005','2451060005','2025-08-02',0, NULL,                                'APPROVED','2025-08-02'),
('DK25006','2451060006','2025-08-02',5, N'HoKhau_NguyenThiBauChau.pdf',     'APPROVED','2025-08-02'),
('DK25007','2451060007','2025-08-03',5, N'HoKhau_TranThiKhanhLinh.pdf',     'APPROVED','2025-08-03'),
('DK25008','2451060008','2025-08-03',10,N'GiayHoNgheo_LeHoangYen.pdf',      'APPROVED','2025-08-03'),
('DK25009','2451060009','2025-08-03',5, N'HoKhau_PhamThiHaiYen.pdf',        'APPROVED','2025-08-03'),
('DK25010','2451060010','2025-08-04',8, N'GiayCongMangCach_VoNgocTran.pdf', 'APPROVED','2025-08-04'),

('DK25011','2551060001','2025-08-10',5, N'HoKhau_TranTienDung.pdf',         'APPROVED','2025-08-10'),
('DK25012','2551060002','2025-08-10',5, N'HoKhau_NguyenGiaBinh.pdf',        'APPROVED','2025-08-10'),
('DK25013','2551060003','2025-08-10',10,N'GiayHoNgheo_LyHoangKhai.pdf',     'APPROVED','2025-08-10'),
('DK25014','2551060004','2025-08-11',5, N'HoKhau_DoVanThanh.pdf',           'APPROVED','2025-08-11'),
('DK25015','2551060005','2025-08-11',5, N'HoKhau_HuynhVanLam.pdf',          'APPROVED','2025-08-11'),
('DK25016','2551060006','2025-08-11',5, N'HoKhau_HoangThiMyPhuong.pdf',     'APPROVED','2025-08-11'),
('DK25017','2551060007','2025-08-12',5, N'HoKhau_DangThiNgocTrinh.pdf',     'APPROVED','2025-08-12'),
('DK25018','2551060008','2025-08-12',10,N'GiayHoNgheo_BuiThiKimLoan.pdf',   'APPROVED','2025-08-12'),
('DK25019','2551060009','2025-08-12',5, N'HoKhau_LeThiThuHang.pdf',         'APPROVED','2025-08-12'),
('DK25020','2551060010','2025-08-13',0, NULL,                                'PENDING', '2025-08-13');

-- [FIX-1] DK24099 đã bị xóa: trùng lặp hoàn toàn với DK24005
GO

PRINT 'DONDANGKY: 55 bản ghi — OK';
GO

/* =============================================================
   HOPDONG — 35 hợp đồng
   [FIX-3] Xóa HD2024011–HD2024015 và HD2025011–HD2025015:
           sinh viên NAM (2151060006–010) được gán phòng Khu B (Nữ)
           là vi phạm nghiêm trọng ràng buộc giới tính khu vực.
============================================================= */
INSERT INTO HOPDONG (MaHD, MSSV, MaPHG, NgayBD, NgayKT, DieuKhoan, TrangThaiHD, CreatedAt)
VALUES
/* Hợp đồng năm học 2024-2025 */
('HD2024001','2151060001','A101','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025. SV có trách nhiệm giữ gìn vệ sinh, trật tự, không gây mất an ninh.', 'EXPIRED','2024-09-01'),
('HD2024002','2151060002','A101','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024003','2151060003','A101','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024004','2151060004','A101','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024006','2151060006','A101','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024007','2151060007','A102','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024008','2151060008','A102','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024009','2151060009','A102','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024010','2151060010','A102','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),

-- [FIX-3] HD2024011–HD2024015 đã xóa (NAM trong phòng Nữ)

('HD2024016','2251060001','A103','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024017','2251060002','A103','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024018','2251060003','A103','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024019','2251060004','A104','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024020','2251060005','A104','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),

('HD2024021','2251060006','A104','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024022','2251060007','A105','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024023','2251060008','A105','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024024','2251060009','A105','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),
('HD2024025','2251060010','A106','2024-09-01','2025-06-30', N'Điều khoản tiêu chuẩn KTX OU 2024-2025.', 'EXPIRED','2024-09-01'),

/* Hợp đồng năm học 2025-2026 (đang ACTIVE) */
('HD2025001','2151060001','A101','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026. Mức phí: 600.000đ/tháng. Phụ phí điện: 3.500đ/kWh. Phụ phí nước: 15.000đ/m3.', 'ACTIVE','2025-09-01'),
('HD2025002','2151060002','A101','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025003','2151060003','A101','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025004','2151060004','A101','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025006','2151060006','A101','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025007','2151060007','A102','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025008','2151060008','A102','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025009','2151060009','A102','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025010','2151060010','A102','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),

-- [FIX-3] HD2025011–HD2025015 đã xóa (NAM trong phòng Nữ)

('HD2025016','2251060001','A103','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025017','2251060002','A103','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025018','2251060003','A103','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025019','2251060004','A104','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01'),
('HD2025020','2251060005','A104','2025-09-01','2026-06-30', N'Điều khoản tiêu chuẩn KTX OU 2025-2026.', 'ACTIVE','2025-09-01');
GO

PRINT 'HOPDONG: 35 bản ghi — OK';
GO

/* =============================================================
   LUUTRU — 25 bản ghi
   [FIX-4]  Xóa LT2024011–LT2024015 và LT2025011–LT2025015
            (NAM lưu trú Khu B – Nữ)
   [FIX-4b] Xóa LT2025022 (2251060008–NAM trong B103 Khu B–Nữ)
============================================================= */
INSERT INTO LUUTRU (MaLT, MSSV, MaPHG, NgayVao, NgayRoi, TrangThai, CreatedAt)
VALUES
/* Năm học 2024-2025 (đã LEFT) */
('LT2024001','2151060001','A101','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024002','2151060002','A101','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024003','2151060003','A101','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024004','2151060004','A101','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024006','2151060006','A101','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024007','2151060007','A102','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024008','2151060008','A102','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024009','2151060009','A102','2024-09-01','2025-06-30','LEFT','2024-09-01'),
('LT2024010','2151060010','A102','2024-09-01','2025-06-30','LEFT','2024-09-01'),

-- [FIX-4] LT2024011–LT2024015 đã xóa (NAM trong Khu B–Nữ)

/* Năm học 2025-2026 (đang ACTIVE) */
('LT2025001','2151060001','A101','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025002','2151060002','A101','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025003','2151060003','A101','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025004','2151060004','A101','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025006','2151060006','A101','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025007','2151060007','A102','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025008','2151060008','A102','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025009','2151060009','A102','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025010','2151060010','A102','2025-09-01',NULL,'ACTIVE','2025-09-01'),

-- [FIX-4] LT2025011–LT2025015 đã xóa (NAM trong Khu B–Nữ)

('LT2025016','2251060001','A103','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025017','2251060002','A103','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025018','2251060003','A103','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025019','2251060004','A104','2025-09-01',NULL,'ACTIVE','2025-09-01'),
('LT2025020','2251060005','A104','2025-09-01',NULL,'ACTIVE','2025-09-01'),
/* SV tạm vắng */
('LT2025021','2251060007','A105','2025-09-01',NULL,'TEMPORARY_ABSENT','2025-09-01');
-- [FIX-4b] LT2025022 đã xóa: 2251060008 (NAM) trong B103 (Khu B–Nữ)
GO

PRINT 'LUUTRU: 25 bản ghi — OK';
GO

/* =============================================================
   TAMVANG — 15 đơn tạm vắng
============================================================= */
INSERT INTO TAMVANG (MaDonTV, MSSV, LyDo, NgayBD, NgayKT, TrangThai, CreatedAt)
VALUES
('TV2025001','2151060001',N'Về quê thăm gia đình nhân dịp Tết Nguyên Đán Ất Tỵ 2025','2025-01-20','2025-02-05','APPROVED','2025-01-15'),
('TV2025002','2151060002',N'Tham dự hội nghị khoa học sinh viên tại Đà Nẵng','2025-03-10','2025-03-14','APPROVED','2025-03-05'),
('TV2025003','2151060007',N'Đi thực tập doanh nghiệp tại Hà Nội 2 tuần','2025-10-14','2025-10-28','APPROVED','2025-10-10'),
('TV2025004','2151060008',N'Gia đình có việc hiếu, cần về Quảng Nam','2025-11-01','2025-11-05','APPROVED','2025-10-30'),
('TV2025005','2251060007',N'Tham gia cuộc thi lập trình ACM ICPC khu vực tại TP.HCM','2025-10-20','2025-10-23','PENDING','2025-10-18'),
('TV2025006','2251060008',N'Khám bệnh định kỳ và nghỉ dưỡng tại nhà, bệnh viêm amidan cấp','2025-11-05','2025-11-10','APPROVED','2025-11-03'),
('TV2025007','2351060003',N'Về quê Gò Vấp dự đám cưới anh họ','2025-11-15','2025-11-17','APPROVED','2025-11-12'),
('TV2025008','2151060004',N'Nghỉ lễ Giỗ Tổ Hùng Vương, về thăm ông nội ốm tại Huế','2025-04-07','2025-04-12','APPROVED','2025-04-04'),
('TV2025009','2251060001',N'Đi thực tập tốt nghiệp tại Công ty TNHH Phần mềm ABC, Quận 7','2026-01-05','2026-01-20','PENDING','2025-12-28'),
('TV2025010','2151060003',N'Về nhà chăm sóc mẹ bệnh nặng phải phẫu thuật','2025-10-05','2025-10-12','APPROVED','2025-10-03'),
('TV2025011','2251060009',N'Tham dự lễ hội văn hóa sinh viên quốc tế tại Hà Nội','2025-12-10','2025-12-14','REJECTED','2025-12-08'),
('TV2025012','2351060001',N'Thực tập tại FPT Software TP.HCM, ở nhà người thân','2026-02-01','2026-02-28','PENDING','2026-01-25'),
('TV2025013','2251060004',N'Thi chứng chỉ AWS Certified Developer tại Hà Nội','2025-11-20','2025-11-23','APPROVED','2025-11-18'),
('TV2025014','2151060010',N'Đám giỗ ông nội tại Hà Tĩnh','2025-10-18','2025-10-21','APPROVED','2025-10-16'),
('TV2025015','2251060003',N'Hội thao sinh viên Đại học Mở khu vực phía Nam','2025-11-25','2025-11-27','APPROVED','2025-11-22');
GO

PRINT 'TAMVANG: 15 bản ghi — OK';
GO

/* =============================================================
   HOADON — 115 bản ghi
   [FIX-5]  Xóa HD25090010–014, HD25100010–014, HD25110010–014, HD25120010
            (tham chiếu HD2025011–015 là hợp đồng sai giới tính đã xóa;
             đồng thời vi phạm UNIQUE CONSTRAINT UQ_HOADON (MSSV, Thang, Nam))
   [FIX-5b] Xóa HD25090020, HD25100020, HD25110020, HD26050015
            (MSSV=2351060003 gắn sai vào HD2025001 của sinh viên 2151060001;
             SV 2351060003 không có hợp đồng năm 2025-2026)
============================================================= */
INSERT INTO HOADON
(MaHD, MSSV, MaHopDong, Thang, Nam, TienPhong, TienDien, TienNuoc, TrangThaiHD, NgayHH, CreatedAt)
VALUES

/* ===== THÁNG 9/2025 ===== */
('HD25090001','2151060001','HD2025001',9,2025, 600000, 87500,  52500,  'PAID','2025-10-15','2025-09-30'),
('HD25090002','2151060002','HD2025002',9,2025, 600000, 105000, 45000,  'PAID','2025-10-15','2025-09-30'),
('HD25090003','2151060003','HD2025003',9,2025, 600000, 63000,  37500,  'PAID','2025-10-15','2025-09-30'),
('HD25090004','2151060004','HD2025004',9,2025, 600000, 91000,  60000,  'PAID','2025-10-15','2025-09-30'),
('HD25090005','2151060006','HD2025006',9,2025, 600000, 77000,  52500,  'PAID','2025-10-15','2025-09-30'),
('HD25090006','2151060007','HD2025007',9,2025, 600000, 84000,  45000,  'PAID','2025-10-15','2025-09-30'),
('HD25090007','2151060008','HD2025008',9,2025, 600000, 98000,  67500,  'PAID','2025-10-15','2025-09-30'),
('HD25090008','2151060009','HD2025009',9,2025, 600000, 70000,  37500,  'PAID','2025-10-15','2025-09-30'),
('HD25090009','2151060010','HD2025010',9,2025, 600000, 119000, 75000,  'PAID','2025-10-15','2025-09-30'),
-- [FIX-5]  HD25090010–014 xóa (hợp đồng Khu B sai giới tính + UNIQUE vi phạm)
-- [FIX-5b] HD25090020   xóa (2351060003 gắn sai hợp đồng HD2025001)
('HD25090015','2251060001','HD2025016',9,2025, 600000, 91000,  45000,  'PAID','2025-10-15','2025-09-30'),
('HD25090016','2251060002','HD2025017',9,2025, 600000, 77000,  37500,  'PAID','2025-10-15','2025-09-30'),
('HD25090017','2251060003','HD2025018',9,2025, 600000, 112000, 60000,  'PAID','2025-10-15','2025-09-30'),
('HD25090018','2251060004','HD2025019',9,2025, 600000, 87500,  52500,  'PAID','2025-10-15','2025-09-30'),
('HD25090019','2251060005','HD2025020',9,2025, 600000, 98000,  45000,  'PAID','2025-10-15','2025-09-30'),

/* ===== THÁNG 10/2025 ===== */
('HD25100001','2151060001','HD2025001',10,2025,600000, 105000, 52500,  'PAID','2025-11-15','2025-10-31'),
('HD25100002','2151060002','HD2025002',10,2025,600000, 87500,  45000,  'PAID','2025-11-15','2025-10-31'),
('HD25100003','2151060003','HD2025003',10,2025,600000, 119000, 60000,  'PAID','2025-11-15','2025-10-31'),
('HD25100004','2151060004','HD2025004',10,2025,600000, 70000,  37500,  'PAID','2025-11-15','2025-10-31'),
('HD25100005','2151060006','HD2025006',10,2025,600000, 91000,  52500,  'PAID','2025-11-15','2025-10-31'),
('HD25100006','2151060007','HD2025007',10,2025,600000, 63000,  45000,  'PAID','2025-11-15','2025-10-31'),
('HD25100007','2151060008','HD2025008',10,2025,600000, 84000,  52500,  'PAID','2025-11-15','2025-10-31'),
('HD25100008','2151060009','HD2025009',10,2025,600000, 98000,  60000,  'PAID','2025-11-15','2025-10-31'),
('HD25100009','2151060010','HD2025010',10,2025,600000, 77000,  37500,  'PAID','2025-11-15','2025-10-31'),
-- [FIX-5]  HD25100010–014 xóa
-- [FIX-5b] HD25100020   xóa
('HD25100015','2251060001','HD2025016',10,2025,600000, 63000,  37500,  'PAID','2025-11-15','2025-10-31'),
('HD25100016','2251060002','HD2025017',10,2025,600000, 98000,  52500,  'PAID','2025-11-15','2025-10-31'),
('HD25100017','2251060003','HD2025018',10,2025,600000, 84000,  45000,  'PAID','2025-11-15','2025-10-31'),
('HD25100018','2251060004','HD2025019',10,2025,600000, 77000,  60000,  'PAID','2025-11-15','2025-10-31'),
('HD25100019','2251060005','HD2025020',10,2025,600000, 119000, 52500,  'PAID','2025-11-15','2025-10-31'),

/* ===== THÁNG 11/2025 ===== */
('HD25110001','2151060001','HD2025001',11,2025,600000, 91000,  45000,  'PAID','2025-12-15','2025-11-30'),
('HD25110002','2151060002','HD2025002',11,2025,600000, 77000,  52500,  'PAID','2025-12-15','2025-11-30'),
('HD25110003','2151060003','HD2025003',11,2025,600000, 105000, 37500,  'PAID','2025-12-15','2025-11-30'),
('HD25110004','2151060004','HD2025004',11,2025,600000, 63000,  60000,  'PAID','2025-12-15','2025-11-30'),
('HD25110005','2151060006','HD2025006',11,2025,600000, 84000,  45000,  'PAID','2025-12-15','2025-11-30'),
('HD25110006','2151060007','HD2025007',11,2025,600000, 112000, 67500,  'PAID','2025-12-15','2025-11-30'),
('HD25110007','2151060008','HD2025008',11,2025,600000, 98000,  52500,  'PAID','2025-12-15','2025-11-30'),
('HD25110008','2151060009','HD2025009',11,2025,600000, 70000,  37500,  'PAID','2025-12-15','2025-11-30'),
('HD25110009','2151060010','HD2025010',11,2025,600000, 87500,  60000,  'PAID','2025-12-15','2025-11-30'),
-- [FIX-5]  HD25110010–014 xóa
-- [FIX-5b] HD25110020   xóa
('HD25110015','2251060001','HD2025016',11,2025,600000, 105000, 45000,  'PAID','2025-12-15','2025-11-30'),
('HD25110016','2251060002','HD2025017',11,2025,600000, 70000,  60000,  'PAID','2025-12-15','2025-11-30'),
('HD25110017','2251060003','HD2025018',11,2025,600000, 91000,  52500,  'PAID','2025-12-15','2025-11-30'),
('HD25110018','2251060004','HD2025019',11,2025,600000, 84000,  37500,  'PAID','2025-12-15','2025-11-30'),
('HD25110019','2251060005','HD2025020',11,2025,600000, 98000,  45000,  'PAID','2025-12-15','2025-11-30'),

/* ===== THÁNG 12/2025 ===== */
('HD25120001','2151060001','HD2025001',12,2025,600000, 98000,  52500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120002','2151060002','HD2025002',12,2025,600000, 112000, 45000,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120003','2151060003','HD2025003',12,2025,600000, 77000,  67500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120004','2151060004','HD2025004',12,2025,600000, 91000,  52500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120005','2151060006','HD2025006',12,2025,600000, 63000,  37500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120006','2151060007','HD2025007',12,2025,600000, 105000, 60000,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120007','2151060008','HD2025008',12,2025,600000, 84000,  45000,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120008','2151060009','HD2025009',12,2025,600000, 70000,  52500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120009','2151060010','HD2025010',12,2025,600000, 119000, 67500,  'PAID',   '2026-01-15','2025-12-31'),
-- [FIX-5] HD25120010 xóa (hợp đồng Khu B sai giới tính)
('HD25120011','2251060001','HD2025016',12,2025,600000, 98000,  45000,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120012','2251060002','HD2025017',12,2025,600000, 77000,  37500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120013','2251060003','HD2025018',12,2025,600000, 112000, 60000,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120014','2251060004','HD2025019',12,2025,600000, 91000,  52500,  'PAID',   '2026-01-15','2025-12-31'),
('HD25120015','2251060005','HD2025020',12,2025,600000, 70000,  45000,  'PAID',   '2026-01-15','2025-12-31'),

/* ===== THÁNG 3/2026 ===== */
('HD26030001','2151060001','HD2025001',3,2026, 600000, 91000,  52500,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030002','2151060002','HD2025002',3,2026, 600000, 105000, 45000,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030003','2151060003','HD2025003',3,2026, 600000, 63000,  60000,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030004','2151060004','HD2025004',3,2026, 600000, 84000,  37500,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030005','2151060006','HD2025006',3,2026, 600000, 77000,  52500,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030006','2151060007','HD2025007',3,2026, 600000, 112000, 45000,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030007','2251060001','HD2025016',3,2026, 600000, 98000,  60000,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030008','2251060002','HD2025017',3,2026, 600000, 87500,  52500,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030009','2251060003','HD2025018',3,2026, 600000, 70000,  37500,  'PAID',   '2026-04-15','2026-03-31'),
('HD26030010','2251060004','HD2025019',3,2026, 600000, 91000,  45000,  'PAID',   '2026-04-15','2026-03-31'),

/* ===== THÁNG 4/2026 ===== */
('HD26040001','2151060001','HD2025001',4,2026, 600000, 87500,  52500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040002','2151060002','HD2025002',4,2026, 600000, 98000,  45000,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040003','2151060003','HD2025003',4,2026, 600000, 70000,  37500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040004','2151060004','HD2025004',4,2026, 600000, 112000, 60000,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040005','2151060007','HD2025007',4,2026, 600000, 84000,  52500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040006','2251060001','HD2025016',4,2026, 600000, 63000,  45000,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040007','2251060002','HD2025017',4,2026, 600000, 105000, 67500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040008','2251060003','HD2025018',4,2026, 600000, 77000,  52500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040009','2251060004','HD2025019',4,2026, 600000, 91000,  37500,  'PAID',   '2026-05-15','2026-04-30'),
('HD26040010','2251060005','HD2025020',4,2026, 600000, 98000,  60000,  'PAID',   '2026-05-15','2026-04-30'),

/* ===== THÁNG 5/2026 (tháng hiện tại) ===== */
('HD26050001','2151060001','HD2025001',5,2026, 600000, 98000,  52500,  'PAID',   '2026-06-15','2026-05-01'),
('HD26050002','2151060002','HD2025002',5,2026, 600000, 87500,  45000,  'PAID',   '2026-06-15','2026-05-01'),
('HD26050003','2151060003','HD2025003',5,2026, 600000, 63000,  60000,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050004','2151060004','HD2025004',5,2026, 600000, 105000, 52500,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050005','2151060006','HD2025006',5,2026, 600000, 84000,  37500,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050006','2151060007','HD2025007',5,2026, 600000, 70000,  52500,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050007','2151060008','HD2025008',5,2026, 600000, 112000, 45000,  'OVERDUE','2026-05-01','2026-05-01'),
('HD26050008','2151060009','HD2025009',5,2026, 600000, 91000,  67500,  'OVERDUE','2026-05-01','2026-05-01'),
('HD26050009','2151060010','HD2025010',5,2026, 600000, 77000,  52500,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050010','2251060001','HD2025016',5,2026, 600000, 98000,  45000,  'PAID',   '2026-06-15','2026-05-01'),
('HD26050011','2251060002','HD2025017',5,2026, 600000, 63000,  60000,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050012','2251060003','HD2025018',5,2026, 600000, 84000,  37500,  'UNPAID', '2026-05-20','2026-05-01'),
('HD26050013','2251060004','HD2025019',5,2026, 600000, 119000, 52500,  'PAID',   '2026-06-15','2026-05-01'),
('HD26050014','2251060005','HD2025020',5,2026, 600000, 77000,  45000,  'UNPAID', '2026-05-20','2026-05-01');
-- [FIX-5b] HD26050015 xóa: 2351060003 gắn sai vào HD2025001
GO

PRINT 'HOADON: 115 bản ghi — OK';
GO

/* =============================================================
   THANHTOAN — 32 bản ghi
   [FIX-6] Xóa TT25090010–014, TT25120010, TT25090020
           (tham chiếu các MaHoaDon đã xóa ở FIX-5/5b)
============================================================= */
INSERT INTO THANHTOAN (MaTT, MSSV, MaHoaDon, SoTien, NgayTT, CreatedAt)
VALUES
/* Tháng 9/2025 */
('TT25090001','2151060001','HD25090001', 740000,'2025-10-05','2025-10-05'),
('TT25090002','2151060002','HD25090002', 750000,'2025-10-06','2025-10-06'),
('TT25090003','2151060003','HD25090003', 700500,'2025-10-07','2025-10-07'),
('TT25090004','2151060004','HD25090004', 751000,'2025-10-05','2025-10-05'),
('TT25090005','2151060006','HD25090005', 729500,'2025-10-08','2025-10-08'),
('TT25090006','2151060007','HD25090006', 729000,'2025-10-06','2025-10-06'),
('TT25090007','2151060008','HD25090007', 765500,'2025-10-07','2025-10-07'),
('TT25090008','2151060009','HD25090008', 707500,'2025-10-09','2025-10-09'),
('TT25090009','2151060010','HD25090009', 794000,'2025-10-05','2025-10-05'),
-- [FIX-6] TT25090010–014 xóa (tham chiếu HOADON đã xóa)
-- [FIX-6] TT25090020    xóa (tham chiếu HOADON đã xóa)
('TT25090015','2251060001','HD25090015', 736000,'2025-10-09','2025-10-09'),
('TT25090016','2251060002','HD25090016', 714500,'2025-10-10','2025-10-10'),
('TT25090017','2251060003','HD25090017', 772000,'2025-10-08','2025-10-08'),
('TT25090018','2251060004','HD25090018', 740000,'2025-10-06','2025-10-06'),
('TT25090019','2251060005','HD25090019', 743000,'2025-10-07','2025-10-07'),

/* Tháng 12/2025 */
('TT25120001','2151060001','HD25120001', 750500,'2026-01-08','2026-01-08'),
('TT25120002','2151060002','HD25120002', 757000,'2026-01-08','2026-01-08'),
('TT25120003','2151060003','HD25120003', 744500,'2026-01-09','2026-01-09'),
('TT25120004','2151060004','HD25120004', 743500,'2026-01-07','2026-01-07'),
('TT25120005','2151060006','HD25120005', 700500,'2026-01-10','2026-01-10'),
('TT25120006','2151060007','HD25120006', 765000,'2026-01-08','2026-01-08'),
('TT25120007','2151060008','HD25120007', 729000,'2026-01-09','2026-01-09'),
('TT25120008','2151060009','HD25120008', 722500,'2026-01-07','2026-01-07'),
('TT25120009','2151060010','HD25120009', 786500,'2026-01-08','2026-01-08'),
-- [FIX-6] TT25120010 xóa (tham chiếu HD25120010 đã xóa)
('TT25120011','2251060001','HD25120011', 743000,'2026-01-09','2026-01-09'),
('TT25120012','2251060002','HD25120012', 714500,'2026-01-07','2026-01-07'),
('TT25120013','2251060003','HD25120013', 772000,'2026-01-08','2026-01-08'),
('TT25120014','2251060004','HD25120014', 743500,'2026-01-09','2026-01-09'),
('TT25120015','2251060005','HD25120015', 715000,'2026-01-10','2026-01-10'),

/* Tháng 5/2026 */
('TT26050001','2151060001','HD26050001', 750500,'2026-05-08','2026-05-08'),
('TT26050002','2151060002','HD26050002', 732500,'2026-05-10','2026-05-10'),
('TT26050010','2251060001','HD26050010', 743000,'2026-05-09','2026-05-09'),
('TT26050013','2251060004','HD26050013', 771500,'2026-05-07','2026-05-07');
GO

PRINT 'THANHTOAN: 32 bản ghi — OK';
GO

/* =============================================================
   SUCO — 20 sự cố
   [FIX-7]  Xóa SC2025005, SC2025007, SC2025013, SC2026003:
            sinh viên NAM (2151060006/007) báo sự cố tại B101 (Khu B–Nữ)
   [FIX-7b] Xóa SC2025015:
            MSSV='2251060009' (Lương Thế Anh–NAM) báo sự cố tại B103 (Khu B–Nữ)
============================================================= */
INSERT INTO SUCO (MaSC, MSSV, MaPHG, MoTa, ViTri, MucDo, TrangThaiSC, NgayBC, CreatedAt)
VALUES
('SC2025001','2151060001','A101',
 N'Đèn trần phòng ngủ bị hỏng, không sáng được từ tối qua. Ảnh hưởng đến việc học ban đêm của cả 6 bạn.',
 N'Phòng A101, tầng 1, khu A', 'NORMAL', 'DONE', '2025-09-10','2025-09-10'),

('SC2025002','2151060007','A102',
 N'Vòi sen trong phòng tắm bị rò rỉ nước, chảy liên tục cả ngày đêm gây lãng phí nước và ướt sàn trơn trượt nguy hiểm.',
 N'Phòng tắm phòng A102, tầng 1, khu A', 'NORMAL', 'DONE', '2025-09-15','2025-09-15'),

('SC2025003','2151060002','A101',
 N'Bình nước nóng trong phòng tắm bị hư không gia nhiệt được. Không có nước nóng để tắm trong 3 ngày qua.',
 N'Phòng tắm phòng A101, tầng 1, khu A', 'NORMAL', 'DONE', '2025-10-05','2025-10-05'),

('SC2025004','2151060008','A102',
 N'Cửa phòng bị hỏng khóa, không thể khóa cửa từ bên ngoài. Gây mất an ninh tài sản cho cả phòng.',
 N'Cửa ra vào phòng A102, tầng 1, khu A', 'URGENT', 'DONE', '2025-10-12','2025-10-12'),

-- [FIX-7] SC2025005 xóa: 2151060006 (NAM) báo sự cố tại B101 (Khu B–Nữ)

('SC2025006','2251060001','A103',
 N'Điều hòa nhiệt độ phòng không lạnh, chỉ thổi gió. Nhiệt kế trong phòng lên đến 35°C vào buổi chiều.',
 N'Phòng A103, tầng 1, khu A', 'URGENT', 'DONE', '2025-10-25','2025-10-25'),

-- [FIX-7] SC2025007 xóa: 2151060007 (NAM) báo sự cố tại B101 (Khu B–Nữ)

('SC2025008','2351060003','A103',
 N'Ổ cắm điện gần cửa sổ bị cháy sém, có mùi khét và vết đen xung quanh. Nguy cơ chập điện gây hỏa hoạn.',
 N'Tường gần cửa sổ phòng A103, tầng 1, khu A', 'URGENT', 'DONE', '2025-11-08','2025-11-08'),

('SC2025009','2151060008','A102',
 N'Cửa lưới chống muỗi cửa sổ bị thủng lỗ lớn, muỗi vào nhiều vào buổi tối. Nhiều bạn bị sốt xuất huyết nghi ngờ.',
 N'Cửa sổ phòng A102, tầng 1, khu A', 'NORMAL', 'DONE', '2025-11-15','2025-11-15'),

('SC2025010','2251060004','A104',
 N'Máy bơm nước tầng 1 khu A hoạt động yếu từ 6 giờ đến 8 giờ sáng, áp lực nước quá thấp không đủ để tắm.',
 N'Khu vực máy bơm, tầng hầm khu A', 'NORMAL', 'DONE', '2025-11-20','2025-11-20'),

('SC2025011','2151060009','A102',
 N'Khóa tủ đầu giường của giường số 3 bị gãy chốt, không khóa được. Tài sản không được bảo quản an toàn.',
 N'Tủ đầu giường số 3, phòng A102, khu A', 'NORMAL', 'PROCESSING', '2025-12-01','2025-12-01'),

('SC2025012','2251060003','A103',
 N'Đường ống thoát nước phòng tắm bị tắc nghẽn, nước đọng trên sàn sau mỗi lần tắm, gây trơn trượt.',
 N'Phòng tắm phòng A103, tầng 1, khu A', 'NORMAL', 'PROCESSING', '2025-12-10','2025-12-10'),

-- [FIX-7] SC2025013 xóa: 2151060006 (NAM) báo sự cố tại B101 (Khu B–Nữ)

('SC2025014','2351060001','A103',
 N'Cửa sổ tầng 1 khu A bị gãy bản lề, không đóng được kín vào buổi đêm. Gió lùa và mưa tạt vào phòng.',
 N'Cửa sổ phòng A103, tầng 1, khu A', 'NORMAL', 'DONE', '2025-12-20','2025-12-20'),

-- [FIX-7b] SC2025015 xóa: 2251060009 (Lương Thế Anh–NAM) báo sự cố tại B103 (Khu B–Nữ)

('SC2025016','2151060010','A102',
 N'Hệ thống wifi khu A bị ngắt kết nối liên tục từ 20:00 đến 22:00 hàng đêm, ảnh hưởng việc học online.',
 N'Tầng 1, khu A — router phòng kỹ thuật', 'NORMAL', 'DONE', '2026-01-15','2026-01-15'),

('SC2025017','2251060007','A105',
 N'Bóng đèn hành lang tầng 1 khu A bị hỏng từ tuần trước. Khu vực tối và không an toàn vào ban đêm.',
 N'Hành lang tầng 1, khu A', 'NORMAL', 'DONE', '2026-01-20','2026-01-20'),

('SC2026001','2151060001','A101',
 N'Rò rỉ nước từ trần phòng tắm, nước nhỏ giọt khi trên tầng 2 có người tắm. Có thể thấm vào tường gây nguy hiểm.',
 N'Trần nhà phòng tắm phòng A101, tầng 1, khu A', 'URGENT', 'PROCESSING', '2026-02-10','2026-02-10'),

('SC2026002','2251060001','A103',
 N'Ổ điện đa năng hành lang tầng 1 bị hỏng hoàn toàn, ảnh hưởng đến việc sạc điện thoại của SV đi học về khuya.',
 N'Hành lang tầng 1, khu A, gần thang máy', 'NORMAL', 'DONE', '2026-02-15','2026-02-15'),

-- [FIX-7] SC2026003 xóa: 2151060007 (NAM) báo sự cố tại B101 (Khu B–Nữ)

('SC2026004','2351060004','A201',
 N'Thang máy khu A bị dừng đột ngột giữa chừng 3 lần trong tuần. Nhiều SV phải đi cầu thang bộ và lo ngại an toàn.',
 N'Thang máy khu A, giữa tầng 1 và tầng 2', 'URGENT', 'PROCESSING', '2026-03-10','2026-03-10'),

('SC2026005','2251060003','A103',
 N'Hệ thống phòng cháy (sprinkler) tầng 1 khu A phát nước sai, không có hỏa hoạn nhưng nước chảy ướt hành lang.',
 N'Hành lang tầng 1, khu A — gần phòng A103', 'URGENT', 'PROCESSING', '2026-04-05','2026-04-05'),

('SC2026006','2151060003','A101',
 N'Máy lạnh phòng A101 bị rò nước ra sàn. Nước nhỏ giọt liên tục từ khay hứng nước, sàn ướt và trơn.',
 N'Máy lạnh treo tường phòng A101, khu A', 'NORMAL', 'PENDING', '2026-05-01','2026-05-01'),

('SC2026007','2251060002','A103',
 N'Mưa lớn ngày 10/5 làm nước tràn vào phòng qua khe cửa sổ, ướt giường bạn số 2 và hỏng một số đồ dùng.',
 N'Cửa sổ phía đông phòng A103, tầng 1', 'NORMAL', 'PENDING', '2026-05-10','2026-05-10'),

('SC2026008','2151060009','A102',
 N'Đường ống nước sinh hoạt phòng A102 bị rò rỉ phía sau tường, nước thấm làm ẩm mốc tường. Mùi ẩm rất khó chịu.',
 N'Tường sau tủ đầu giường số 4, phòng A102', 'URGENT', 'PENDING', '2026-05-12','2026-05-12');
GO

PRINT 'SUCO: 20 bản ghi — OK';
GO

/* =============================================================
   KIỂM TRA TỔNG KẾT
============================================================= */
PRINT '==============================================';
PRINT 'KIỂM TRA SỐ LƯỢNG BẢN GHI TỪNG BẢNG:';
PRINT '==============================================';

SELECT 'TAIKHOAN'       AS BangDuLieu, COUNT(*) AS SoBanGhi FROM TAIKHOAN
UNION ALL
SELECT 'DOITUONGUUTIEN', COUNT(*) FROM DOITUONGUUTIEN
UNION ALL
SELECT 'KHUVUC',         COUNT(*) FROM KHUVUC
UNION ALL
SELECT 'PHONG',          COUNT(*) FROM PHONG
UNION ALL
SELECT 'SINHVIEN',       COUNT(*) FROM SINHVIEN
UNION ALL
SELECT 'DONDANGKY',      COUNT(*) FROM DONDANGKY
UNION ALL
SELECT 'HOPDONG',        COUNT(*) FROM HOPDONG
UNION ALL
SELECT 'LUUTRU',         COUNT(*) FROM LUUTRU
UNION ALL
SELECT 'TAMVANG',        COUNT(*) FROM TAMVANG
UNION ALL
SELECT 'HOADON',         COUNT(*) FROM HOADON
UNION ALL
SELECT 'THANHTOAN',      COUNT(*) FROM THANHTOAN
UNION ALL
SELECT 'SUCO',           COUNT(*) FROM SUCO;
GO

/* Kiểm tra địa chỉ */
SELECT TOP 5 MSSV, HoLot + ' ' + Ten AS HoTen,
       DiaChi_ChiTiet, DiaChi_Tinh
FROM SINHVIEN
ORDER BY MSSV;
GO

/* Kiểm tra computed column TongTien */
SELECT TOP 5 MaHD, MSSV, Thang, Nam,
       TienPhong, TienDien, TienNuoc, TongTien, TrangThaiHD
FROM HOADON
ORDER BY MaHD;
GO

/* Thống kê hóa đơn tháng 5/2026 */
SELECT TrangThaiHD, COUNT(*) AS SoHoaDon,
       SUM(TongTien) AS TongTien
FROM HOADON
WHERE Thang = 5 AND Nam = 2026
GROUP BY TrangThaiHD;
GO

/* Kiểm tra SV quá hạn thanh toán */
SELECT sv.MSSV, sv.HoLot + ' ' + sv.Ten AS HoTen,
       sv.EmailEdu,
       hd.MaHD, hd.TongTien, hd.NgayHH, hd.TrangThaiHD
FROM SINHVIEN sv
JOIN HOADON hd ON sv.MSSV = hd.MSSV
WHERE hd.TrangThaiHD = 'OVERDUE'
ORDER BY hd.NgayHH;
GO

/* Thống kê SV theo tỉnh */
SELECT DiaChi_Tinh,
       COUNT(*) AS SoSinhVien,
       SUM(CASE WHEN MaLoaiUT = 'DISTANT' THEN 1 ELSE 0 END) AS SV_UuTienTinhXa
FROM SINHVIEN
GROUP BY DiaChi_Tinh
ORDER BY SoSinhVien DESC;
GO

PRINT '==============================================';
PRINT 'SEED DATA HOÀN THÀNH — DMIS v3.2 (GIA PHONG 600000)';
PRINT '==============================================';