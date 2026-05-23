namespace DMIS.Winform.Forms
{
    partial class FrmSDDangKyTraPhong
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label15 = new System.Windows.Forms.Label();
            this.dtTraPhong = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnGuiDonTraPhong = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDonTraPhong = new Guna.UI2.WinForms.Guna2DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonTraPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(300, 247);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(253, 25);
            this.label15.TabIndex = 42;
            this.label15.Text = "Ngày mong muốn trả phòng";
            // 
            // dtTraPhong
            // 
            this.dtTraPhong.Checked = true;
            this.dtTraPhong.CustomFormat = "dd/MM/yyyy";
            this.dtTraPhong.FillColor = System.Drawing.SystemColors.ButtonFace;
            this.dtTraPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtTraPhong.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTraPhong.Location = new System.Drawing.Point(591, 236);
            this.dtTraPhong.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTraPhong.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTraPhong.Name = "dtTraPhong";
            this.dtTraPhong.Size = new System.Drawing.Size(200, 36);
            this.dtTraPhong.TabIndex = 43;
            this.dtTraPhong.Value = new System.DateTime(2026, 5, 15, 11, 44, 42, 49);
            // 
            // btnGuiDonTraPhong
            // 
            this.btnGuiDonTraPhong.BorderThickness = 1;
            this.btnGuiDonTraPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiDonTraPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiDonTraPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuiDonTraPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuiDonTraPhong.FillColor = System.Drawing.Color.MidnightBlue;
            this.btnGuiDonTraPhong.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuiDonTraPhong.ForeColor = System.Drawing.Color.White;
            this.btnGuiDonTraPhong.Location = new System.Drawing.Point(550, 341);
            this.btnGuiDonTraPhong.Name = "btnGuiDonTraPhong";
            this.btnGuiDonTraPhong.Size = new System.Drawing.Size(128, 45);
            this.btnGuiDonTraPhong.TabIndex = 47;
            this.btnGuiDonTraPhong.Text = "Gửi ";
            this.btnGuiDonTraPhong.Click += new System.EventHandler(this.btnGuiDonTraPhong_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(263, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(719, 25);
            this.label2.TabIndex = 48;
            this.label2.Text = "Chú ý: Sinh viên trả phòng trước thời gian kết thúc hợp đồng sẽ không được hoàn t" +
    "iền cọc";
            // 
            // dgvDonTraPhong
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvDonTraPhong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDonTraPhong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDonTraPhong.ColumnHeadersHeight = 4;
            this.dgvDonTraPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDonTraPhong.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDonTraPhong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDonTraPhong.Location = new System.Drawing.Point(23, 501);
            this.dgvDonTraPhong.Name = "dgvDonTraPhong";
            this.dgvDonTraPhong.RowHeadersVisible = false;
            this.dgvDonTraPhong.RowHeadersWidth = 51;
            this.dgvDonTraPhong.RowTemplate.Height = 24;
            this.dgvDonTraPhong.Size = new System.Drawing.Size(1448, 163);
            this.dgvDonTraPhong.TabIndex = 49;
            this.dgvDonTraPhong.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDonTraPhong.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvDonTraPhong.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvDonTraPhong.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvDonTraPhong.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvDonTraPhong.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvDonTraPhong.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDonTraPhong.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvDonTraPhong.ThemeStyle.ReadOnly = false;
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.Height = 24;
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDonTraPhong.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(18, 458);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(380, 25);
            this.label3.TabIndex = 50;
            this.label3.Text = "-- Đơn trả phòng của sinh viên và trạng thái --";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(263, 696);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1008, 25);
            this.label4.TabIndex = 51;
            this.label4.Text = "Khi đơn trả phòng được duyệt, Sinh Viên có trách nhiệm dọn dẹp khu vực sinh hoạt " +
    "của mình trước khi bàn giao cho Ký Túc Xá";
            // 
            // FrmSDDangKyTraPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvDonTraPhong);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGuiDonTraPhong);
            this.Controls.Add(this.dtTraPhong);
            this.Controls.Add(this.label15);
            this.Name = "FrmSDDangKyTraPhong";
            this.Text = "FrmSDDangKyTraPhong";
            this.Load += new System.EventHandler(this.FrmSDDangKyTraPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonTraPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label15;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtTraPhong;
        private Guna.UI2.WinForms.Guna2Button btnGuiDonTraPhong;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDonTraPhong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}