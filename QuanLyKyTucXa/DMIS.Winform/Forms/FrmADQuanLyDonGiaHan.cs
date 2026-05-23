using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.Services;

namespace DMIS.Winform.Forms
{
    public partial class FrmADQuanLyDonGiaHan: Form
    {
        private GiaHanService giaHanService = new GiaHanService();
        public FrmADQuanLyDonGiaHan()
        {
            InitializeComponent();
        }

        private void FrmADQuanLyDonGiaHan_Load(object sender, EventArgs e)
        {
            bool moDot = giaHanService.LayTrangThaiMoDot();
            DateTime? ngayGiaHanDen = giaHanService.LayNgayGiaHanDen();

            tsMoGiaHan.Checked = moDot;

            if (ngayGiaHanDen != null)
                dtGiaHan.Value = ngayGiaHanDen.Value;
        }

        private void btnLuuGiaHan_Click(object sender, EventArgs e)
        {
            try
            {
                bool moDot = tsMoGiaHan.Checked;
                DateTime ngayGiaHanDen = dtGiaHan.Value.Date;

                if (ngayGiaHanDen <= DateTime.Now.Date)
                {
                    MessageBox.Show("Ngày gia hạn đến phải lớn hơn ngày hiện tại.");
                    return;
                }

                giaHanService.LuuDotGiaHan(moDot, ngayGiaHanDen);

                MessageBox.Show(
                    moDot
                    ? "Đã mở đợt đăng ký gia hạn."
                    : "Đã đóng đợt đăng ký gia hạn."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
