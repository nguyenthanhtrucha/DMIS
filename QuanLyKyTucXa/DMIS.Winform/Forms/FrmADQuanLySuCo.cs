using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.Services;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace DMIS.Winform.Forms
{
    public partial class FrmADQuanLySuCo: Form
    {
        private readonly SuCoService suCoService = new SuCoService();
        private byte[] anhMoi = null;
        private string maSCDangChon = "";

        public FrmADQuanLySuCo()
        {
            InitializeComponent();
        }
        private void LoadSuCo()
        {
            dgvSuCo.DataSource = suCoService.LayDanhSachSuCo(cbBoLoc.Text);

            dgvSuCo.ReadOnly = true;
            dgvSuCo.MultiSelect = false;
            dgvSuCo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuCo.AllowUserToAddRows = false;

            dgvSuCo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvSuCo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSuCo.ColumnHeadersHeight = 40;

            dgvSuCo.Columns["MaSC"].HeaderText = "Mã sự cố";
            dgvSuCo.Columns["MSSV"].HeaderText = "MSSV";
            dgvSuCo.Columns["Phong"].HeaderText = "Phòng";
            dgvSuCo.Columns["MoTa"].HeaderText = "Mô tả";
            dgvSuCo.Columns["MucDo"].HeaderText = "Mức độ";
            dgvSuCo.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvSuCo.Columns["NgayBaoCao"].HeaderText = "Ngày báo cáo";

            dgvSuCo.Columns["MaSC"].Width = 130;
            dgvSuCo.Columns["MSSV"].Width = 120;
            dgvSuCo.Columns["Phong"].Width = 80;
            dgvSuCo.Columns["MoTa"].Width = 350;
            dgvSuCo.Columns["MucDo"].Width = 120;
            dgvSuCo.Columns["TrangThai"].Width = 130;
            dgvSuCo.Columns["NgayBaoCao"].Width = 140;

            dgvSuCo.Columns["MoTa"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvSuCo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            if (dgvSuCo.Columns.Contains("ViTri"))
                dgvSuCo.Columns["ViTri"].Visible = false;

            if (dgvSuCo.Columns.Contains("HinhAnh"))
                dgvSuCo.Columns["HinhAnh"].Visible = false;

            dgvSuCo.EnableHeadersVisualStyles = false;
            dgvSuCo.ColumnHeadersDefaultCellStyle.Font =new System.Drawing.Font("Times New Roman", 13, System.Drawing.FontStyle.Bold);
            dgvSuCo.DefaultCellStyle.Font =new System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Regular);
        }
        private void FrmADQuanLySuCo_Load(object sender, EventArgs e)
        {
            cbBoLoc.Items.Clear();
            cbBoLoc.Items.Add("Tất cả");
            cbBoLoc.Items.Add("Hôm nay");
            cbBoLoc.Items.Add("Khẩn cấp");
            cbBoLoc.Items.Add("Chờ xử lý");
            cbBoLoc.Items.Add("Đang xử lý");
            cbBoLoc.Items.Add("Đã xử lý");

            cbBoLoc.SelectedIndex = 0;
            LoadSuCo();
        }

        private void cbBoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSuCo();            
        }

        private void dgvSuCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSuCo.Rows[e.RowIndex];

            maSCDangChon = row.Cells["MaSC"].Value?.ToString();

            txtMoTaSuCo.Text = row.Cells["MoTa"].Value?.ToString();
            txtMucDo.Text = row.Cells["MucDo"].Value?.ToString();

            byte[] bytes = row.Cells["HinhAnh"].Value as byte[];
            HienThiAnh(bytes);

            string trangThai = row.Cells["TrangThai"].Value?.ToString();

            btnTiepNhan.Enabled = trangThai == "Chờ xử lý";
            btnXacNhan.Enabled = trangThai == "Đang xử lý";

            // Tạm mở để cập nhật ảnh cho DB
            btnCapNhatAnh.Enabled = true;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maSCDangChon))
            {
                MessageBox.Show("Vui lòng chọn sự cố.");
                return;
            }

            bool kq = suCoService.CapNhatTrangThai(maSCDangChon, "Đã xử lý");

            if (kq)
            {
                MessageBox.Show("Đã xử lý sự cố.");
                LoadSuCo();
            }
        }
        private void btnCapNhatAnh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maSCDangChon))
            {
                MessageBox.Show("Vui lòng chọn một sự cố trước.");
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                byte[] bytes = File.ReadAllBytes(ofd.FileName);

                bool kq = suCoService.CapNhatHinhAnh(maSCDangChon, bytes);

                if (!kq)
                {
                    MessageBox.Show("Cập nhật ảnh thất bại.");
                    return;
                }

                HienThiAnh(bytes);

                MessageBox.Show("Cập nhật ảnh thành công.");

                LoadSuCo();
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgvSuCo.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "DanhSachSuCo.xlsx";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Danh sách sự cố");

                ws.Cell(1, 1).Value = "Mã sự cố";
                ws.Cell(1, 2).Value = "MSSV";
                ws.Cell(1, 3).Value = "Phòng";
                ws.Cell(1, 4).Value = "Mô tả";
                ws.Cell(1, 5).Value = "Mức độ";
                ws.Cell(1, 6).Value = "Trạng thái";
                ws.Cell(1, 7).Value = "Ngày báo cáo";
                ws.Cell(1, 8).Value = "Hình ảnh";

                ws.Range("A1:H1").Style.Font.Bold = true;
                ws.Range("A1:H1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range("A1:H1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Column(1).Width = 18;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 45;
                ws.Column(5).Width = 15;
                ws.Column(6).Width = 18;
                ws.Column(7).Width = 20;
                ws.Column(8).Width = 18;

                int excelRow = 2;

                foreach (DataGridViewRow row in dgvSuCo.Rows)
                {
                    if (row.IsNewRow) continue;

                    ws.Cell(excelRow, 1).Value = row.Cells["MaSC"].Value?.ToString();
                    ws.Cell(excelRow, 2).Value = row.Cells["MSSV"].Value?.ToString();
                    ws.Cell(excelRow, 3).Value = row.Cells["Phong"].Value?.ToString();
                    ws.Cell(excelRow, 4).Value = row.Cells["MoTa"].Value?.ToString();
                    ws.Cell(excelRow, 5).Value = row.Cells["MucDo"].Value?.ToString();
                    ws.Cell(excelRow, 6).Value = row.Cells["TrangThai"].Value?.ToString();
                    ws.Cell(excelRow, 7).Value = row.Cells["NgayBaoCao"].Value?.ToString();

                    ws.Row(excelRow).Height = 75;

                    ws.Range(excelRow, 1, excelRow, 8)
                        .Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell(excelRow, 4).Style.Alignment.WrapText = true;

                    var imgBytes = row.Cells["HinhAnh"].Value as byte[];

                    if (imgBytes != null && imgBytes.Length > 0)
                    {
                        string tempPath = Path.Combine(
                            Path.GetTempPath(),
                            Guid.NewGuid().ToString() + ".png"
                        );

                        File.WriteAllBytes(tempPath, imgBytes);

                        var picture = ws.AddPicture(tempPath)
                            .MoveTo(ws.Cell(excelRow, 8), 5, 5);

                        picture.Width = 85;
                        picture.Height = 85;
                    }

                    excelRow++;
                }

                ws.SheetView.FreezeRows(1);

                ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                wb.SaveAs(sfd.FileName);
            }

            MessageBox.Show("Xuất Excel thành công.");
        }
           
        private void btnTiepNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maSCDangChon))
            {
                MessageBox.Show("Vui lòng chọn sự cố.");
                return;
            }

            bool kq = suCoService.CapNhatTrangThai(maSCDangChon, "Đang xử lý");
            if (kq)
            {
                MessageBox.Show("Đã chuyển thông tin đến nhân viên Kỹ Thuật.");
                LoadSuCo();
            }
        }
        private void HienThiAnh(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                picSuCo.Image = null;
                return;
            }

            using (MemoryStream ms = new MemoryStream(bytes))
            using (Image img = Image.FromStream(ms))
            {
                picSuCo.Image = new Bitmap(img);
            }

            picSuCo.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
