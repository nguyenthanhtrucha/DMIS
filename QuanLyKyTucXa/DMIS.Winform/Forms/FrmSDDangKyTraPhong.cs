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
using DMIS.Winform.Helpers;

namespace DMIS.Winform.Forms
{
    public partial class FrmSDDangKyTraPhong: Form
    {
        private TraPhongService traPhongService = new TraPhongService();
        public FrmSDDangKyTraPhong()
        {
            InitializeComponent();
        }

        private void FrmSDDangKyTraPhong_Load(object sender, EventArgs e)
        {
            LoadDonTraPhong();
        }
        private void LoadDonTraPhong()
        {
            if (SessionHelper.CurrentSV == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên đang đăng nhập.");
                return;
            }

            string mssv = SessionHelper.CurrentSV.MSSV;

            dgvDonTraPhong.DataSource = traPhongService.LayDonTraPhongCuaSV(mssv);

            ChinhHeaderDgv();
            StyleDgv();
        }
        private void ChinhHeaderDgv()
        {
            if (dgvDonTraPhong.Columns["MaTraPHG"] != null)
                dgvDonTraPhong.Columns["MaTraPHG"].HeaderText = "Mã đơn";

            if (dgvDonTraPhong.Columns["MSSV"] != null)
                dgvDonTraPhong.Columns["MSSV"].HeaderText = "MSSV";

            if (dgvDonTraPhong.Columns["NgayTraPHG"] != null)
                dgvDonTraPhong.Columns["NgayTraPHG"].HeaderText = "Ngày muốn trả phòng";

            if (dgvDonTraPhong.Columns["DieuKienHpD"] != null)
                dgvDonTraPhong.Columns["DieuKienHpD"].HeaderText = "Điều kiện hợp đồng";

            if (dgvDonTraPhong.Columns["KQTraPHG"] != null)
                dgvDonTraPhong.Columns["KQTraPHG"].HeaderText = "Trạng thái";
        }

        private void btnGuiDonTraPhong_Click(object sender, EventArgs e)
        {
            try
            {
                if (SessionHelper.CurrentSV == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên đang đăng nhập.");
                    return;
                }

                string mssv = SessionHelper.CurrentSV.MSSV;
                DateTime ngayTraPhong = dtTraPhong.Value.Date;

                if (ngayTraPhong < DateTime.Now.Date)
                {
                    MessageBox.Show("Ngày trả phòng không được nhỏ hơn ngày hiện tại.");
                    return;
                }

                string dieuKien = "Sinh viên trả phòng trước thời gian kết thúc hợp đồng sẽ không được hoàn tiền cọc.";

                traPhongService.GuiDonTraPhong(mssv, ngayTraPhong, dieuKien);

                MessageBox.Show("Gửi đơn trả phòng thành công. Vui lòng chờ admin duyệt.");

                LoadDonTraPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void StyleDgv()
        {
            dgvDonTraPhong.EnableHeadersVisualStyles = false;

            dgvDonTraPhong.ColumnHeadersHeightSizeMode =DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvDonTraPhong.ColumnHeadersHeight = 35;

            dgvDonTraPhong.RowHeadersVisible = false;

            dgvDonTraPhong.AllowUserToResizeRows = false;

            dgvDonTraPhong.SelectionMode =DataGridViewSelectionMode.FullRowSelect;

            dgvDonTraPhong.MultiSelect = false;

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 88, 255);

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 13, FontStyle.Bold);

            dgvDonTraPhong.DefaultCellStyle.Font = new Font("Times New Roman", 12);

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.Alignment =DataGridViewContentAlignment.MiddleCenter;
        }
    }
}
