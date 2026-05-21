using System;
using System.Linq;
using DMIS.DataAccess;
using System.Data.Entity.Core.Objects;

namespace DMIS.Services
{
    public class HopDongService
    {
        public object LayDSHopDong()
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.HOPDONGs
                    .Select(h => new
                    {
                        h.MaHD,
                        h.MSSV,
                        HoLot = h.SINHVIEN.HoLot,
                        Ten = h.SINHVIEN.Ten,
                        h.MucPhi,
                        h.MaPHG,
                        h.NgayBD,
                        h.NgayKT,
                        TrangThai =
                            h.TrangThaiHD == "ACTIVE" ? "Còn hạn" :
                            h.TrangThaiHD == "EXPIRED" ? "Hết hạn" :
                            "Đã kết thúc"
                    })
                    .ToList();
            }
        }

        public object TimHopDong(string keyword)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.HOPDONGs
                    .Where(h =>
                        h.MaHD.Contains(keyword) ||
                        h.MSSV.Contains(keyword) ||
                        h.SINHVIEN.Ten.Equals(keyword) ||                        
                        h.MaPHG.Contains(keyword))
                    .Select(h => new
                    {
                        h.MaHD,
                        h.MSSV,
                        HoLot = h.SINHVIEN.HoLot,
                        Ten = h.SINHVIEN.Ten,
                        h.MucPhi,
                        h.MaPHG,
                        h.NgayBD,
                        h.NgayKT,
                        TrangThai =
                            h.TrangThaiHD == "ACTIVE" ? "Còn hạn" :
                            h.TrangThaiHD == "EXPIRED" ? "Hết hạn" :
                            "Đã kết thúc"
                    })
                    .ToList();
            }
        }

        public string TaoHopDong(string mssv, DateTime ngayBD, DateTime ngayKT, decimal tienCoc)
        {
            using (var db = new DMIS_dbEntities())
            {
                if (tienCoc <= 0)
                    tienCoc = 500000;

                var maHDOut = new ObjectParameter("MaHD_OUT", typeof(string));

                db.sp_TaoHopDong(mssv,ngayBD,ngayKT,tienCoc,"Hợp đồng lưu trú ký túc xá",maHDOut);

                return maHDOut.Value?.ToString();
            }
        }

        public void SuaNgayKT(string maHD, DateTime ngayKT)
        {
            using (var db = new DMIS_dbEntities())
            {
                var hd = db.HOPDONGs.FirstOrDefault(x => x.MaHD == maHD);

                if (hd == null)
                    throw new Exception("Không tìm thấy hợp đồng.");

                if (hd.TrangThaiHD == "TERMINATED")
                    throw new Exception("Hợp đồng đã kết thúc, không thể sửa.");

                if (ngayKT <= hd.NgayBD)
                    throw new Exception("Ngày kết thúc phải sau ngày bắt đầu.");

                hd.NgayKT = ngayKT;

                if (ngayKT < DateTime.Now.Date)
                    hd.TrangThaiHD = "EXPIRED";
                else
                    hd.TrangThaiHD = "ACTIVE";

                db.SaveChanges();
            }
        }

        public void KetThucHopDong(string maHD)
        {
            using (var db = new DMIS_dbEntities())
            {
                var hd = db.HOPDONGs.FirstOrDefault(x => x.MaHD == maHD);

                if (hd == null)
                    throw new Exception("Không tìm thấy hợp đồng.");

                if (hd.TrangThaiHD == "TERMINATED")
                    throw new Exception("Hợp đồng này đã được kết thúc trước đó.");

                hd.TrangThaiHD = "TERMINATED";
                hd.NgayKT = DateTime.Now.Date;

                db.SaveChanges();
            }
        }
    }
}