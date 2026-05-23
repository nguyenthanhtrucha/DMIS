using DMIS.Services;
using DMIS.Winform.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DMIS.Winform.Forms
{
    public partial class FrmSDDangKyGiaHan: Form
    {
        private GiaHanService giaHanService = new GiaHanService();
        public FrmSDDangKyGiaHan()
        {
            InitializeComponent();
        }

        private void btnGuiGiaHan_Click(object sender, EventArgs e)
        {
            try
            {
                if (SessionHelper.CurrentSV == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên đang đăng nhập.");
                    return;
                }

                if (!rbDongYGiaHan.Checked && !rbKhongGiaHan.Checked)
                {
                    MessageBox.Show("Vui lòng chọn Đồng ý gia hạn hoặc Không gia hạn.");
                    return;
                }

                if (rbKhongGiaHan.Checked)
                {
                    MessageBox.Show("Bạn đã chọn không gia hạn. Hợp đồng sẽ kết thúc đúng hạn.");
                    return;
                }

                string mssv = SessionHelper.CurrentSV.MSSV;

                giaHanService.GiaHanHopDong(mssv, rbDongYGiaHan.Checked);

                MessageBox.Show("Gia hạn hợp đồng thành công.");

                LoadThongTinGiaHan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmSDDangKyGiaHan_Load(object sender, EventArgs e)
        {
            LoadThongTinGiaHan();
        }
        private void LoadThongTinGiaHan()
        {
            if (SessionHelper.CurrentSV == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên đang đăng nhập.");
                return;
            }

            string mssv = SessionHelper.CurrentSV.MSSV;

            var hopDong = giaHanService.LayHopDongHienTai(mssv);

            if (hopDong == null)
            {
                txtNgayKetThuc.Text = "";
                txtGiaHan.Text = "";
                MessageBox.Show("Bạn chưa có hợp đồng còn hiệu lực.");
                return;
            }

            txtNgayKetThuc.Text = hopDong.NgayKT.ToString("dd/MM/yyyy");

            DateTime? ngayGiaHanDen = giaHanService.LayNgayGiaHanDen();

            txtGiaHan.Text = ngayGiaHanDen == null
                ? ""
                : ngayGiaHanDen.Value.ToString("dd/MM/yyyy");

            bool moDot = giaHanService.LayTrangThaiMoDot();

            btnGuiGiaHan.Enabled = moDot;

            if (!moDot)
            {
                MessageBox.Show("Hiện tại chưa mở đợt đăng ký gia hạn.");
            }
        }
    }
}
