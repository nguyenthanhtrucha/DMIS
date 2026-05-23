using System;
using System.Linq;
using DMIS.DataAccess;

namespace DMIS.Services
{
    public class TraPhongService
    {
        public string TaoMaTraPhong()
        {
            // TP + yyyyMMddHHmmss = 16 ký tự, không vượt VARCHAR(20)
            return "TP" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        public void GuiDonTraPhong(string mssv, DateTime ngayTraPhong, string dieuKienHopDong)
        {
            using (var db = new DMIS_dbEntities())
            {
                bool daCoDonChoDuyet = db.DONTRAPHONGs.Any(x =>
                    x.MSSV == mssv &&
                    x.KQTraPHG == "Chờ duyệt");

                if (daCoDonChoDuyet)
                    throw new Exception("Bạn đã có đơn trả phòng đang chờ duyệt.");

                bool svTonTai = db.SINHVIENs.Any(x => x.MSSV == mssv);

                if (!svTonTai)
                    throw new Exception("Không tìm thấy sinh viên.");

                var don = new DONTRAPHONG
                {
                    MaTraPHG = TaoMaTraPhong(),
                    MSSV = mssv,
                    NgayTraPHG = ngayTraPhong.Date,
                    DieuKienHpD = dieuKienHopDong,
                    KQTraPHG = "Chờ duyệt",
                    CreatedAt = DateTime.Now
                };

                db.DONTRAPHONGs.Add(don);
                db.SaveChanges();
            }
        }

        public object LayDonTraPhongCuaSV(string mssv)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.DONTRAPHONGs
                    .Where(x => x.MSSV == mssv)
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new
                    {
                        x.MaTraPHG,
                        x.MSSV,
                        x.NgayTraPHG,
                        x.DieuKienHpD,
                        x.KQTraPHG
                    })
                    .ToList();
            }
        }

        public object LayTatCaDonTraPhong(string trangThai)
        {
            using (var db = new DMIS_dbEntities())
            {
                var query = db.DONTRAPHONGs
                    .Join(db.SINHVIENs,
                        tp => tp.MSSV,
                        sv => sv.MSSV,
                        (tp, sv) => new
                        {
                            tp.MaTraPHG,
                            tp.MSSV,
                            HoTen = sv.HoLot + " " + sv.Ten,

                            Phong = db.HOPDONGs
                                .Where(hd => hd.MSSV == tp.MSSV)
                                .OrderByDescending(hd => hd.NgayKT)
                                .Select(hd => hd.MaPHG)
                                .FirstOrDefault() ?? sv.MaPHG,

                            tp.NgayTraPHG,

                            NgayKetThucHopDong = db.HOPDONGs
                                .Where(hd => hd.MSSV == tp.MSSV)
                                .OrderByDescending(hd => hd.NgayKT)
                                .Select(hd => (DateTime?)hd.NgayKT)
                                .FirstOrDefault(),

                            tp.DieuKienHpD,
                            tp.KQTraPHG,
                            tp.CreatedAt
                        });

                if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                {
                    query = query.Where(x => x.KQTraPHG == trangThai);
                }

                return query
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }

        public void CapNhatTrangThaiDonTraPhong(string maTraPhong, string ketQua)
        {
            using (var db = new DMIS_dbEntities())
            {
                if (ketQua != "Đã duyệt" && ketQua != "Từ chối")
                    throw new Exception("Trạng thái đơn không hợp lệ.");

                var don = db.DONTRAPHONGs.FirstOrDefault(x => x.MaTraPHG == maTraPhong);

                if (don == null)
                    throw new Exception("Không tìm thấy đơn trả phòng.");

                if (don.KQTraPHG != "Chờ duyệt")
                    throw new Exception("Đơn này đã được xử lý.");

                don.KQTraPHG = ketQua;

                db.SaveChanges();
            }
        }
    }
}