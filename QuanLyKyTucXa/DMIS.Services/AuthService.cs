using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;
namespace DMIS.Services
{
    public class AuthService
    {
        public TAIKHOAN Login(string maTK, string matKhau)
        {
            // EF:dùng DMISEntities (từ EDMX)
            using (var db=new DMIS_databaseEntities())
            {
                return db.TAIKHOANs.FirstOrDefault(x => x.MaTK == maTK && x.MatKhau == matKhau);
            }
        }
    }

}
      
