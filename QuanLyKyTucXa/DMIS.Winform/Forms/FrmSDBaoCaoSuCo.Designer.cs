namespace DMIS.Winform.Forms
{
    partial class FrmSDBaoCaoSuCo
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtMoTaSuCo = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnChonAnh = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuiSuCo = new Guna.UI2.WinForms.Guna2Button();
            this.rbBinhThuong = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbKhanCap = new Guna.UI2.WinForms.Guna2RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.picSuCo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvSuCo = new Guna.UI2.WinForms.Guna2DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSuCo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuCo)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMoTaSuCo
            // 
            this.txtMoTaSuCo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMoTaSuCo.Location = new System.Drawing.Point(44, 93);
            this.txtMoTaSuCo.Name = "txtMoTaSuCo";
            this.txtMoTaSuCo.Size = new System.Drawing.Size(515, 244);
            this.txtMoTaSuCo.TabIndex = 5;
            this.txtMoTaSuCo.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(165, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1169, 28);
            this.label1.TabIndex = 6;
            this.label1.Text = "--Lưu ý: Các sự cố gây gián đoạn, cản trở việc sinh hoạt Sinh Viên vui lòng chọn " +
    "mức độ khẩn cấp để được xử lý trong vòng 24 giờ--";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnChonAnh);
            this.groupBox1.Controls.Add(this.btnGuiSuCo);
            this.groupBox1.Controls.Add(this.rbBinhThuong);
            this.groupBox1.Controls.Add(this.rbKhanCap);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.picSuCo);
            this.groupBox1.Controls.Add(this.txtMoTaSuCo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(38, 121);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1448, 381);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gửi Sự Cố";
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChonAnh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChonAnh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChonAnh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChonAnh.FillColor = System.Drawing.Color.LightBlue;
            this.btnChonAnh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonAnh.ForeColor = System.Drawing.Color.White;
            this.btnChonAnh.Location = new System.Drawing.Point(934, 42);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(119, 37);
            this.btnChonAnh.TabIndex = 14;
            this.btnChonAnh.Text = "Chọn ảnh";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);
            // 
            // btnGuiSuCo
            // 
            this.btnGuiSuCo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiSuCo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiSuCo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuiSuCo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuiSuCo.FillColor = System.Drawing.Color.MidnightBlue;
            this.btnGuiSuCo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuiSuCo.ForeColor = System.Drawing.Color.White;
            this.btnGuiSuCo.Location = new System.Drawing.Point(1165, 292);
            this.btnGuiSuCo.Name = "btnGuiSuCo";
            this.btnGuiSuCo.Size = new System.Drawing.Size(117, 45);
            this.btnGuiSuCo.TabIndex = 13;
            this.btnGuiSuCo.Text = "Gửi";
            this.btnGuiSuCo.Click += new System.EventHandler(this.btnGuiSuCo_Click);
            // 
            // rbBinhThuong
            // 
            this.rbBinhThuong.AutoSize = true;
            this.rbBinhThuong.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbBinhThuong.CheckedState.BorderThickness = 0;
            this.rbBinhThuong.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbBinhThuong.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rbBinhThuong.CheckedState.InnerOffset = -4;
            this.rbBinhThuong.Location = new System.Drawing.Point(1145, 173);
            this.rbBinhThuong.Name = "rbBinhThuong";
            this.rbBinhThuong.Size = new System.Drawing.Size(137, 29);
            this.rbBinhThuong.TabIndex = 12;
            this.rbBinhThuong.Text = "Bình thường";
            this.rbBinhThuong.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbBinhThuong.UncheckedState.BorderThickness = 2;
            this.rbBinhThuong.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbBinhThuong.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // rbKhanCap
            // 
            this.rbKhanCap.AutoSize = true;
            this.rbKhanCap.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbKhanCap.CheckedState.BorderThickness = 0;
            this.rbKhanCap.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbKhanCap.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rbKhanCap.CheckedState.InnerOffset = -4;
            this.rbKhanCap.Location = new System.Drawing.Point(1145, 103);
            this.rbKhanCap.Name = "rbKhanCap";
            this.rbKhanCap.Size = new System.Drawing.Size(117, 29);
            this.rbKhanCap.TabIndex = 11;
            this.rbKhanCap.Text = "Khẩn cấp";
            this.rbKhanCap.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbKhanCap.UncheckedState.BorderThickness = 2;
            this.rbKhanCap.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbKhanCap.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1140, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(244, 28);
            this.label4.TabIndex = 10;
            this.label4.Text = "-- Mức độ nghiêm trọng --";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(627, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(301, 28);
            this.label2.TabIndex = 9;
            this.label2.Text = "-- Hình ảnh minh họa (nếu có) --";
            // 
            // picSuCo
            // 
            this.picSuCo.ImageRotate = 0F;
            this.picSuCo.Location = new System.Drawing.Point(641, 93);
            this.picSuCo.Name = "picSuCo";
            this.picSuCo.Size = new System.Drawing.Size(412, 244);
            this.picSuCo.TabIndex = 8;
            this.picSuCo.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(49, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 28);
            this.label3.TabIndex = 8;
            this.label3.Text = "--Mô tả sự cố --";
            // 
            // dgvSuCo
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvSuCo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSuCo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSuCo.ColumnHeadersHeight = 4;
            this.dgvSuCo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSuCo.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSuCo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvSuCo.Location = new System.Drawing.Point(38, 596);
            this.dgvSuCo.Name = "dgvSuCo";
            this.dgvSuCo.RowHeadersVisible = false;
            this.dgvSuCo.RowHeadersWidth = 51;
            this.dgvSuCo.RowTemplate.Height = 24;
            this.dgvSuCo.Size = new System.Drawing.Size(1448, 249);
            this.dgvSuCo.TabIndex = 10;
            this.dgvSuCo.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvSuCo.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvSuCo.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvSuCo.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvSuCo.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvSuCo.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvSuCo.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvSuCo.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvSuCo.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSuCo.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSuCo.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSuCo.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvSuCo.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvSuCo.ThemeStyle.ReadOnly = false;
            this.dgvSuCo.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvSuCo.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSuCo.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSuCo.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvSuCo.ThemeStyle.RowsStyle.Height = 24;
            this.dgvSuCo.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvSuCo.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvSuCo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuCo_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(52, 554);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(335, 25);
            this.label5.TabIndex = 11;
            this.label5.Text = "--Danh sách sự cố đã gửi và trạng thái --";
            // 
            // FrmSDBaoCaoSuCo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvSuCo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmSDBaoCaoSuCo";
            this.Text = "FrmSDBaoCaoSuCo";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSuCo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuCo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox txtMoTaSuCo;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox picSuCo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Button btnGuiSuCo;
        private Guna.UI2.WinForms.Guna2RadioButton rbBinhThuong;
        private Guna.UI2.WinForms.Guna2RadioButton rbKhanCap;
        private Guna.UI2.WinForms.Guna2Button btnChonAnh;
        private Guna.UI2.WinForms.Guna2DataGridView dgvSuCo;
        private System.Windows.Forms.Label label5;
    }
}