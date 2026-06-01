USE DMIS_database;
GO

SELECT MaPHG, MaKV, SucChua, SoLuongHienTai, TrangThaiPHG
FROM PHONG
WHERE MaPHG IN ('A099', 'B099');

SELECT *
FROM PHONG
WHERE SoLuongHienTai > SucChua;