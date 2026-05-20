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
        private readonly AuthService authService=new AuthService();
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
            txtPassword.UseSystemPasswordChar =!txtPassword.UseSystemPasswordChar;
        }
        private void OpenAdmin()
        {
            FrmAdminDashBoard frm = new FrmAdminDashBoard();

            frm.FormClosed += (s, args) =>
            {
                SessionHelper.Clear();
                txtPassword.Clear();
                this.Show();
            };

            frm.Show();
            this.Hide();
        }

        private void OpenStudent()
        {
            MessageBox.Show("Đăng nhập sinh viên thành công!");

            // Khi có form sinh viên thì thay bằng:
            // FrmStudentDashBoard frm = new FrmStudentDashBoard();
            // frm.FormClosed += (s, args) =>
            // {
            //     SessionHelper.Clear();
            //     txtPassword.Clear();
            //     this.Show();
            // };
            // frm.Show();
            // this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!");
                return;
            }

            var user = authService.DangNhap(username, password);

            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                return;
            }

            SessionHelper.CurrentUser = user;

            using (var db = new DMIS_dbEntities())
            {
                SessionHelper.CurrentSV = db.SINHVIENs
                    .FirstOrDefault(x => x.MaTK == user.MaTK);
            }

            if (user.VaiTro == "ADMIN")
            {
                OpenAdmin();
            }
            else if (user.VaiTro == "STUDENT")
            {
                OpenStudent();
            }
            else
            {
                MessageBox.Show("Vai trò không hợp lệ!");
            }
        }

        private void btnDangky_Click(object sender, EventArgs e)
        {
            this.Hide();

            FrmDangKy frm = new FrmDangKy();
            frm.ShowDialog();

            this.Show();
        }
    }
}
