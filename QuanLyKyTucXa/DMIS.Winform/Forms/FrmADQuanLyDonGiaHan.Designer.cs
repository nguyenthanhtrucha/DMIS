namespace DMIS.Winform.Forms
{
    partial class FrmADQuanLyDonGiaHan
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
            this.tsMoGiaHan = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtGiaHan = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLuuGiaHan = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tsMoGiaHan
            // 
            this.tsMoGiaHan.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tsMoGiaHan.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tsMoGiaHan.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.tsMoGiaHan.CheckedState.InnerColor = System.Drawing.Color.White;
            this.tsMoGiaHan.Location = new System.Drawing.Point(794, 133);
            this.tsMoGiaHan.Name = "tsMoGiaHan";
            this.tsMoGiaHan.Size = new System.Drawing.Size(68, 33);
            this.tsMoGiaHan.TabIndex = 0;
            this.tsMoGiaHan.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.tsMoGiaHan.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.tsMoGiaHan.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.tsMoGiaHan.UncheckedState.InnerColor = System.Drawing.Color.White;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(524, 138);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(231, 28);
            this.label4.TabIndex = 35;
            this.label4.Text = "Mở đợt đăng ký gia hạn";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(524, 211);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 28);
            this.label1.TabIndex = 36;
            this.label1.Text = "Gia hạn đến";
            // 
            // dtGiaHan
            // 
            this.dtGiaHan.Checked = true;
            this.dtGiaHan.CustomFormat = "dd/MM/yyyy";
            this.dtGiaHan.FillColor = System.Drawing.SystemColors.ButtonFace;
            this.dtGiaHan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtGiaHan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtGiaHan.Location = new System.Drawing.Point(794, 211);
            this.dtGiaHan.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtGiaHan.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtGiaHan.Name = "dtGiaHan";
            this.dtGiaHan.Size = new System.Drawing.Size(200, 36);
            this.dtGiaHan.TabIndex = 37;
            this.dtGiaHan.Value = new System.DateTime(2026, 5, 15, 11, 44, 42, 49);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(524, 278);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(382, 25);
            this.label2.TabIndex = 38;
            this.label2.Text = "Admin vui lòng chọn thời gian cho kỳ tiếp theo";
            // 
            // btnLuuGiaHan
            // 
            this.btnLuuGiaHan.BorderThickness = 1;
            this.btnLuuGiaHan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLuuGiaHan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLuuGiaHan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLuuGiaHan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLuuGiaHan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnLuuGiaHan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuGiaHan.ForeColor = System.Drawing.Color.White;
            this.btnLuuGiaHan.Location = new System.Drawing.Point(667, 379);
            this.btnLuuGiaHan.Name = "btnLuuGiaHan";
            this.btnLuuGiaHan.Size = new System.Drawing.Size(128, 45);
            this.btnLuuGiaHan.TabIndex = 39;
            this.btnLuuGiaHan.Text = "Lưu";
            this.btnLuuGiaHan.Click += new System.EventHandler(this.btnLuuGiaHan_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(524, 317);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(439, 25);
            this.label3.TabIndex = 40;
            this.label3.Text = "Sinh viên sẽ được gia hạn hợp đồng đến ngày đã chọn";
            // 
            // FrmADQuanLyDonGiaHan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnLuuGiaHan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtGiaHan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tsMoGiaHan);
            this.Name = "FrmADQuanLyDonGiaHan";
            this.Text = "FrmADQuanLyDonGiaHan";
            this.Load += new System.EventHandler(this.FrmADQuanLyDonGiaHan_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ToggleSwitch tsMoGiaHan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtGiaHan;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button btnLuuGiaHan;
        private System.Windows.Forms.Label label3;
    }
}