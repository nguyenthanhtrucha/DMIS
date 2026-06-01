using DMIS.DataAccess;
using System;
using System.Linq;

namespace DMIS.Services
{
    public class SuCoService
    {
        public class SuCoView
        {
            public string MaSC { get; set; }
            public string MSSV { get; set; }
            public string Phong { get; set; }
            public string MoTa { get; set; }
            public string ViTri { get; set; }
            public string MucDo { get; set; }
            public string TrangThai { get; set; }
            public DateTime? NgayBaoCao { get; set; }
            public byte[] HinhAnh { get; set; }
        }

        public void GuiSuCo(string mssv, string maPhong, string moTa, string mucDo, byte[] hinhAnh)
        {
            using (var db = new DMIS_dbEntities())
            {
                var suCo = new SUCO
                {
                    MaSC = "SC" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    MSSV = mssv,
                    MaPHG = maPhong,
                    MoTa = moTa,
                    ViTri = maPhong,
                    MucDo = mucDo,
                    HinhAnh = hinhAnh,
                    TrangThaiSC = "Chờ xử lý",
                    NgayBC = DateTime.Now.Date,
                    CreatedAt = DateTime.Now
                };

                db.SUCOes.Add(suCo);
                db.SaveChanges();
            }
        }

        public object LayDanhSachSuCo(string boLoc)
        {
            using (var db = new DMIS_dbEntities())
            {
                var query = db.SUCOes.AsQueryable();

                if (boLoc == "Hôm nay")
                {
                    DateTime today = DateTime.Today;
                    query = query.Where(sc => sc.NgayBC == today);
                }
                else if (boLoc == "Khẩn cấp")
                {
                    query = query.Where(sc => sc.MucDo == "Khẩn cấp");
                }
                else if (boLoc == "Chờ xử lý" || boLoc == "Chưa xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Chờ xử lý");
                }
                else if (boLoc == "Đang xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Đang xử lý");
                }
                else if (boLoc == "Đã xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Đã xử lý");
                }

                return query
                    .OrderBy(sc => sc.MucDo == "Khẩn cấp" ? 0 : 1)
                    .ThenByDescending(sc => sc.NgayBC)
                    .Select(sc => new
                    {
                        MaSC = sc.MaSC,
                        MSSV = sc.MSSV,
                        Phong = sc.MaPHG,
                        MoTa = sc.MoTa,
                        ViTri = sc.ViTri,
                        MucDo = sc.MucDo,
                        TrangThai = sc.TrangThaiSC,
                        NgayBaoCao = sc.NgayBC,
                    })
.ToList();
            }
        }

        public bool XacNhanXuLy(string maSC)
        {
            return CapNhatTrangThai(maSC, "Đã xử lý");
        }

        public bool CapNhatHinhAnh(string maSC, byte[] hinhAnh)
        {
            using (var db = new DMIS_dbEntities())
            {
                var sc = db.SUCOes.FirstOrDefault(x => x.MaSC == maSC);

                if (sc == null)
                    return false;

                sc.HinhAnh = hinhAnh;
                db.SaveChanges();

                return true;
            }
        }

        public bool CapNhatTrangThai(string maSC, string trangThai)
        {
            using (var db = new DMIS_dbEntities())
            {
                var sc = db.SUCOes.FirstOrDefault(x => x.MaSC == maSC);

                if (sc == null)
                    return false;

                if (sc.TrangThaiSC == "Đã xử lý")
                    return false;

                if (trangThai == "Đang xử lý" && sc.TrangThaiSC != "Chờ xử lý")
                    return false;

                if (trangThai == "Đã xử lý" && sc.TrangThaiSC != "Đang xử lý")
                    return false;

                sc.TrangThaiSC = trangThai;
                db.SaveChanges();

                return true;
            }
        }
        public byte[] LayHinhAnhSuCo(string maSC)
        {
            using (var db = new DMIS_dbEntities())
            {
                db.Database.CommandTimeout = 120;

                return db.SUCOes
                    .AsNoTracking()
                    .Where(x => x.MaSC == maSC)
                    .Select(x => x.HinhAnh)
                    .FirstOrDefault();
            }
        }

        public object LayDanhSachSuCoDeXuatExcel(string boLoc)
        {
            using (var db = new DMIS_dbEntities())
            {
                db.Database.CommandTimeout = 120;

                var query = db.SUCOes.AsQueryable();

                if (boLoc == "Hôm nay")
                {
                    DateTime today = DateTime.Today;
                    query = query.Where(sc => sc.NgayBC == today);
                }
                else if (boLoc == "Khẩn cấp")
                {
                    query = query.Where(sc => sc.MucDo == "Khẩn cấp");
                }
                else if (boLoc == "Chờ xử lý" || boLoc == "Chưa xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Chờ xử lý");
                }
                else if (boLoc == "Đang xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Đang xử lý");
                }
                else if (boLoc == "Đã xử lý")
                {
                    query = query.Where(sc => sc.TrangThaiSC == "Đã xử lý");
                }

                return query
                    .OrderBy(sc => sc.MucDo == "Khẩn cấp" ? 0 : 1)
                    .ThenByDescending(sc => sc.NgayBC)
                    .Select(sc => new SuCoView
                    {
                        MaSC = sc.MaSC,
                        MSSV = sc.MSSV,
                        Phong = sc.MaPHG,
                        MoTa = sc.MoTa,
                        ViTri = sc.ViTri,
                        MucDo = sc.MucDo,
                        TrangThai = sc.TrangThaiSC,
                        NgayBaoCao = sc.NgayBC,
                        HinhAnh = sc.HinhAnh
                    })
                    .ToList();
            }
        }
    }
}