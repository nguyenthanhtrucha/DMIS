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
    public partial class FrmStudentDashBoard : Form
    {
        public FrmStudentDashBoard()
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
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelFormSD.Controls.Add(childForm);
            panelFormSD.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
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

        private void btnThongTinLT_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSDLuuTru());
            lbTitleSD.Text = btnThongTinLT.Text;
        }

        private void btnBaoCaoSuCo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSDBaoCaoSuCo());
            lbTitleSD.Text = btnBaoCaoSuCo.Text;
        }

        private void btnThongTinHD_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSDThongTinHoaDon());
            lbTitleSD.Text = btnThongTinHD.Text;
        }

        private void btnDangKyGiaHan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSDDangKyGiaHan());
            lbTitleSD.Text = btnDangKyGiaHan.Text;
        }

        private void btnDangKyTraPhong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSDDangKyTraPhong());
            lbTitleSD.Text = btnDangKyTraPhong.Text;
        }
    }
}
