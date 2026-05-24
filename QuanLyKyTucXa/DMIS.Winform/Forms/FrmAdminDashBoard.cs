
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
    public partial class FrmAdminDashBoard: Form
    {
        public FrmAdminDashBoard()
        {
            InitializeComponent();
        }
        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            panelFormAD.Controls.Clear();

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelFormAD.Controls.Add(childForm);
            panelFormAD.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnAdminDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                            "Bạn có chắc muốn đăng xuất?",
                            "Đăng xuất",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

            if (result == DialogResult.Yes)
            {
                FrmLogin frm = new FrmLogin();
                frm.Show();
                this.Hide();               
            }
            
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLyPhong());
            lbTitleAD.Text = btnQuanLyPhong.Text;         
        }

        private void btnQuanLySV_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLySinhVien());
            lbTitleAD.Text = btnQuanLySV.Text;
        }

        private void btnQuanLyHopDong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLyHopDong());
            lbTitleAD.Text = btnQuanLyHopDong.Text;
        }

        private void btnQuanLySuCo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLySuCo());
            lbTitleAD.Text = btnQuanLySuCo.Text;
        }

        private void btnQuanLyHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLyHoaDon());
            lbTitleAD.Text = btnQuanLyHoaDon.Text;
        }

        private void btnDonGiaHan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADQuanLyDonGiaHan());
            lbTitleAD.Text = btnDonGiaHan.Text;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmADThongKeBaoCao());
            lbTitleAD.Text = btnThongKe.Text;
        }
    }
}
