using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;
using System.IO;

namespace DMIS.Services
{
    public class GiaHanService
    {
        private readonly string filePath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "giahan_config.txt");

        public void LuuDotGiaHan(bool moDot, DateTime ngayGiaHanDen)
        {
            File.WriteAllText(filePath, moDot + "|" + ngayGiaHanDen.ToString("yyyy-MM-dd"));
        }

        public bool LayTrangThaiMoDot()
        {
            if (!File.Exists(filePath)) return false;

            string[] parts = File.ReadAllText(filePath).Split('|');

            return parts.Length == 2 && bool.Parse(parts[0]);
        }

        public DateTime? LayNgayGiaHanDen()
        {
            if (!File.Exists(filePath)) return null;

            string[] parts = File.ReadAllText(filePath).Split('|');

            if (parts.Length != 2) return null;

            return DateTime.Parse(parts[1]);
        }

        public HOPDONG LayHopDongHienTai(string mssv)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.HOPDONGs
                    .Where(hd => hd.MSSV == mssv &&
                                 hd.TrangThaiHD == "Còn hiệu lực")
                    .OrderByDescending(hd => hd.NgayKT)
                    .FirstOrDefault();
            }
        }

        public void GiaHanHopDong(string mssv, bool dongYGiaHan)
        {
            if (!dongYGiaHan)
                throw new Exception("Bạn đã chọn không gia hạn.");

            if (!LayTrangThaiMoDot())
                throw new Exception("Hiện tại chưa mở đợt đăng ký gia hạn.");

            DateTime? ngayGiaHanDen = LayNgayGiaHanDen();

            if (ngayGiaHanDen == null)
                throw new Exception("Admin chưa chọn ngày gia hạn.");

            using (var db = new DMIS_dbEntities())
            {
                var hopDong = db.HOPDONGs
                    .Where(hd => hd.MSSV == mssv &&
                                 hd.TrangThaiHD == "Còn hiệu lực")
                    .OrderByDescending(hd => hd.NgayKT)
                    .FirstOrDefault();

                if (hopDong == null)
                    throw new Exception("Sinh viên chưa có hợp đồng còn hiệu lực.");

                if (ngayGiaHanDen.Value <= hopDong.NgayKT)
                    throw new Exception("Ngày gia hạn mới phải lớn hơn ngày kết thúc hợp đồng hiện tại.");

                DateTime ngayMoUuTien = hopDong.NgayKT.AddMonths(-1);

                if (DateTime.Now.Date < ngayMoUuTien)
                    throw new Exception("Chưa đến thời gian được gia hạn. Sinh viên chỉ được gia hạn trước 1 tháng.");

                hopDong.NgayKT = ngayGiaHanDen.Value.Date;

                db.SaveChanges();
            }
        }
    }
}
