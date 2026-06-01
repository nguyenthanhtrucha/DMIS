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
                        TrangThai = sv.TrangThai == "Đang ở" ? "Đang ở" :
                                    sv.TrangThai == "Tạm vắng" ? "Tạm vắng" :
                                    sv.TrangThai == "Đã rời" ? "Đã rời" :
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

                        TrangThai = sv.TrangThai == "Đang ở" ? "Đang ở" :
                                    sv.TrangThai == "Tạm vắng" ? "Tạm vắng" :
                                    sv.TrangThai == "Đã rời" ? "Đã rời" :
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

                var hd = db.HOPDONGs
                    .FirstOrDefault(x => x.MSSV == svMoi.MSSV);

                if (hd == null)
                    throw new Exception("Sinh viên chưa có hợp đồng nên không thể sửa thông tin.");

                if (hd.TrangThaiHD != "Còn hiệu lực")
                    throw new Exception("Chỉ được sửa thông tin sinh viên khi hợp đồng còn hiệu lực.");

                if (hd.NgayKT < DateTime.Now.Date)
                    throw new Exception("Hợp đồng đã hết hạn nên không thể sửa thông tin sinh viên.");

                if (ngayKT.Date <= ngayBD.Date)
                    throw new Exception("Ngày kết thúc hợp đồng phải sau ngày bắt đầu.");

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

                hd.MaPHG = svMoi.MaPHG;
                hd.NgayBD = ngayBD.Date;
                hd.NgayKT = ngayKT.Date;
                hd.TrangThaiHD = "Còn hiệu lực";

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
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "Còn hiệu lực").OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => (DateTime?)hd.NgayBD)
                            .FirstOrDefault(),

                        NgayKT = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "Còn hiệu lực").OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => (DateTime?)hd.NgayKT)
                            .FirstOrDefault(),

                        TrangThaiHD = db.HOPDONGs
                            .Where(hd => hd.MSSV == sv.MSSV && hd.TrangThaiHD == "Còn hiệu lực").OrderByDescending(hd => hd.NgayBD)
                            .Select(hd => hd.TrangThaiHD)
                            .FirstOrDefault()
                    })
                    .FirstOrDefault();
            }
        }
        public void XoaSinhVien(string mssv)
        {
            using (var db = new DMIS_dbEntities())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var sv = db.SINHVIENs.FirstOrDefault(x => x.MSSV == mssv);

                    if (sv == null)
                        throw new Exception("Không tìm thấy sinh viên.");
                  
                    var hopDong = db.HOPDONGs.FirstOrDefault(x => x.MSSV == mssv);

                    if (hopDong != null &&
                        hopDong.TrangThaiHD == "Còn hiệu lực" &&
                        hopDong.NgayKT >= DateTime.Now.Date)
                    {
                        throw new Exception("Không thể xóa sinh viên vì hợp đồng vẫn còn hiệu lực.");
                    }
                    string maPhong = sv.MaPHG;
                    string maTK = sv.MaTK;

                    // 1. Xóa thanh toán
                    var dsThanhToan = db.THANHTOANs
                        .Where(x => x.MSSV == mssv)
                        .ToList();
                    db.THANHTOANs.RemoveRange(dsThanhToan);

                    // 2. Xóa hóa đơn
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

                    // 5. Xóa đơn trả phòng
                    var dsTraPhong = db.DONTRAPHONGs
                        .Where(x => x.MSSV == mssv)
                        .ToList();
                    db.DONTRAPHONGs.RemoveRange(dsTraPhong);

                    // 6. Xóa lưu trú
                    var dsLuuTru = db.LUUTRUs
                        .Where(x => x.MSSV == mssv)
                        .ToList();
                    db.LUUTRUs.RemoveRange(dsLuuTru);

                    // 7. Xóa đơn đăng ký
                    var dsDonDangKy = db.DONDANGKies
                        .Where(x => x.MSSV == mssv)
                        .ToList();
                    db.DONDANGKies.RemoveRange(dsDonDangKy);

                    // 8. Xóa hợp đồng
                    var dsHopDong = db.HOPDONGs
                        .Where(x => x.MSSV == mssv)
                        .ToList();
                    db.HOPDONGs.RemoveRange(dsHopDong);

                    // 9. Cập nhật lại số lượng phòng nếu SV đang có phòng
                    if (!string.IsNullOrWhiteSpace(maPhong))
                    {
                        var phong = db.PHONGs.FirstOrDefault(p => p.MaPHG == maPhong);

                        if (phong != null && phong.SoLuongHienTai > 0)
                        {
                            phong.SoLuongHienTai--;

                            if (phong.TrangThaiPHG == "Đã đầy")
                                phong.TrangThaiPHG = "Còn trống";
                        }
                    }

                    // 10. Xóa sinh viên
                    db.SINHVIENs.Remove(sv);
                    db.SaveChanges();

                    // 11. Xóa tài khoản sau khi đã xóa sinh viên
                    if (!string.IsNullOrWhiteSpace(maTK))
                    {
                        var tk = db.TAIKHOANs.FirstOrDefault(x => x.MaTK == maTK);

                        if (tk != null)
                            db.TAIKHOANs.Remove(tk);
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}