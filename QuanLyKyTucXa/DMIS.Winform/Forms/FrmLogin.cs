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
            string maTK = txtUsername.Text.Trim();
            string matKhau = txtPassword.Text;

            if (string.IsNullOrEmpty(maTK) || string.IsNullOrEmpty(matKhau))
            {
               // lblError.Text = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!";
               // lblError.Visible = true;
                return;
            }

            var user = new AuthService().Login(maTK, matKhau);
            if (user == null)
            {
                //lblError.Text = "Sai tài khoản hoặc mật khẩu!";
                //lblError.Visible = true;
                txtPassword.Clear();
                return;
            }

            SessionHelper.CurrentUser = user;

            //if (user.VaiTro == "ADMIN")
            //{
            //    new FrmAdminDashboard().Show();
            //}
            //else // STUDENT
            //{
            //    using (var db = new DMISEntities())
            //    {
            //        SessionHelper.CurrentSV = db.SINHVIENs
            //        .FirstOrDefault(sv => sv.MaTK == maTK);
            //    }
            //    new FrmStudentDashboard().Show();
            //}

            this.Hide();

        }
    }
}
