using DMIS.DataAccess;
using System.Linq;

namespace DMIS.Services
{
    public class BaoCaoService
    {
        public TkBaoCao LayThongKe(int thang, int nam)
        {
            using (var db = new DMIS_dbEntities())
            {
                var tk = db.VW_TK_BAO_CAO_THANG.FirstOrDefault(x => x.Thang == thang && x.Nam == nam);

                if (tk == null)
                    return null;

                return new TkBaoCao
                {
                    SoLuongSinhVienLuuTru = tk.SoLuongSinhVienLuuTru,
                    SoLuongPhong = tk.SoLuongPhong ?? 0,
                    SoLuongPhongTrong0Nguoi = tk.SoLuongPhongTrong0Nguoi ?? 0,
                    SoLuongPhongConThieuNguoi = tk.SoLuongPhongConThieuNguoi ?? 0,
                    TyLeLapDay = tk.TyLeLapDay ?? 0,
                    TongDoanhThu = tk.TongDoanhThu,
                    SinhVienNo = tk.SinhVienNo
                };
            }
        }
    }

    public class TkBaoCao
    {
        public int SoLuongSinhVienLuuTru { get; set; }
        public int SoLuongPhong { get; set; }
        public int SoLuongPhongTrong0Nguoi { get; set; }
        public int SoLuongPhongConThieuNguoi { get; set; }
        public decimal TyLeLapDay { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int SinhVienNo { get; set; }
    }
}