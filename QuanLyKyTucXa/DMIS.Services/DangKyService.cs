using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;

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
        public DangKyResult GuiDonDangKy(
           string mssv,
           string hoLot,
           string ten,
           string email,
           string sdt,
           string gioiTinh,
           int namSinh,
           string tinh,
           string diaChiChiTiet,
           string maLoaiUT,
           string minhChungPath,
           string matKhauRandom)
        {
            using (var db = new DMIS_dbEntities())
            {
                if (db.TAIKHOANs.Any(x => x.MaTK == mssv))
                    return Fail("MSSV này đã có tài khoản!");

                if (db.SINHVIENs.Any(x => x.MSSV == mssv))
                    return Fail("Sinh viên này đã tồn tại!");

                if (db.SINHVIENs.Any(x => x.EmailEdu == email))
                    return Fail("Email này đã tồn tại!");

                var doiTuongUT = db.DOITUONGUUTIENs
                    .FirstOrDefault(x => x.MaLoaiUT == maLoaiUT);

                double diemUT = doiTuongUT != null ? doiTuongUT.DiemUT : 0;

                var phong = db.PHONGs
                    .Where(p => p.KHUVUC.GioiTinh == gioiTinh
                             && p.TrangThaiPHG == "AVAILABLE"
                             && p.SoLuongHienTai < p.SucChua)
                    .OrderBy(p => p.SoLuongHienTai)
                    .FirstOrDefault();

                if (phong == null)
                    return Fail("Không còn phòng phù hợp. Đơn không được duyệt.");

                TAIKHOAN tk = new TAIKHOAN
                {
                    MaTK = mssv,
                    MatKhau = matKhauRandom,
                    VaiTro = "STUDENT",
                    CreatedAt = DateTime.Now
                };

                SINHVIEN sv = new SINHVIEN
                {
                    MSSV = mssv,
                    HoLot = hoLot,
                    Ten = ten,
                    GioiTinh = gioiTinh,
                    NamSinh = namSinh,
                    EmailEdu = email,
                    SDT = sdt,
                    DiaChi_Tinh = tinh,
                    DiaChi_ChiTiet = diaChiChiTiet,
                    TrangThai = "ACTIVE",
                    MaTK = mssv,
                    MaPHG = phong.MaPHG,
                    MaLoaiUT = maLoaiUT,
                    CreatedAt = DateTime.Now
                };

                DONDANGKY don = new DONDANGKY
                {
                    MaDK = "DK" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    MSSV = mssv,
                    NgayDK = DateTime.Now,
                    DiemUT = diemUT,
                    MinhChung = minhChungPath,
                    TrangThaiDK = "APPROVED",
                    CreatedAt = DateTime.Now
                };

                HOPDONG hd = new HOPDONG
                {
                    MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    MSSV = mssv,
                    MaPHG = phong.MaPHG,
                    NgayBD = DateTime.Now.Date,
                    NgayKT = DateTime.Now.Date.AddMonths(6),
                    DieuKhoan = "Hợp đồng lưu trú ký túc xá",
                    TrangThaiHD = "ACTIVE",
                    CreatedAt = DateTime.Now
                };

                LUUTRU lt = new LUUTRU
                {
                    MaLT = "LT" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    MSSV = mssv,
                    MaPHG = phong.MaPHG,
                    NgayVao = DateTime.Now.Date,
                    NgayRoi = null,
                    TrangThai = "ACTIVE",
                    CreatedAt = DateTime.Now
                };

                phong.SoLuongHienTai++;

                if (phong.SoLuongHienTai >= phong.SucChua)
                    phong.TrangThaiPHG = "FULL";

                db.TAIKHOANs.Add(tk);
                db.SINHVIENs.Add(sv);
                db.DONDANGKies.Add(don);
                db.HOPDONGs.Add(hd);
                db.LUUTRUs.Add(lt);

                db.SaveChanges();

                return new DangKyResult
                {
                    Success = true,
                    Message = "Đăng ký thành công và đã được duyệt!",
                    TaiKhoan = mssv,
                    MatKhau = matKhauRandom,
                    MaPhong = phong.MaPHG
                };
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
    }
    }

