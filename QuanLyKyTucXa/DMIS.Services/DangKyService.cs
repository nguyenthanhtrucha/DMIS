using DMIS.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DMIS.Services
{
    public class DangKyResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string MaPhong { get; set; }
    }

    public class DangKyService
    {
        public List<DOITUONGUUTIEN> LayDanhSachDoiTuongUuTien()
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.DOITUONGUUTIENs
                    .OrderByDescending(x => x.DiemUT)
                    .ToList();
            }
        }
        public DangKyResult GuiDonDangKy(
            string mssv,
            string hoLot,
            string ten,
            string email,
            string sdt,
            string gioiTinh,
            DateTime ngaySinh,
            string tinh,
            string diaChiChiTiet,
            string maLoaiUT,
            string minhChungPath,
            string matKhauRandom)
        {
            using (var db = new DMIS_dbEntities())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    if (db.SINHVIENs.Any(x => x.MSSV == mssv))
                        return Fail("Sinh viên này đã tồn tại!");

                    if (db.SINHVIENs.Any(x => x.EmailEdu == email))
                        return Fail("Email này đã tồn tại!");

                    if (db.TAIKHOANs.Any(x => x.MaTK == mssv))
                        return Fail("MSSV này đã có tài khoản!");

                    var doiTuongUT = db.DOITUONGUUTIENs
                        .FirstOrDefault(x => x.MaLoaiUT == maLoaiUT);

                    double diemUT = doiTuongUT != null ? doiTuongUT.DiemUT : 0;

                    SINHVIEN sv = new SINHVIEN
                    {
                        MSSV = mssv,
                        HoLot = hoLot,
                        Ten = ten,
                        GioiTinh = gioiTinh,
                        NamSinh=ngaySinh.Year,
                        NgaySinh = ngaySinh,
                        EmailEdu = email,
                        SDT = sdt,
                        DiaChi_Tinh = tinh,
                        DiaChi_ChiTiet = diaChiChiTiet,

                        // DB tiếng Việt
                        TrangThai = "Đang ở",

                        MaTK = null,
                        MaPHG = null,
                        MaLoaiUT = maLoaiUT,
                        CreatedAt = DateTime.Now
                    };

                    db.SINHVIENs.Add(sv);

                    DONDANGKY don = new DONDANGKY
                    {
                        MaDK = "DK" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        NgayDK = DateTime.Now.Date,
                        DiemUT = diemUT,
                        MinhChung = minhChungPath,

                        // DB tiếng Việt
                        TrangThaiDK = "Chờ duyệt",

                        CreatedAt = DateTime.Now
                    };

                    db.DONDANGKies.Add(don);

                    PHONG phongDuocCap = db.PHONGs
                        .Where(p =>
                            p.KHUVUC.GioiTinh == gioiTinh &&
                            p.TrangThaiPHG == "Còn trống" &&
                            p.SoLuongHienTai < p.SucChua)
                        .OrderBy(p => Guid.NewGuid())
                        .FirstOrDefault();

                    if (phongDuocCap == null)
                    {
                        tran.Rollback();
                        return Fail("Đăng ký không thành công! Hiện không còn phòng trống phù hợp.");
                    }

                    don.TrangThaiDK = "Đã duyệt";

                    TAIKHOAN tk = new TAIKHOAN
                    {
                        MaTK = mssv,
                        MatKhau = matKhauRandom,
                        VaiTro = "STUDENT",
                        CreatedAt = DateTime.Now
                    };

                    db.TAIKHOANs.Add(tk);

                    sv.MaTK = mssv;
                    sv.MaPHG = phongDuocCap.MaPHG;

                    phongDuocCap.SoLuongHienTai++;

                    if (phongDuocCap.SoLuongHienTai >= phongDuocCap.SucChua)
                        phongDuocCap.TrangThaiPHG = "Đã đầy";

                    HOPDONG hd = new HOPDONG
                    {
                        MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        MaPHG = phongDuocCap.MaPHG,
                        NgayBD = DateTime.Now.Date,
                        NgayKT = DateTime.Now.Date.AddMonths(6),
                        MucPhi = 550000,
                        DieuKhoan = "Hợp đồng lưu trú KTX",

                        // DB tiếng Việt
                        TrangThaiHD = "Còn hiệu lực",

                        CreatedAt = DateTime.Now
                    };

                    db.HOPDONGs.Add(hd);

                    LUUTRU lt = new LUUTRU
                    {
                        MaLT = "LT" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        MaPHG = phongDuocCap.MaPHG,
                        NgayVao = DateTime.Now.Date,
                        NgayRoi = null,

                        // DB tiếng Việt
                        TrangThai = "Đang ở",

                        CreatedAt = DateTime.Now
                    };

                    db.LUUTRUs.Add(lt);

                    db.SaveChanges();
                    tran.Commit();

                    return new DangKyResult
                    {
                        Success = true,
                        Message = "Đăng ký thành công! Hệ thống đã duyệt đơn đăng ký.",
                        TaiKhoan = mssv,
                        MatKhau = matKhauRandom,
                        MaPhong = phongDuocCap.MaPHG
                    };
                }
                catch (Exception ex)
                {
                    tran.Rollback();

                    string error = ex.Message;

                    if (ex.InnerException != null)
                        error += "\nInner: " + ex.InnerException.Message;

                    if (ex.InnerException?.InnerException != null)
                        error += "\nSQL: " + ex.InnerException.InnerException.Message;

                    string msg = LayThongBaoLoiDeHieu(error);
                    return Fail(msg);
                }
            }
        }

        private DangKyResult Fail(string message)
        {
            return new DangKyResult
            {
                Success = false,
                Message = message
            };
        }
        private string LayThongBaoLoiDeHieu(string error)
        {
            if (error.Contains("CK__SINHVIEN__Email"))
            {
                return "Email trường không hợp lệ!\n\n" +
                       "Email phải kết thúc bằng @ou.edu.vn.\n" +
                       "Ví dụ: 235405031ha@ou.edu.vn";
            }

            if (error.Contains("UNIQUE") && error.Contains("EmailEdu"))
            {
                return "Email này đã được sử dụng!\n\nVui lòng nhập email khác.";
            }

            if (error.Contains("PRIMARY KEY") || error.Contains("MSSV"))
            {
                return "MSSV này đã tồn tại hoặc không hợp lệ!\n\nVui lòng kiểm tra lại MSSV.";
            }

            if (error.Contains("NgaySinh") || error.Contains("NamSinh"))
            {
                return "Ngày sinh không hợp lệ!\n\nVui lòng kiểm tra lại ngày sinh.";
            }

            return "Đăng ký không thành công!\n\nVui lòng kiểm tra lại thông tin đã nhập.";
        }
    }
}