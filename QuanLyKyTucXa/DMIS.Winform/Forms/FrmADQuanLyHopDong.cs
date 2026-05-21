using ClosedXML.Excel;
using DMIS.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace DMIS.Winform.Forms
{
    public partial class FrmADQuanLyHopDong : Form
    {
        private readonly HopDongService hopDongService = new HopDongService();

        public FrmADQuanLyHopDong()
        {
            InitializeComponent();            
        }

        private void FrmADQuanLyHopDong_Load(object sender, EventArgs e)
        {
            SetStyleDgv();
            LoadData();

            dgvHopDong.CellClick += dgvHopDong_CellClick;

            btnReset.Click += btnReset_Click;
            btnKetThucHopDong.Click += btnKetThucHopDong_Click;
            btnXuat.Click += btnXuatDanhSach_Click;
        }

        private void LoadData()
        {
            dgvHopDong.DataSource = hopDongService.LayDSHopDong();

            SetTenCot();
             
        }

        private void SetTenCot()
        {
            if (dgvHopDong.Columns.Contains("MaHD"))
                dgvHopDong.Columns["MaHD"].HeaderText = "Mã HĐ";

            if (dgvHopDong.Columns.Contains("MSSV"))
                dgvHopDong.Columns["MSSV"].HeaderText = "MSSV";

            if (dgvHopDong.Columns.Contains("HoLot"))
                dgvHopDong.Columns["HoLot"].HeaderText = "Họ lót";

            if (dgvHopDong.Columns.Contains("Ten"))
                dgvHopDong.Columns["Ten"].HeaderText = "Tên";

            if (dgvHopDong.Columns.Contains("MucPhi"))
                dgvHopDong.Columns["MucPhi"].HeaderText = "Tiền cọc";

            if (dgvHopDong.Columns.Contains("MaPHG"))
                dgvHopDong.Columns["MaPHG"].HeaderText = "Phòng";

            if (dgvHopDong.Columns.Contains("NgayBD"))
                dgvHopDong.Columns["NgayBD"].HeaderText = "Ngày bắt đầu";

            if (dgvHopDong.Columns.Contains("NgayKT"))
                dgvHopDong.Columns["NgayKT"].HeaderText = "Ngày kết thúc";

            if (dgvHopDong.Columns.Contains("TrangThaiHD"))
                dgvHopDong.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void BindChiTiet()
        {
            if (dgvHopDong.CurrentRow == null) return;

            txtMSSV.Text = dgvHopDong.CurrentRow.Cells["MSSV"].Value?.ToString();
            txtHoLot.Text = dgvHopDong.CurrentRow.Cells["HoLot"].Value?.ToString();
            txtTen.Text = dgvHopDong.CurrentRow.Cells["Ten"].Value?.ToString();
            txtPhong.Text = dgvHopDong.CurrentRow.Cells["MaPHG"].Value?.ToString();
            txtTienCoc.Text = dgvHopDong.CurrentRow.Cells["MucPhi"].Value?.ToString();

            if (dgvHopDong.CurrentRow.Cells["NgayBD"].Value != null)
                dtNgayBatDau.Value = Convert.ToDateTime(dgvHopDong.CurrentRow.Cells["NgayBD"].Value);

            if (dgvHopDong.CurrentRow.Cells["NgayKT"].Value != null)
                dtNgayKetThuc.Value = Convert.ToDateTime(dgvHopDong.CurrentRow.Cells["NgayKT"].Value);
        }

        private void SetStyleDgv()
        {
            dgvHopDong.Font = new Font("Times New Roman", 10);

            dgvHopDong.ColumnHeadersVisible = true;
            dgvHopDong.EnableHeadersVisualStyles = false;

            dgvHopDong.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSlateBlue;
            dgvHopDong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHopDong.ColumnHeadersDefaultCellStyle.Font =
                new Font("Times New Roman", 13, FontStyle.Bold);

            dgvHopDong.ColumnHeadersHeight = 35;
            dgvHopDong.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.MultiSelect = false;
            dgvHopDong.ReadOnly = true;
            dgvHopDong.AllowUserToAddRows = false;
            dgvHopDong.ScrollBars = ScrollBars.Both;
        }

        private void btnTimSV_Click(object sender, EventArgs e)
        {
            string keyword = txtKey.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
            }
            else
            {
                dgvHopDong.DataSource = hopDongService.TimHopDong(keyword);

                SetTenCot();
            }

            if (dgvHopDong.Rows.Count > 0)
            {
                dgvHopDong.ClearSelection();
                dgvHopDong.Rows[0].Selected = true;
                dgvHopDong.CurrentCell = dgvHopDong.Rows[0].Cells[0];

                BindChiTiet();
            }
            else
            {
                MessageBox.Show("Không tìm thấy hợp đồng.");
            }
        }
           
        private void btnKetThucHopDong_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần kết thúc.");
                return;
            }

            string maHD = dgvHopDong.CurrentRow.Cells["MaHD"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn kết thúc hợp đồng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                hopDongService.KetThucHopDong(maHD);

                MessageBox.Show("Kết thúc hợp đồng thành công.");

                LoadData();
            }
        }
        
        private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BindChiTiet();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtKey.Clear();

            txtMSSV.Clear();
            txtHoLot.Clear();
            txtTen.Clear();
            txtTienCoc.Clear();
            txtPhong.Clear();

            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now;

            dgvHopDong.ClearSelection();

            LoadData();
        }
        private void btnXuatDanhSach_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHopDong.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu.");
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "Excel Workbook|*.xlsx";
                sfd.FileName = "DanhSachHopDong.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("HopDong");

                        // Header
                        for (int i = 0; i < dgvHopDong.Columns.Count; i++)
                        {
                            ws.Cell(1, i + 1).Value =
                                dgvHopDong.Columns[i].HeaderText;
                        }

                        // Data
                        for (int i = 0; i < dgvHopDong.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvHopDong.Columns.Count; j++)
                            {
                                ws.Cell(i + 2, j + 1).Value =
                                    dgvHopDong.Rows[i].Cells[j].Value?.ToString();
                            }
                        }

                        ws.Columns().AdjustToContents();

                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
    }
}