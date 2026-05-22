using DMIS.DataAccess;
using System;
using System.Linq;
using static DMIS.Services.SinhVienService;

namespace DMIS.Services
{
    public class SVInfo
    {
        public string MSSV { get; set; }
        public string HoLot { get; set; }
        public string Ten { get; set; }
        public string SDT { get; set; }
        public string EmailEdu { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DoiTuongUuTien { get; set; }
        public string DiaChi_ChiTiet { get; set; }
        public string DiaChi_Tinh { get; set; }

        public string MaPHG { get; set; }
        public DateTime? NgayBD { get; set; }
        public DateTime? NgayKT { get; set; }
        public string TrangThaiHD { get; set; }
    }
    public class SinhVienService
    {       
        public object LayDanhSachSinhVien()
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.SINHVIENs
                    .Select(sv => new
                    {
                        sv.MSSV,
                        sv.HoLot,
                        sv.Ten,
                        sv.SDT,
                        sv.EmailEdu,
                        sv.GioiTinh,
                        sv.NgaySinh,
                        sv.MaPHG,
                        sv.MaLoaiUT,
                        sv.DiaChi_ChiTiet,
                        sv.DiaChi_Tinh,
                        TrangThai = sv.TrangThai == "ACTIVE" ? "Đang ở" :
                                    sv.TrangThai == "TEMPORARY_ABSENT" ? "Tạm vắng" :
                                    sv.TrangThai == "LEFT" ? "Đã rời" :
                                    sv.TrangThai,
                        MaHopDong = db.HOPDONGs
                                .Where(hd => hd.MSSV == sv.MSSV)
                                .OrderByDescending(hd => hd.NgayBD)
                                .Select(hd => hd.MaHD)
                                .FirstOrDefault(),
                       NgayBD = db.HOPDONGs
                                .Where(hd => hd.MSSV == sv.MSSV)
                                .OrderByDescending(hd => hd.NgayBD)
                                .Select(hd => hd.NgayBD)
                                .FirstOrDefault(),
                       NgayKT = db.HOPDONGs
                                .Where(hd => hd.MSSV == sv.MSSV)
                                .OrderByDescending(hd => hd.NgayBD)
                                .Select(hd => hd.NgayKT)
                                .FirstOrDefault(),
                       TrangThaiHD = db.HOPDONGs
                                .Where(hd => hd.MSSV == sv.MSSV)
                                .OrderByDescending(hd => hd.NgayBD)
                                .Select(hd => hd.TrangThaiHD)
                                .FirstOrDefault()
                    })
                    .ToList();
            }
        }
        public object LayDanhSachDoiTuongUuTien()
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.DOITUONGUUTIENs.OrderByDescending(x => x.DiemUT).ToList();
            }
        }
        public object TimSinhVien(string key)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.SINHVIENs
                    .Where(sv =>
                        sv.MSSV.Contains(key) ||
                        sv.Ten.Equals(key) ||
                        sv.MaPHG.Contains(key))
                    .Select(sv => new
                    {
                        sv.MSSV,
                        sv.HoLot,
                        sv.Ten,
                        sv.SDT,
                        sv.EmailEdu,
                        sv.GioiTinh,
                        sv.NgaySinh,
                        sv.MaPHG,
                        sv.MaLoaiUT,
                        sv.DiaChi_ChiTiet,
                        sv.DiaChi_Tinh,

                        TrangThai = sv.TrangThai == "ACTIVE" ? "Đang ở" :
                                    sv.TrangThai == "TEMPORARY_ABSENT" ? "Tạm vắng" :
                                    sv.TrangThai == "LEFT" ? "Đã rời" :
                                    sv.TrangThai,

                        MaHopDong = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV)
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.MaHD)
                            .FirstOrDefault(),

                        NgayBD = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV)
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.NgayBD)
                            .FirstOrDefault(),

                        NgayKT = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV)
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.NgayKT)
                            .FirstOrDefault(),

                        TrangThaiHD = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV)
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.TrangThaiHD)
                            .FirstOrDefault()
                    })
                    .ToList();
            }
        }

        public void ThemSinhVienVaHopDong(SINHVIEN sv, DateTime ngayBD, DateTime ngayKT, string trangThaiHD)
        {
            using (var db = new DMIS_dbEntities())
            {
                db.SINHVIENs.Add(sv);

                if (!string.IsNullOrWhiteSpace(sv.MaPHG))
                {
                    string maHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    HOPDONG hd = new HOPDONG
                    {
                        MaHD = maHD,
                        MSSV = sv.MSSV,
                        MaPHG = sv.MaPHG,
                        NgayBD = ngayBD.Date,
                        NgayKT = ngayKT.Date,
                        TrangThaiHD = trangThaiHD,
                        DieuKhoan = "Hợp đồng lưu trú ký túc xá"
                    };

                    db.HOPDONGs.Add(hd);
                }

                db.SaveChanges();
            }
        }

        public void SuaSinhVienVaHopDong(SINHVIEN svMoi, DateTime ngayBD, DateTime ngayKT, string trangThaiHD)
        {
            using (var db = new DMIS_dbEntities())
            {
                var sv = db.SINHVIENs.FirstOrDefault(x => x.MSSV == svMoi.MSSV);

                if (sv == null)
                    throw new Exception("Không tìm thấy sinh viên.");

                sv.HoLot = svMoi.HoLot;
                sv.Ten = svMoi.Ten;
                sv.SDT = svMoi.SDT;
                sv.EmailEdu = svMoi.EmailEdu;
                sv.GioiTinh = svMoi.GioiTinh;
                sv.NgaySinh = svMoi.NgaySinh;
                sv.MaPHG = svMoi.MaPHG;
                sv.MaLoaiUT = svMoi.MaLoaiUT;
                sv.DiaChi_ChiTiet = svMoi.DiaChi_ChiTiet;
                sv.DiaChi_Tinh = svMoi.DiaChi_Tinh;
                sv.TrangThai = svMoi.TrangThai;

                var hd = db.HOPDONGs
                    .FirstOrDefault(x => x.MSSV == svMoi.MSSV && x.TrangThaiHD == "ACTIVE");

                if (hd != null)
                {
                    hd.MaPHG = svMoi.MaPHG;
                    hd.NgayBD = ngayBD.Date;
                    hd.NgayKT = ngayKT.Date;
                    hd.TrangThaiHD = "ACTIVE";
                }
                else if (!string.IsNullOrWhiteSpace(svMoi.MaPHG))
                {
                    HOPDONG hdMoi = new HOPDONG
                    {
                        MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = svMoi.MSSV,
                        MaPHG = svMoi.MaPHG,
                        NgayBD = ngayBD.Date,
                        NgayKT = ngayKT.Date,
                        TrangThaiHD = "ACTIVE",
                        DieuKhoan = "Hợp đồng lưu trú ký túc xá"
                    };

                    db.HOPDONGs.Add(hdMoi);
                }

                db.SaveChanges();
            }
        }
        public SVInfo LaySvInfo(string mssv)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.SINHVIENs
                    .Where(sv => sv.MSSV == mssv)
                    .Select(sv => new SVInfo
                    {
                        MSSV = sv.MSSV,
                        HoLot = sv.HoLot,
                        Ten = sv.Ten,
                        SDT = sv.SDT,
                        EmailEdu = sv.EmailEdu,
                        NgaySinh = sv.NgaySinh,
                        GioiTinh = sv.GioiTinh,

                        DoiTuongUuTien = db.DOITUONGUUTIENs
                            .Where(ut => ut.MaLoaiUT == sv.MaLoaiUT)
                            .Select(ut => ut.TenLoaiUT)
                            .FirstOrDefault(),

                        DiaChi_ChiTiet = sv.DiaChi_ChiTiet,
                        DiaChi_Tinh = sv.DiaChi_Tinh,
                        MaPHG = sv.MaPHG,

                        NgayBD = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "ACTIVE")
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => (DateTime?)hd.NgayBD)
                            .FirstOrDefault(),

                        NgayKT = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "ACTIVE")
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => (DateTime?)hd.NgayKT)
                            .FirstOrDefault(),

                        TrangThaiHD = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "ACTIVE")
                            .OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.TrangThaiHD)
                            .FirstOrDefault()
                    })
                    .FirstOrDefault();
            }
        }
        public void XoaSinhVien(string mssv)
        {          
            using (var db = new DMIS_dbEntities())
            {
                var sv = db.SINHVIENs.FirstOrDefault(x => x.MSSV == mssv);

                if (sv == null)
                    throw new Exception("Không tìm thấy sinh viên.");

                // 1. Xóa thanh toán trước vì THANHTOAN phụ thuộc HOADON
                var dsThanhToan = db.THANHTOANs
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.THANHTOANs.RemoveRange(dsThanhToan);

                // 2. Xóa hóa đơn vì HOADON phụ thuộc SINHVIEN và HOPDONG
                var dsHoaDon = db.HOADONs
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.HOADONs.RemoveRange(dsHoaDon);

                // 3. Xóa sự cố
                var dsSuCo = db.SUCOes
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.SUCOes.RemoveRange(dsSuCo);

                // 4. Xóa tạm vắng
                var dsTamVang = db.TAMVANGs
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.TAMVANGs.RemoveRange(dsTamVang);

                // 5. Xóa lưu trú
                var dsLuuTru = db.LUUTRUs
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.LUUTRUs.RemoveRange(dsLuuTru);

                // 6. Xóa đơn đăng ký
                var dsDonDangKy = db.DONDANGKies
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.DONDANGKies.RemoveRange(dsDonDangKy);

                // 7. Xóa hợp đồng sau khi đã xóa hóa đơn
                var dsHopDong = db.HOPDONGs
                    .Where(x => x.MSSV == mssv)
                    .ToList();
                db.HOPDONGs.RemoveRange(dsHopDong);

                // 8. Xóa sinh viên cuối cùng
                db.SINHVIENs.Remove(sv);

                db.SaveChanges();
            }
                      

        }
    }
}