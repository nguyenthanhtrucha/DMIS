USE DMIS_database;
GO

SELECT TOP 20 *
FROM DIENNUOC_PHONG
WHERE Thang = 5 AND Nam = 2026
ORDER BY MaPHG;

SELECT TOP 20 MaHD, MSSV, MaHopDong, MaDN, Thang, Nam,
       TienPhong, TienDien, TienNuoc, TongTien, TrangThaiHD, NgayHH
FROM HOADON
WHERE Thang = 5 AND Nam = 2026
ORDER BY MSSV;