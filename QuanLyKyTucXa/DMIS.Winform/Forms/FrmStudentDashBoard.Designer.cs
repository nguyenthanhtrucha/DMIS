namespace DMIS.Winform.Forms
{
    partial class FrmStudentDashBoard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStudentDashBoard));
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btnThongTinLT = new Guna.UI2.WinForms.Guna2Button();
            this.btnThongTinHD = new Guna.UI2.WinForms.Guna2Button();
            this.btnBaoCaoSuCo = new Guna.UI2.WinForms.Guna2Button();
            this.btnDangKyGiaHan = new Guna.UI2.WinForms.Guna2Button();
            this.btnDangKyTraPhong = new Guna.UI2.WinForms.Guna2Button();
            this.panelLeftSD = new Guna.UI2.WinForms.Guna2Panel();
            this.panelTopSD = new Guna.UI2.WinForms.Guna2Panel();
            this.lbTitleSD = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelFormSD = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDangKyTamVang = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelLeftSD.SuspendLayout();
            this.panelTopSD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangXuat.FillColor = System.Drawing.Color.LightCoral;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(25, 445);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(277, 45);
            this.btnDangXuat.TabIndex = 9;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnThongTinLT
            // 
            this.btnThongTinLT.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThongTinLT.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinLT.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinLT.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThongTinLT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThongTinLT.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnThongTinLT.Font = new System.Drawing.Font("Segoe UI", 13.8F);
            this.btnThongTinLT.ForeColor = System.Drawing.Color.Black;
            this.btnThongTinLT.Location = new System.Drawing.Point(25, 13);
            this.btnThongTinLT.Name = "btnThongTinLT";
            this.btnThongTinLT.Size = new System.Drawing.Size(277, 66);
            this.btnThongTinLT.TabIndex = 10;
            this.btnThongTinLT.Text = "Thông tin Lưu Trú";
            this.btnThongTinLT.Click += new System.EventHandler(this.btnThongTinLT_Click);
            // 
            // btnThongTinHD
            // 
            this.btnThongTinHD.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThongTinHD.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinHD.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinHD.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThongTinHD.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThongTinHD.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnThongTinHD.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongTinHD.ForeColor = System.Drawing.Color.Black;
            this.btnThongTinHD.Location = new System.Drawing.Point(25, 85);
            this.btnThongTinHD.Name = "btnThongTinHD";
            this.btnThongTinHD.Size = new System.Drawing.Size(277, 66);
            this.btnThongTinHD.TabIndex = 11;
            this.btnThongTinHD.Text = "Thông tin Hóa Đơn";
            this.btnThongTinHD.Click += new System.EventHandler(this.btnThongTinHD_Click);
            // 
            // btnBaoCaoSuCo
            // 
            this.btnBaoCaoSuCo.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnBaoCaoSuCo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCaoSuCo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCaoSuCo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBaoCaoSuCo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBaoCaoSuCo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBaoCaoSuCo.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCaoSuCo.ForeColor = System.Drawing.Color.Black;
            this.btnBaoCaoSuCo.Location = new System.Drawing.Point(25, 157);
            this.btnBaoCaoSuCo.Name = "btnBaoCaoSuCo";
            this.btnBaoCaoSuCo.Size = new System.Drawing.Size(277, 66);
            this.btnBaoCaoSuCo.TabIndex = 12;
            this.btnBaoCaoSuCo.Text = "Báo cáo sự cố";
            this.btnBaoCaoSuCo.Click += new System.EventHandler(this.btnBaoCaoSuCo_Click);
            // 
            // btnDangKyGiaHan
            // 
            this.btnDangKyGiaHan.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDangKyGiaHan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyGiaHan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyGiaHan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangKyGiaHan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangKyGiaHan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDangKyGiaHan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangKyGiaHan.ForeColor = System.Drawing.Color.Black;
            this.btnDangKyGiaHan.Location = new System.Drawing.Point(25, 229);
            this.btnDangKyGiaHan.Name = "btnDangKyGiaHan";
            this.btnDangKyGiaHan.Size = new System.Drawing.Size(277, 66);
            this.btnDangKyGiaHan.TabIndex = 13;
            this.btnDangKyGiaHan.Text = "Đăng ký gia hạn";
            this.btnDangKyGiaHan.Click += new System.EventHandler(this.btnDangKyGiaHan_Click);
            // 
            // btnDangKyTraPhong
            // 
            this.btnDangKyTraPhong.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDangKyTraPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyTraPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyTraPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangKyTraPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangKyTraPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDangKyTraPhong.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangKyTraPhong.ForeColor = System.Drawing.Color.Black;
            this.btnDangKyTraPhong.Location = new System.Drawing.Point(25, 301);
            this.btnDangKyTraPhong.Name = "btnDangKyTraPhong";
            this.btnDangKyTraPhong.Size = new System.Drawing.Size(277, 66);
            this.btnDangKyTraPhong.TabIndex = 14;
            this.btnDangKyTraPhong.Text = "Đăng ký trả phòng";
            this.btnDangKyTraPhong.Click += new System.EventHandler(this.btnDangKyTraPhong_Click);
            // 
            // panelLeftSD
            // 
            this.panelLeftSD.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelLeftSD.Controls.Add(this.btnDangKyTamVang);
            this.panelLeftSD.Controls.Add(this.btnThongTinLT);
            this.panelLeftSD.Controls.Add(this.btnDangKyTraPhong);
            this.panelLeftSD.Controls.Add(this.btnDangXuat);
            this.panelLeftSD.Controls.Add(this.btnDangKyGiaHan);
            this.panelLeftSD.Controls.Add(this.btnThongTinHD);
            this.panelLeftSD.Controls.Add(this.btnBaoCaoSuCo);
            this.panelLeftSD.Location = new System.Drawing.Point(0, 106);
            this.panelLeftSD.Name = "panelLeftSD";
            this.panelLeftSD.Size = new System.Drawing.Size(329, 510);
            this.panelLeftSD.TabIndex = 15;
            // 
            // panelTopSD
            // 
            this.panelTopSD.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelTopSD.Controls.Add(this.guna2PictureBox1);
            this.panelTopSD.Controls.Add(this.lbTitleSD);
            this.panelTopSD.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopSD.Location = new System.Drawing.Point(0, 0);
            this.panelTopSD.Name = "panelTopSD";
            this.panelTopSD.Size = new System.Drawing.Size(1924, 100);
            this.panelTopSD.TabIndex = 16;
            // 
            // lbTitleSD
            // 
            this.lbTitleSD.AutoSize = false;
            this.lbTitleSD.BackColor = System.Drawing.Color.Transparent;
            this.lbTitleSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitleSD.ForeColor = System.Drawing.Color.White;
            this.lbTitleSD.Location = new System.Drawing.Point(404, 26);
            this.lbTitleSD.Name = "lbTitleSD";
            this.lbTitleSD.Size = new System.Drawing.Size(531, 58);
            this.lbTitleSD.TabIndex = 0;
            this.lbTitleSD.Text = "Trang Chủ";
            // 
            // panelFormSD
            // 
            this.panelFormSD.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelFormSD.Location = new System.Drawing.Point(390, 106);
            this.panelFormSD.Name = "panelFormSD";
            this.panelFormSD.Size = new System.Drawing.Size(1534, 878);
            this.panelFormSD.TabIndex = 17;
            // 
            // btnDangKyTamVang
            // 
            this.btnDangKyTamVang.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDangKyTamVang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyTamVang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangKyTamVang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangKyTamVang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangKyTamVang.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDangKyTamVang.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangKyTamVang.ForeColor = System.Drawing.Color.Black;
            this.btnDangKyTamVang.Location = new System.Drawing.Point(25, 373);
            this.btnDangKyTamVang.Name = "btnDangKyTamVang";
            this.btnDangKyTamVang.Size = new System.Drawing.Size(277, 66);
            this.btnDangKyTamVang.TabIndex = 15;
            this.btnDangKyTamVang.Text = "Đăng ký tạm vắng";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::DMIS.Winform.Properties.Resources.ouwhite;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(12, 12);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(317, 63);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 1;
            this.guna2PictureBox1.TabStop = false;
            // 
            // FrmStudentDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.panelFormSD);
            this.Controls.Add(this.panelTopSD);
            this.Controls.Add(this.panelLeftSD);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmStudentDashBoard";
            this.Text = "Student DashBoard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelLeftSD.ResumeLayout(false);
            this.panelTopSD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2Button btnThongTinLT;
        private Guna.UI2.WinForms.Guna2Button btnThongTinHD;
        private Guna.UI2.WinForms.Guna2Button btnBaoCaoSuCo;
        private Guna.UI2.WinForms.Guna2Button btnDangKyGiaHan;
        private Guna.UI2.WinForms.Guna2Button btnDangKyTraPhong;
        private Guna.UI2.WinForms.Guna2Panel panelLeftSD;
        private Guna.UI2.WinForms.Guna2Panel panelTopSD;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbTitleSD;
        private Guna.UI2.WinForms.Guna2Panel panelFormSD;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnDangKyTamVang;
    }
}