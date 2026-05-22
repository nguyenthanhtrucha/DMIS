using DMIS.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        // =========================================================
        // LẤY DANH SÁCH ĐỐI TƯỢNG ƯU TIÊN
        // Dùng cho ComboBox cbDTUT ở FrmDangKy
        // =========================================================
        public List<DOITUONGUUTIEN> LayDanhSachDoiTuongUuTien()
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.DOITUONGUUTIENs.OrderByDescending(x => x.DiemUT).ToList();
            }
        }

        public DangKyResult GuiDonDangKy(string mssv,string hoLot, string ten,string email,string sdt,string gioiTinh,DateTime ngaySinh,string tinh, string diaChiChiTiet,string maLoaiUT,string minhChungPath,string matKhauRandom)
        {
            using (var db = new DMIS_dbEntities())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    // 1. Kiểm tra trùng
                    if (db.SINHVIENs.Any(x => x.MSSV == mssv))
                        return Fail("Sinh viên này đã tồn tại!");

                    if (db.SINHVIENs.Any(x => x.EmailEdu == email))
                        return Fail("Email này đã tồn tại!");

                    if (db.TAIKHOANs.Any(x => x.MaTK == mssv))
                        return Fail("MSSV này đã có tài khoản!");

                    // 2. Lấy điểm ưu tiên
                    var doiTuongUT = db.DOITUONGUUTIENs
                        .FirstOrDefault(x => x.MaLoaiUT == maLoaiUT);

                    double diemUT = doiTuongUT != null ? doiTuongUT.DiemUT : 0;

                    // 3. Tạo SINHVIEN tạm
                    // Chưa có tài khoản, chưa có phòng
                    SINHVIEN sv = new SINHVIEN
                    {
                        MSSV = mssv,
                        HoLot = hoLot,
                        Ten = ten,
                        GioiTinh = gioiTinh,
                        NgaySinh = ngaySinh,
                        EmailEdu = email,
                        SDT = sdt,
                        DiaChi_Tinh = tinh,
                        DiaChi_ChiTiet = diaChiChiTiet,
                        TrangThai = "ACTIVE",
                        MaTK = null,
                        MaPHG = null,
                        MaLoaiUT = maLoaiUT,
                        CreatedAt = DateTime.Now
                    };

                    db.SINHVIENs.Add(sv);

                    // 4. Tạo đơn đăng ký PENDING
                    DONDANGKY don = new DONDANGKY
                    {
                        MaDK = "DK" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        NgayDK = DateTime.Now.Date,
                        DiemUT = diemUT,
                        MinhChung = minhChungPath,
                        TrangThaiDK = "PENDING",
                        CreatedAt = DateTime.Now
                    };

                    db.DONDANGKies.Add(don);

                    // 5. Xét duyệt tự động
                    // Do đơn hiện tại là đơn mới, hệ thống xét theo:
                    // - điểm ưu tiên cao hơn
                    // - cùng điểm thì ngày đăng ký sớm hơn
                    // Với thao tác đăng ký đơn lẻ, nếu còn phòng phù hợp thì duyệt ngay.
                    PHONG phongDuocCap = db.PHONGs
                        .Where(p =>
                            p.KHUVUC.GioiTinh == gioiTinh &&
                            p.TrangThaiPHG == "AVAILABLE" &&
                            p.SoLuongHienTai < p.SucChua)
                        .OrderBy(p => Guid.NewGuid())
                        .FirstOrDefault();

                    // 6. Nếu không có phòng phù hợp
                    if (phongDuocCap == null)
                    {
                        db.SaveChanges();
                        tran.Commit();

                        return new DangKyResult
                        {
                            Success = true,
                            Message = "Đã ghi nhận đơn đăng ký. Hiện chưa còn phòng phù hợp.",
                            TaiKhoan = null,
                            MatKhau = null,
                            MaPhong = null
                        };
                    }

                    // 7. Nếu có phòng thì duyệt đơn
                    don.TrangThaiDK = "APPROVED";

                    // 8. Tạo tài khoản
                    TAIKHOAN tk = new TAIKHOAN
                    {
                        MaTK = mssv,
                        MatKhau = matKhauRandom,
                        VaiTro = "STUDENT",
                        CreatedAt = DateTime.Now
                    };

                    db.TAIKHOANs.Add(tk);

                    // 9. Cập nhật sinh viên sau khi được duyệt
                    sv.MaTK = mssv;
                    sv.MaPHG = phongDuocCap.MaPHG;

                    // 10. Cập nhật số lượng phòng
                    phongDuocCap.SoLuongHienTai++;

                    if (phongDuocCap.SoLuongHienTai >= phongDuocCap.SucChua)
                        phongDuocCap.TrangThaiPHG = "FULL";

                    // 11. Tạo hợp đồng
                    HOPDONG hd = new HOPDONG
                    {
                        MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        MaPHG = phongDuocCap.MaPHG,

                        NgayBD = DateTime.Now.Date,
                        NgayKT = DateTime.Now.Date.AddMonths(6),

                        // THÊM DÒNG NÀY
                        MucPhi = 550000,

                        DieuKhoan = "Hợp đồng lưu trú KTX",
                        TrangThaiHD = "ACTIVE",
                        CreatedAt = DateTime.Now
                    };

                    db.HOPDONGs.Add(hd);

                    // 12. Tạo lưu trú cho sinh viên sau khi đã được phân phòng
                    LUUTRU lt = new LUUTRU
                    {
                        MaLT = "LT" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MSSV = mssv,
                        MaPHG = phongDuocCap.MaPHG,
                        NgayVao = DateTime.Now.Date,
                        NgayRoi = null,
                        TrangThai = "ACTIVE",
                        CreatedAt = DateTime.Now
                    };

                    db.LUUTRUs.Add(lt);

                    // 13. Lưu toàn bộ
                    db.SaveChanges();
                    tran.Commit();

                    return new DangKyResult
                    {
                        Success = true,
                        Message = "Đăng ký thành công! Hệ thống đã duyệt đơn đăng ký. ",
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

                    return Fail("Lỗi đăng ký:\n" + error);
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

    }
}

