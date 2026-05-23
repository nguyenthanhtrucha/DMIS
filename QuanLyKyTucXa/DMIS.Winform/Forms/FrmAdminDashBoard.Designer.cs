namespace DMIS.Winform.Forms
{
    partial class FrmAdminDashBoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdminDashBoard));
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.panelLeftAD = new Guna.UI2.WinForms.Guna2Panel();
            this.btnQuanLyHoaDon = new Guna.UI2.WinForms.Guna2Button();
            this.btnThongKe = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyHopDong = new Guna.UI2.WinForms.Guna2Button();
            this.btnDonDangKy = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLySuCo = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdminDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLySV = new Guna.UI2.WinForms.Guna2Button();
            this.btnDonGiaHan = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyPhong = new Guna.UI2.WinForms.Guna2Button();
            this.panelTopAD = new Guna.UI2.WinForms.Guna2Panel();
            this.lbTitleAD = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelFormAD = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelLeftAD.SuspendLayout();
            this.panelTopAD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangXuat.FillColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(1690, 34);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(180, 45);
            this.btnDangXuat.TabIndex = 8;
            this.btnDangXuat.Text = "Đăng Xuất";
            // 
            // panelLeftAD
            // 
            this.panelLeftAD.BackColor = System.Drawing.Color.LightSeaGreen;
            this.panelLeftAD.Controls.Add(this.btnQuanLyHoaDon);
            this.panelLeftAD.Controls.Add(this.btnThongKe);
            this.panelLeftAD.Controls.Add(this.btnQuanLyHopDong);
            this.panelLeftAD.Controls.Add(this.btnDonDangKy);
            this.panelLeftAD.Controls.Add(this.btnQuanLySuCo);
            this.panelLeftAD.Controls.Add(this.btnAdminDangXuat);
            this.panelLeftAD.Controls.Add(this.btnQuanLySV);
            this.panelLeftAD.Controls.Add(this.btnDonGiaHan);
            this.panelLeftAD.Controls.Add(this.btnQuanLyPhong);
            this.panelLeftAD.Location = new System.Drawing.Point(0, 106);
            this.panelLeftAD.Name = "panelLeftAD";
            this.panelLeftAD.Size = new System.Drawing.Size(391, 656);
            this.panelLeftAD.TabIndex = 16;
            // 
            // btnQuanLyHoaDon
            // 
            this.btnQuanLyHoaDon.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLyHoaDon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHoaDon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHoaDon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyHoaDon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyHoaDon.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanLyHoaDon.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLyHoaDon.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLyHoaDon.Location = new System.Drawing.Point(25, 445);
            this.btnQuanLyHoaDon.Name = "btnQuanLyHoaDon";
            this.btnQuanLyHoaDon.Size = new System.Drawing.Size(343, 66);
            this.btnQuanLyHoaDon.TabIndex = 17;
            this.btnQuanLyHoaDon.Text = "Quản lý Hóa Đơn";
            this.btnQuanLyHoaDon.Click += new System.EventHandler(this.btnQuanLyHoaDon_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThongKe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThongKe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThongKe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThongKe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThongKe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.Black;
            this.btnThongKe.Location = new System.Drawing.Point(25, 517);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(343, 66);
            this.btnThongKe.TabIndex = 16;
            this.btnThongKe.Text = "Thống kê - Báo cáo";
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnQuanLyHopDong
            // 
            this.btnQuanLyHopDong.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLyHopDong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHopDong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHopDong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyHopDong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyHopDong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanLyHopDong.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLyHopDong.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLyHopDong.Location = new System.Drawing.Point(25, 373);
            this.btnQuanLyHopDong.Name = "btnQuanLyHopDong";
            this.btnQuanLyHopDong.Size = new System.Drawing.Size(343, 66);
            this.btnQuanLyHopDong.TabIndex = 15;
            this.btnQuanLyHopDong.Text = "Quản lý Hợp Đồng";
            this.btnQuanLyHopDong.Click += new System.EventHandler(this.btnQuanLyHopDong_Click);
            // 
            // btnDonDangKy
            // 
            this.btnDonDangKy.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDonDangKy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDonDangKy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDonDangKy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDonDangKy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDonDangKy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDonDangKy.Font = new System.Drawing.Font("Segoe UI", 13.8F);
            this.btnDonDangKy.ForeColor = System.Drawing.Color.Black;
            this.btnDonDangKy.Location = new System.Drawing.Point(25, 13);
            this.btnDonDangKy.Name = "btnDonDangKy";
            this.btnDonDangKy.Size = new System.Drawing.Size(343, 66);
            this.btnDonDangKy.TabIndex = 10;
            this.btnDonDangKy.Text = "Quản lý Đơn Đăng Ký";
            // 
            // btnQuanLySuCo
            // 
            this.btnQuanLySuCo.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLySuCo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLySuCo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLySuCo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLySuCo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLySuCo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanLySuCo.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLySuCo.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLySuCo.Location = new System.Drawing.Point(25, 301);
            this.btnQuanLySuCo.Name = "btnQuanLySuCo";
            this.btnQuanLySuCo.Size = new System.Drawing.Size(343, 66);
            this.btnQuanLySuCo.TabIndex = 14;
            this.btnQuanLySuCo.Text = "Quản lý Sự Cố";
            this.btnQuanLySuCo.Click += new System.EventHandler(this.btnQuanLySuCo_Click);
            // 
            // btnAdminDangXuat
            // 
            this.btnAdminDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdminDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdminDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdminDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdminDangXuat.FillColor = System.Drawing.Color.LightCoral;
            this.btnAdminDangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnAdminDangXuat.Location = new System.Drawing.Point(25, 589);
            this.btnAdminDangXuat.Name = "btnAdminDangXuat";
            this.btnAdminDangXuat.Size = new System.Drawing.Size(343, 45);
            this.btnAdminDangXuat.TabIndex = 9;
            this.btnAdminDangXuat.Text = "Đăng Xuất";
            this.btnAdminDangXuat.Click += new System.EventHandler(this.btnAdminDangXuat_Click);
            // 
            // btnQuanLySV
            // 
            this.btnQuanLySV.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLySV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLySV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLySV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLySV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLySV.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanLySV.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLySV.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLySV.Location = new System.Drawing.Point(25, 229);
            this.btnQuanLySV.Name = "btnQuanLySV";
            this.btnQuanLySV.Size = new System.Drawing.Size(343, 66);
            this.btnQuanLySV.TabIndex = 13;
            this.btnQuanLySV.Text = "Quản lý Sinh Viên";
            this.btnQuanLySV.Click += new System.EventHandler(this.btnQuanLySV_Click);
            // 
            // btnDonGiaHan
            // 
            this.btnDonGiaHan.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDonGiaHan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDonGiaHan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDonGiaHan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDonGiaHan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDonGiaHan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDonGiaHan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDonGiaHan.ForeColor = System.Drawing.Color.Black;
            this.btnDonGiaHan.Location = new System.Drawing.Point(25, 85);
            this.btnDonGiaHan.Name = "btnDonGiaHan";
            this.btnDonGiaHan.Size = new System.Drawing.Size(343, 66);
            this.btnDonGiaHan.TabIndex = 11;
            this.btnDonGiaHan.Text = "Quản lý Đơn Gia Hạn";
            this.btnDonGiaHan.Click += new System.EventHandler(this.btnDonGiaHan_Click);
            // 
            // btnQuanLyPhong
            // 
            this.btnQuanLyPhong.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLyPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanLyPhong.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLyPhong.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLyPhong.Location = new System.Drawing.Point(25, 157);
            this.btnQuanLyPhong.Name = "btnQuanLyPhong";
            this.btnQuanLyPhong.Size = new System.Drawing.Size(343, 66);
            this.btnQuanLyPhong.TabIndex = 12;
            this.btnQuanLyPhong.Text = "Quản lý Phòng";
            this.btnQuanLyPhong.Click += new System.EventHandler(this.btnQuanLyPhong_Click);
            // 
            // panelTopAD
            // 
            this.panelTopAD.BackColor = System.Drawing.Color.LightSeaGreen;
            this.panelTopAD.Controls.Add(this.guna2PictureBox1);
            this.panelTopAD.Controls.Add(this.lbTitleAD);
            this.panelTopAD.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopAD.Location = new System.Drawing.Point(0, 0);
            this.panelTopAD.Name = "panelTopAD";
            this.panelTopAD.Size = new System.Drawing.Size(1924, 100);
            this.panelTopAD.TabIndex = 17;
            // 
            // lbTitleAD
            // 
            this.lbTitleAD.AutoSize = false;
            this.lbTitleAD.BackColor = System.Drawing.Color.Transparent;
            this.lbTitleAD.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitleAD.Location = new System.Drawing.Point(440, 34);
            this.lbTitleAD.Name = "lbTitleAD";
            this.lbTitleAD.Size = new System.Drawing.Size(510, 42);
            this.lbTitleAD.TabIndex = 0;
            this.lbTitleAD.Text = "Trang Chủ";
            // 
            // panelFormAD
            // 
            this.panelFormAD.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelFormAD.Location = new System.Drawing.Point(440, 106);
            this.panelFormAD.Name = "panelFormAD";
            this.panelFormAD.Size = new System.Drawing.Size(1534, 838);
            this.panelFormAD.TabIndex = 18;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::DMIS.Winform.Properties.Resources.ouwhite;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(2, 4);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(366, 75);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 1;
            this.guna2PictureBox1.TabStop = false;
            // 
            // FrmAdminDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.panelFormAD);
            this.Controls.Add(this.panelTopAD);
            this.Controls.Add(this.panelLeftAD);
            this.Controls.Add(this.btnDangXuat);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmAdminDashBoard";
            this.Text = "Admin DashBoard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelLeftAD.ResumeLayout(false);
            this.panelTopAD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2Panel panelLeftAD;
        private Guna.UI2.WinForms.Guna2Button btnDonDangKy;
        private Guna.UI2.WinForms.Guna2Button btnQuanLySuCo;
        private Guna.UI2.WinForms.Guna2Button btnAdminDangXuat;
        private Guna.UI2.WinForms.Guna2Button btnQuanLySV;
        private Guna.UI2.WinForms.Guna2Button btnDonGiaHan;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyPhong;
        private Guna.UI2.WinForms.Guna2Panel panelTopAD;
        private Guna.UI2.WinForms.Guna2Button btnThongKe;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyHopDong;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbTitleAD;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyHoaDon;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Panel panelFormAD;
    }
}