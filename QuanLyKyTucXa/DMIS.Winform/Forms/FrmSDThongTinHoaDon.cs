using DMIS.DataAccess;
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
    public partial class FrmSDThongTinHoaDon: Form
    {
        public FrmSDThongTinHoaDon()
        {
            InitializeComponent();
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        }

        private void FrmSDThongTinHoaDon_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
        }
        private void LoadHoaDon()
        {
            if (SessionHelper.CurrentSV == null)
            {
                MessageBox.Show("Không tìm thấy thông tin sinh viên đang đăng nhập");
                return;
            }

            string mssv = SessionHelper.CurrentSV.MSSV;

            using (var db = new DMIS_dbEntities())
            {
                var ds = db.HOADONs
                    .Where(hd => hd.MSSV == mssv)
                    .OrderByDescending(hd => hd.Nam)
                    .ThenByDescending(hd => hd.Thang)
                    .Select(hd => new
                    {
                        MaHoaDon = hd.MaHD,
                        Thang = hd.Thang,
                        Nam = hd.Nam,
                        TienPhong = hd.TienPhong,
                        TienDien = hd.TienDien,
                        TienNuoc = hd.TienNuoc,
                        TongTien = hd.TongTien,
                        TrangThai = hd.TrangThaiHD,
                        NgayHetHan = hd.NgayHH
                    })
                    .ToList();

                dgvHoaDon.DataSource = ds;
                ChinhHeaderDgv();
                if (ds.Count == 0)
                {
                    MessageBox.Show("Sinh viên này chưa có hóa đơn");
                }
            }
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

            txtThang.Text = row.Cells["Thang"].Value.ToString();
            txtNam.Text = row.Cells["Nam"].Value.ToString();
            txtTienPhong.Text = Convert.ToDecimal(row.Cells["TienPhong"].Value).ToString("N0");
            txtTienDien.Text = Convert.ToDecimal(row.Cells["TienDien"].Value).ToString("N0");
            txtTienNuoc.Text = Convert.ToDecimal(row.Cells["TienNuoc"].Value).ToString("N0");
            txtTongTien.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");
            txtTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
        }
        private void ChinhHeaderDgv()
        {
            dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";
            dgvHoaDon.Columns["Thang"].HeaderText = "Tháng";
            dgvHoaDon.Columns["Nam"].HeaderText = "Năm";
            dgvHoaDon.Columns["TienPhong"].HeaderText = "Tiền phòng";
            dgvHoaDon.Columns["TienDien"].HeaderText = "Tiền điện";
            dgvHoaDon.Columns["TienNuoc"].HeaderText = "Tiền nước";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvHoaDon.Columns["NgayHetHan"].HeaderText = "Ngày hết hạn";

            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font =new Font("Times New Roman", 13, FontStyle.Bold);

            dgvHoaDon.DefaultCellStyle.Font =new Font("Times New Roman", 13);

            dgvHoaDon.ColumnHeadersHeightSizeMode =DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHoaDon.ColumnHeadersHeight = 35;

            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvHoaDon.Columns["MaHoaDon"].Width = 180;
            dgvHoaDon.Columns["Thang"].Width = 70;
            dgvHoaDon.Columns["Nam"].Width = 70;
            dgvHoaDon.Columns["TienPhong"].Width = 120;
            dgvHoaDon.Columns["TienDien"].Width = 120;
            dgvHoaDon.Columns["TienNuoc"].Width = 120;
            dgvHoaDon.Columns["TongTien"].Width = 120;
            dgvHoaDon.Columns["TrangThai"].Width = 150;
            dgvHoaDon.Columns["NgayHetHan"].Width = 150;
        }
    }
}
