using DMIS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.Models; 

namespace DMIS.Winform.Forms
{
    public partial class FrmADTaoHoaDon: Form
    {
        private string filePath = "";
        private readonly HoaDonService hoaDonService = new HoaDonService();
        public FrmADTaoHoaDon()
        {
            InitializeComponent();
        }        

        private void FrmADTaoHoaDon_Load(object sender, EventArgs e)
        {
            cbThang.Items.Clear();

            for (int i = 1; i <= 12; i++)
                cbThang.Items.Add(i);

            cbThang.SelectedItem = DateTime.Now.Month;

            txtNam.Text = DateTime.Now.Year.ToString();

            txtTenFile.ReadOnly = true;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel file|*.xlsx;*.xls";
                ofd.Title = "Chọn file số liệu điện nước";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    filePath = ofd.FileName;
                    txtTenFile.Text = System.IO.Path.GetFileName(filePath);

                    var data = hoaDonService.DocFileDienNuoc(filePath);
                    dgvHoaDon.DataSource = data;

                    DinhDangDGV();
                }
            }
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            if (cbThang.SelectedItem == null || string.IsNullOrWhiteSpace(txtNam.Text))
            {
                MessageBox.Show("Vui lòng chọn tháng và nhập năm.");
                return;
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Vui lòng import file số liệu điện nước.");
                return;
            }

            int thang = Convert.ToInt32(cbThang.SelectedItem);

            int nam;
            if (!int.TryParse(txtNam.Text.Trim(), out nam))
            {
                MessageBox.Show("Năm không hợp lệ.");
                return;
            }

            try
            {
                int soLuong = hoaDonService.TaoHoaDonTuFile(thang, nam, filePath);

                if (soLuong == 0)
                {
                    MessageBox.Show("Không tạo hóa đơn mới. Có thể tháng/năm này đã có hóa đơn rồi.");
                    return;
                }

                MessageBox.Show("Tạo hóa đơn thành công: " + soLuong + " hóa đơn.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string loi = ex.Message;

                if (ex.InnerException != null)
                    loi += "\n\nInner: " + ex.InnerException.Message;

                if (ex.InnerException?.InnerException != null)
                    loi += "\n\nSQL: " + ex.InnerException.InnerException.Message;

                MessageBox.Show("Lỗi tạo hóa đơn:\n" + loi);
            }

        }
        private void DinhDangDGV()
        {
            dgvHoaDon.EnableHeadersVisualStyles = false;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor =Color.MediumSlateBlue;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor =Color.White;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font =new Font("Times New Roman", 13, FontStyle.Bold);

            dgvHoaDon.DefaultCellStyle.Font =new Font("Times New Roman", 10);

            dgvHoaDon.ColumnHeadersHeight = 35;

            dgvHoaDon.ColumnHeadersHeightSizeMode =DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvHoaDon.AutoSizeColumnsMode =DataGridViewAutoSizeColumnsMode.Fill;

            dgvHoaDon.ReadOnly = true;

            dgvHoaDon.AllowUserToAddRows = false;

            dgvHoaDon.SelectionMode =DataGridViewSelectionMode.FullRowSelect;

            dgvHoaDon.MultiSelect = false;

            // Header tiếng Việt
            dgvHoaDon.Columns["MaPHG"].HeaderText = "Mã phòng";
            dgvHoaDon.Columns["SoDien"].HeaderText = "Số điện";
            dgvHoaDon.Columns["DonGiaDien"].HeaderText = "Đơn giá điện";
            dgvHoaDon.Columns["SoNuoc"].HeaderText = "Số nước";
            dgvHoaDon.Columns["DonGiaNuoc"].HeaderText = "Đơn giá nước";
        }
    }
}
