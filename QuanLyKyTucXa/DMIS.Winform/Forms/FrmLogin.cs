using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.DataAccess;
using DMIS.Services;
using DMIS.Winform.Helpers;
using DMIS.Winform.Forms;

namespace DMIS.Winform
{
    public partial class FrmLogin: Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            panelNenXanh.BackColor = Color.FromArgb(150, panelNenXanh.BackColor);
        }

        private void picEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
             !txtPassword.UseSystemPasswordChar;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //if(txtUsername.Text =="admin" && txtPassword.Text =="123")
            //{
            //    FrmAdminDashboard frm = new FrmAdminDashboard();
            //    frm.Show();
            //    this.Hide();
            //}    
        }

        private void btnDangky_Click(object sender, EventArgs e)
        {
            FrmDangKy frm = new FrmDangKy();
            frm.Show();
            this.Hide();
        }
    }
}
