using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace DMIS.Winform.Themes
{
    public static class ColorTheme
    {
        // Màu chủ đạo FCS-HCMCOU (theo Brand Guideline)
        public static Color Primary = Color.FromArgb(0, 51, 153); // #003399
        public static Color Secondary = Color.FromArgb(0, 85, 204); // #0055CC
        public static Color Accent = Color.FromArgb(232, 119, 34); // #E87722
        public static Color LightBg = Color.FromArgb(242, 244, 248); // #F2F4F8
        public static Color TextMain = Color.FromArgb(26, 26, 26); // #1A1A1A

        public static Color Success = Color.FromArgb(39, 174, 96);
        public static Color Danger = Color.FromArgb(231, 76, 60);
        public static Color Warning = Color.FromArgb(243, 156, 18);
        public static Color Info = Color.FromArgb(52, 152, 219);

        // Màu theo vai trò
        public static Color AdminPrimary = Color.FromArgb(31, 56, 100);
        public static Color StudentPrimary = Color.FromArgb(0, 85, 204);
    }


}
