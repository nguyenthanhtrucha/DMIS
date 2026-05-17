using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMIS.DataAccess;

namespace DMIS.Winform.Helpers
{
    public static class SessionHelper
    {
        public static TAIKHOAN CurrentUser { get; set; }
        public static SINHVIEN CurrentSV { get; set; }

        public static bool IsAdmin =>
        CurrentUser != null && CurrentUser.VaiTro == "ADMIN";

        public static bool IsStudent =>
        CurrentUser != null && CurrentUser.VaiTro == "STUDENT";

        public static void Clear()
        {
            CurrentUser = null;
            CurrentSV = null;
        }
    }


}
