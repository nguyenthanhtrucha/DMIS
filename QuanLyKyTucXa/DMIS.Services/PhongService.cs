using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;

namespace DMIS.Services
{
    public class PhongService
    {
        public object LayDanhSachPhong(string trangThai, string gioiTinh)
        {
            using (var db = new DMIS_dbEntities())
            {
                var query = db.PHONGs.AsQueryable();

                if (trangThai != "Tất cả")
                    query = query.Where(p => p.TrangThaiPHG == trangThai);

                if (gioiTinh != "Tất cả")
                    query = query.Where(p => p.KHUVUC.GioiTinh == gioiTinh);

                return query.Select(p => new
                {
                    MaPhong = p.MaPHG,
                    KhuVuc = p.MaKV,
                    GioiTinh = p.KHUVUC.GioiTinh,
                    SucChua = p.SucChua,
                    SoLuongHienTai = p.SoLuongHienTai,
                    GiaPhong = p.GiaPhong,
                    TrangThai = p.TrangThaiPHG
                }).ToList();
            }
        }

        public object TimPhong(string maPhong)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.PHONGs
                    .Where(p => p.MaPHG.Contains(maPhong))
                    .Select(p => new
                    {
                        MaPhong = p.MaPHG,
                        KhuVuc = p.MaKV,
                        GioiTinh = p.KHUVUC.GioiTinh,
                        SucChua = p.SucChua,
                        SoLuongHienTai = p.SoLuongHienTai,
                        GiaPhong = p.GiaPhong,
                        TrangThai = p.TrangThaiPHG
                    }).ToList();
            }
        }

        public bool ThemPhong(string maPhong)
        {
            using (var db = new DMIS_dbEntities())
            {
                if (db.PHONGs.Any(p => p.MaPHG == maPhong))
                    return false;

                string maKV;

                if (maPhong.StartsWith("A"))
                    maKV = "A";
                else if (maPhong.StartsWith("B"))
                    maKV = "B";
                else
                    return false;

                var phong = new PHONG
                {
                    MaPHG = maPhong,
                    MaKV = maKV,
                    SucChua = 6,
                    SoLuongHienTai = 0,
                    GiaPhong = 500000,
                    TrangThaiPHG = "Còn trống",
                    CreatedAt = DateTime.Now
                };

                db.PHONGs.Add(phong);
                db.SaveChanges();

                return true;
            }
        }

        public bool XoaPhong(string maPhong)
        {
            using (var db = new DMIS_dbEntities())
            {
                var phong = db.PHONGs.FirstOrDefault(p => p.MaPHG == maPhong);

                if (phong == null)
                    return false;

                if (phong.SoLuongHienTai > 0)
                    return false;

                db.PHONGs.Remove(phong);
                db.SaveChanges();

                return true;
            }
        }
    }
}
