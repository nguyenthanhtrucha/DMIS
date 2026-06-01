USE DMIS_database;
GO

SELECT MaSC, MucDo, TrangThaiSC, NgayBC
FROM SUCO
ORDER BY 
    CASE WHEN MucDo = N'Khẩn cấp' THEN 0 ELSE 1 END,
    NgayBC ASC;