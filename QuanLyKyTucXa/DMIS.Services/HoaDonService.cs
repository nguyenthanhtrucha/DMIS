using ClosedXML.Excel;
using DMIS.DataAccess;
using DMIS.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DMIS.Services
{
    public class HoaDonService
    {
        public List<DienNuocImport> DocFileDienNuoc(string filePath)
        {
            var list = new List<DienNuocImport>();

            using (var wb = new XLWorkbook(filePath))
            {
                var ws = wb.Worksheet(1);
                var rows = ws.RangeUsed().RowsUsed().Skip(1);

                foreach (var row in rows)
                {
                    list.Add(new DienNuocImport
                    {
                        MaPHG = row.Cell(1).GetString().Trim(),
                        SoDien = row.Cell(2).GetValue<decimal>(),
                        DonGiaDien = row.Cell(3).GetValue<decimal>(),
                        SoNuoc = row.Cell(4).GetValue<decimal>(),
                        DonGiaNuoc = row.Cell(5).GetValue<decimal>()
                    });
                }
            }

            return list;
        }

        public int TaoHoaDonTuFile(int thang, int nam, string filePath)
        {
            var dsDienNuoc = DocFileDienNuoc(filePath);
            int soHoaDonTaoMoi = 0;
            DateTime ngayHoaDon = new DateTime(nam, thang, 1);

            using (var db = new DMIS_dbEntities())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in dsDienNuoc)
                    {
                        var svTrongPhong = db.SINHVIENs
                            .Where(sv => sv.MaPHG == item.MaPHG
                                      && sv.TrangThai == "Đang ở")
                            .ToList();

                        int soSV = svTrongPhong.Count;
                        if (soSV == 0) continue;

                        string maDN = $"DN{nam}{thang:00}{item.MaPHG}";

                        var dn = db.DIENNUOC_PHONG.FirstOrDefault(x =>
                            x.MaPHG == item.MaPHG &&
                            x.Thang == thang &&
                            x.Nam == nam);

                        if (dn == null)
                        {
                            dn = new DIENNUOC_PHONG
                            {
                                MaDN = maDN,
                                MaPHG = item.MaPHG,
                                Thang = thang,
                                Nam = nam,
                                SoDien = item.SoDien,
                                DonGiaDien = item.DonGiaDien,
                                SoNuoc = item.SoNuoc,
                                DonGiaNuoc = item.DonGiaNuoc,
                                CreatedAt = DateTime.Now
                            };

                            db.DIENNUOC_PHONG.Add(dn);
                            db.SaveChanges();
                        }

                        decimal tienDienPhong = item.SoDien * item.DonGiaDien;
                        decimal tienNuocPhong = item.SoNuoc * item.DonGiaNuoc;

                        decimal tienDienMoiSV = Math.Round(tienDienPhong / soSV, 0);
                        decimal tienNuocMoiSV = Math.Round(tienNuocPhong / soSV, 0);

                        foreach (var sv in svTrongPhong)
                        {
                            string maHD = $"HD{nam}{thang:00}{sv.MSSV}";

                            bool daCo = db.HOADONs.Any(h =>
                                h.MaHD == maHD ||
                                (h.MSSV == sv.MSSV && h.Thang == thang && h.Nam == nam));

                            if (daCo) continue;
                           
                            var hopDong = db.HOPDONGs
                                .Where(h => h.MSSV == sv.MSSV
                                         && h.NgayBD <= ngayHoaDon
                                         && h.NgayKT >= ngayHoaDon)
                                .OrderByDescending(h => h.NgayBD)
                                .FirstOrDefault();

                            if (hopDong == null) continue;

                            DateTime ngayHH = new DateTime(nam, thang, 1).AddMonths(1).AddDays(9);

                            string trangThaiHD;

                            if (ngayHH < DateTime.Now.Date)
                                trangThaiHD = "Quá hạn";
                            else
                                trangThaiHD = "Chưa thanh toán";

                            db.HOADONs.Add(new HOADON
                            {
                                MaHD = maHD,
                                MSSV = sv.MSSV,
                                MaHopDong = hopDong.MaHD,
                                MaDN = maDN,

                                Thang = thang,
                                Nam = nam,

                                TienPhong = sv.PHONG.GiaPhong,
                                TienDien = tienDienMoiSV,
                                TienNuoc = tienNuocMoiSV,

                                TrangThaiHD = trangThaiHD,
                                NgayHH = ngayHH,
                                CreatedAt = DateTime.Now
                            });
                           
                            soHoaDonTaoMoi++;
                        }
                    }

                    db.SaveChanges();
                    tran.Commit();

                    return soHoaDonTaoMoi;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public object LayDanhSachHoaDon(string trangThai = "Tất cả")
        {
            using (var db = new DMIS_dbEntities())
            {
                var query = db.HOADONs.AsQueryable();

                if (trangThai != "Tất cả")
                    query = query.Where(h => h.TrangThaiHD == trangThai);

                return query
                    .OrderByDescending(h => h.Nam)
                    .ThenByDescending(h => h.Thang)
                    .Select(h => new
                    {
                        h.MaHD,
                        h.MSSV,
                        Phong = h.SINHVIEN.MaPHG,
                        h.Thang,
                        h.Nam,
                        h.TienPhong,
                        h.TienDien,
                        h.TienNuoc,
                        h.TongTien,
                        h.TrangThaiHD,
                        h.NgayHH,
                        h.MaDN
                    })
                    .ToList();
            }
        }
    }
}