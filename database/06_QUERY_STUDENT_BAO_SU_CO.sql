USE DMIS_database;
GO

SELECT TOP 10 MaSC, MSSV, MaPHG, MoTa, ViTri, MucDo, TrangThaiSC, NgayBC
FROM SUCO
ORDER BY CreatedAt DESC;