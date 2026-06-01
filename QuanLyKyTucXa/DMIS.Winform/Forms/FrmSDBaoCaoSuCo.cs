using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.Winform.Helpers;
using DMIS.Services;
using DMIS.DataAccess;
using System.IO;
using System.Drawing.Imaging;


namespace DMIS.Winform.Forms
{
    public partial class FrmSDBaoCaoSuCo: Form
    {
        private byte[] anhSuCo = null;
        public FrmSDBaoCaoSuCo()
        {
            InitializeComponent();
            LoadDanhSachSuCo();
        }        
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter ="Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // Đọc byte để lưu DB
                anhSuCo = NenAnhTruocKhiLuu(openFile.FileName);

                if (anhSuCo.Length > 500 * 1024)
                {
                    MessageBox.Show(
                        "Ảnh vẫn còn quá lớn sau khi nén.\n" +
                        "Vui lòng chọn ảnh khác."
                    );

                    anhSuCo = null;
                    return;
                }

                // Xóa ảnh cũ
                if (picSuCo.Image != null)
                {
                    picSuCo.Image.Dispose();
                    picSuCo.Image = null;
                }

                // Load ảnh an toàn hơn
                using (FileStream fs = new FileStream(
                    openFile.FileName,
                    FileMode.Open,
                    FileAccess.Read))
                {
                    Image img = Image.FromStream(fs);

                    picSuCo.Image = new Bitmap(img);
                }

                picSuCo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở ảnh.\n\n" + ex.Message
                );

                anhSuCo = null;
                picSuCo.Image = null;
            }
        }
        private void LoadDanhSachSuCo()
        {
            if (SessionHelper.CurrentSV == null)
                return;

            using (var db = new DMIS_dbEntities())
            {
                var ds = db.SUCOes
                    .Where(sc => sc.MSSV == SessionHelper.CurrentSV.MSSV)
                    .OrderByDescending(sc => sc.NgayBC)
                    .Select(sc => new
                    {
                        MaSC = sc.MaSC,
                        MoTa = sc.MoTa,
                        Phong = sc.MaPHG,
                        HinhAnh = sc.HinhAnh,
                        MucDo = sc.MucDo,
                        TrangThai = sc.TrangThaiSC,
                        NgayBaoCao = sc.NgayBC
                    }).ToList();

                dgvSuCo.DataSource = ds;

                if (dgvSuCo.Columns.Contains("HinhAnh"))
                    dgvSuCo.Columns["HinhAnh"].Visible = false;

                dgvSuCo.Columns["MaSC"].HeaderText = "Mã sự cố";
                dgvSuCo.Columns["MoTa"].HeaderText = "Mô tả sự cố";
                dgvSuCo.Columns["Phong"].HeaderText = "Phòng";
                dgvSuCo.Columns["MucDo"].HeaderText = "Mức độ";
                dgvSuCo.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvSuCo.Columns["NgayBaoCao"].HeaderText = "Ngày báo cáo";
                dgvSuCo.RowHeadersVisible = false;

                dgvSuCo.AllowUserToAddRows = false;
                dgvSuCo.AllowUserToResizeRows = false;
                dgvSuCo.ReadOnly = true;

                dgvSuCo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvSuCo.ColumnHeadersHeight = 40;
                dgvSuCo.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvSuCo.DefaultCellStyle.Font =
                    new Font("Times New Roman", 12);

                dgvSuCo.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Times New Roman", 12, FontStyle.Bold);

                dgvSuCo.EnableHeadersVisualStyles = false;

                dgvSuCo.Columns["MaSC"].Width = 170;
                dgvSuCo.Columns["Phong"].Width = 70;
                dgvSuCo.Columns["MucDo"].Width = 100;
                dgvSuCo.Columns["TrangThai"].Width = 120;
                dgvSuCo.Columns["NgayBaoCao"].Width = 110;

                // Cột mô tả rộng nhất
                dgvSuCo.Columns["MoTa"].Width = 500;
            }
        }
        private void btnGuiSuCo_Click(object sender, EventArgs e)
        {
            if (SessionHelper.CurrentSV == null)
            {
                MessageBox.Show("Không tìm thấy thông tin sinh viên đang đăng nhập!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMoTaSuCo.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả sự cố!");
                return;
            }

            if (string.IsNullOrWhiteSpace(SessionHelper.CurrentSV.MaPHG))
            {
                MessageBox.Show("Sinh viên chưa có phòng nên không thể báo sự cố!");
                return;
            }

            string mucDo = rbKhanCap.Checked ? "Khẩn cấp" : "Bình thường";

            SuCoService service = new SuCoService();

            service.GuiSuCo(SessionHelper.CurrentSV.MSSV,SessionHelper.CurrentSV.MaPHG,txtMoTaSuCo.Text.Trim(),mucDo,anhSuCo);
            MessageBox.Show("Gửi báo cáo sự cố thành công!");

            txtMoTaSuCo.Clear();
            rbBinhThuong.Checked = true;

            // Xóa ảnh sau khi gửi
            picSuCo.Image = null;

            // Load lại danh sách bên dưới
            LoadDanhSachSuCo();
        }

        private void dgvSuCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSuCo.Rows[e.RowIndex];

            // Đổ mô tả lên textbox
            txtMoTaSuCo.Text = row.Cells["MoTa"].Value?.ToString();

            // Đổ mức độ lên radio button
            string mucDo = row.Cells["MucDo"].Value?.ToString();

            if (mucDo == "Khẩn cấp")
                rbKhanCap.Checked = true;
            else
                rbBinhThuong.Checked = true;

            // Đổ ảnh lên PictureBox
            byte[] hinhAnh = row.Cells["HinhAnh"].Value as byte[];

            if (hinhAnh != null && hinhAnh.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(hinhAnh))
                {
                    picSuCo.Image = Image.FromStream(ms);
                }

                picSuCo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picSuCo.Image = null;
            }

        }
        private byte[] NenAnhTruocKhiLuu(
    string filePath,
    int maxWidth = 900,
    int quality = 70)
        {
            using (Image original = Image.FromFile(filePath))
            {
                int newWidth = original.Width;
                int newHeight = original.Height;

                if (original.Width > maxWidth)
                {
                    newWidth = maxWidth;
                    newHeight =
                        original.Height * maxWidth / original.Width;
                }

                using (Bitmap resized = new Bitmap(newWidth, newHeight))
                using (Graphics g = Graphics.FromImage(resized))
                using (MemoryStream ms = new MemoryStream())
                {
                    g.DrawImage(original, 0, 0, newWidth, newHeight);

                    ImageCodecInfo jpgEncoder =
                        ImageCodecInfo.GetImageDecoders()
                        .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                    EncoderParameters encoderParams =
                        new EncoderParameters(1);

                    encoderParams.Param[0] =
                        new EncoderParameter(
                            System.Drawing.Imaging.Encoder.Quality,
                            quality
                        );

                    resized.Save(ms, jpgEncoder, encoderParams);

                    return ms.ToArray();
                }
            }
        }
    }
}

