using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;

namespace DMIS.Services
{
    public class AuthService
    {
        public TAIKHOAN DangNhap(string maTK, string matKhau)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.TAIKHOANs
                    .FirstOrDefault(x => x.MaTK == maTK && x.MatKhau == matKhau);
            }
        }

        public SINHVIEN LaySinhVienTheoMaTK(string maTK)
        {
            using (var db = new DMIS_dbEntities())
            {
                return db.SINHVIENs.FirstOrDefault(x => x.MaTK == maTK);
            }
        }


    }

}
      
