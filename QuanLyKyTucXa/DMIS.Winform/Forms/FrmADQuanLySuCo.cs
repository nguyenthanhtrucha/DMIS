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
using System.Drawing.Imaging;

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
        private byte[] NenAnhTruocKhiLuu(string filePath, int maxWidth = 900, int quality = 70)
        {
            using (Image original = Image.FromFile(filePath))
            {
                int newWidth = original.Width;
                int newHeight = original.Height;

                if (original.Width > maxWidth)
                {
                    newWidth = maxWidth;
                    newHeight = original.Height * maxWidth / original.Width;
                }

                using (Bitmap resized = new Bitmap(newWidth, newHeight))
                using (Graphics g = Graphics.FromImage(resized))
                using (MemoryStream ms = new MemoryStream())
                {
                    g.DrawImage(original, 0, 0, newWidth, newHeight);

                    ImageCodecInfo jpgEncoder = ImageCodecInfo.GetImageDecoders()
                        .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                    EncoderParameters encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(
                        System.Drawing.Imaging.Encoder.Quality,
                        quality
                    );

                    resized.Save(ms, jpgEncoder, encoderParams);
                    return ms.ToArray();
                }
            }
        }
        private void LoadSuCo()
        {
            dgvSuCo.DataSource = suCoService.LayDanhSachSuCo(cbBoLoc.Text);
            if (dgvSuCo.Columns.Contains("HinhAnh"))
                dgvSuCo.Columns["HinhAnh"].Visible = false;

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

            btnTiepNhan.Enabled = false;
            btnXacNhan.Enabled = false;
            btnCapNhatAnh.Enabled = false;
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

            string trangThai = row.Cells["TrangThai"].Value?.ToString();

            btnTiepNhan.Enabled = trangThai == "Chờ xử lý";
            btnXacNhan.Enabled = trangThai == "Đang xử lý";
            btnCapNhatAnh.Enabled = true;

            try
            {
                byte[] bytes = suCoService.LayHinhAnhSuCo(maSCDangChon);
                HienThiAnh(bytes);
            }
            catch (Exception ex)
            {
                if (picSuCo.Image != null)
                {
                    picSuCo.Image.Dispose();
                    picSuCo.Image = null;
                }

                MessageBox.Show(
                    "Không thể tải hình ảnh sự cố.\n" +
                    "Ảnh có thể quá lớn hoặc SQL Server phản hồi chậm.\n\n" +
                    ex.Message,
                    "Lỗi tải ảnh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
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

                byte[] bytes = NenAnhTruocKhiLuu(ofd.FileName);

                if (bytes.Length > 500 * 1024)
                {
                    MessageBox.Show("Ảnh sau khi nén vẫn còn lớn. Vui lòng chọn ảnh nhỏ hơn.");
                    return;
                }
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
                var ds = suCoService.LayDanhSachSuCoDeXuatExcel(cbBoLoc.Text)
                                   as List<SuCoService.SuCoView>;

                foreach (var item in ds)
                {
                    ws.Cell(excelRow, 1).Value = item.MaSC;
                    ws.Cell(excelRow, 2).Value = item.MSSV;
                    ws.Cell(excelRow, 3).Value = item.Phong;
                    ws.Cell(excelRow, 4).Value = item.MoTa;
                    ws.Cell(excelRow, 5).Value = item.MucDo;
                    ws.Cell(excelRow, 6).Value = item.TrangThai;

                    if (item.NgayBaoCao != null)
                    {
                        ws.Cell(excelRow, 7).Value = item.NgayBaoCao.Value;
                        ws.Cell(excelRow, 7).Style.DateFormat.Format = "dd/MM/yyyy";
                    }

                    ws.Row(excelRow).Height = 75;

                    ws.Range(excelRow, 1, excelRow, 8)
                        .Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell(excelRow, 4).Style.Alignment.WrapText = true;

                    if (item.HinhAnh != null && item.HinhAnh.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(item.HinhAnh))
                        {
                            ws.AddPicture(ms)
                                .MoveTo(ws.Cell(excelRow, 8))
                                .WithSize(90, 70);
                        }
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

                btnTiepNhan.Enabled = false;
                btnXacNhan.Enabled = true;
            }
        }
        private void HienThiAnh(byte[] bytes)
        {
            if (picSuCo.Image != null)
            {
                picSuCo.Image.Dispose();
                picSuCo.Image = null;
            }

            if (bytes == null || bytes.Length == 0)
                return;

            using (MemoryStream ms = new MemoryStream(bytes))
            using (Image img = Image.FromStream(ms))
            {
                picSuCo.Image = new Bitmap(img);
            }

            picSuCo.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void dgvSuCo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
