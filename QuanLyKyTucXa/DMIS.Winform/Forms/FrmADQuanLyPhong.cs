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

namespace DMIS.Winform.Forms
{
    public partial class FrmADQuanLyPhong: Form
    {
        private readonly PhongService phongService=new PhongService();
        public FrmADQuanLyPhong()
        {
            InitializeComponent();
        }

        private void FrmADQuanLyPhong_Load(object sender, EventArgs e)
        {
            cbBoLoc.Items.Clear();
            cbBoLoc.Items.Add("Tất cả");
            cbBoLoc.Items.Add("Còn trống");
            cbBoLoc.Items.Add("Phòng đã đầy");
            cbBoLoc.SelectedIndex = 0;

            cbKhuVuc.Items.Clear();
            cbKhuVuc.Items.Add("Tất cả");
            cbKhuVuc.Items.Add("Nam");
            cbKhuVuc.Items.Add("Nữ");
            cbKhuVuc.SelectedIndex = 0;

            printPreviewDialog1.Document = printDocument1;

            LoadPhong();
        }
        private string LayTrangThai()
        {
            string text = cbBoLoc.Text;

            if (text == "Còn trống")
                return "AVAILABLE";

            if (text == "Phòng đã đầy")
                return "FULL";

            return "Tất cả";
        }

        private string LayGioiTinh()
        {
            if (cbKhuVuc.Text == "Nam")
                return "Nam";

            if (cbKhuVuc.Text == "Nữ")
                return "Nu";

            return "Tất cả";
        }

        private void LoadPhong()
        {
            string trangThai = LayTrangThai();
            string gioiTinh = LayGioiTinh();

            dgvPhong.DataSource = phongService.LayDanhSachPhong(trangThai, gioiTinh);
            DinhDangBangPhong();
        }

        private void btnTimPhong_Click(object sender, EventArgs e)
        {
            string maPhong = txtMaPhong.Text.Trim();

            if (maPhong == "")
            {
                LoadPhong();
                return;
            }

            dgvPhong.DataSource = phongService.TimPhong(maPhong);
            DinhDangBangPhong();
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            string maPhong = txtMaPhong.Text.Trim().ToUpper();

            if (maPhong == "")
            {
                MessageBox.Show("Vui lòng nhập mã phòng!");
                return;
            }

            if (!maPhong.StartsWith("A") && !maPhong.StartsWith("B"))
            {
                MessageBox.Show("Mã phòng phải bắt đầu bằng A hoặc B!\nA = khu Nam, B = khu Nữ");
                return;
            }

            bool result = phongService.ThemPhong(maPhong);

            if (!result)
            {
                MessageBox.Show("Phòng đã tồn tại hoặc mã phòng không hợp lệ!");
                return;
            }

            MessageBox.Show("Thêm phòng thành công!");

            txtMaPhong.Clear();
            LoadPhong();
        }

        private void btnXoaPhong_Click(object sender, EventArgs e)
        {
            string maPhong = txtMaPhong.Text.Trim();

            if (maPhong == "")
            {
                MessageBox.Show("Vui lòng nhập mã phòng cần xóa!");
                return;
            }

            bool result = phongService.XoaPhong(maPhong);

            if (!result)
            {
                MessageBox.Show("Không thể xóa phòng. Phòng không tồn tại hoặc đang có sinh viên!");
                return;
            }

            MessageBox.Show("Xóa phòng thành công!");
            txtMaPhong.Clear();
            LoadPhong();
        }

        private void cbBoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPhong();
        }

        private void cbKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPhong();
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPhong.Rows[e.RowIndex];

            txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
        }

        private void btnInPhong_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private int currentRow = 0;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font titleFont = new Font("Times New Roman", 13, FontStyle.Bold);
            Font headerFont = new Font("Times New Roman", 13, FontStyle.Bold);
            Font contentFont = new Font("Times New Roman", 13, FontStyle.Regular);

            int topMargin = 50;
            int leftMargin = 50;
            int y = topMargin;

            // Tiêu đề chỉ in ở đầu mỗi trang
            e.Graphics.DrawString(
                "DANH SÁCH PHÒNG KÝ TÚC XÁ",
                titleFont,
                Brushes.Black,
                250,
                y
            );

            y += 50;

            // Header cột
            e.Graphics.DrawString("Mã phòng", headerFont, Brushes.Black, leftMargin, y);
            e.Graphics.DrawString("Khu vực", headerFont, Brushes.Black, 170, y);
            e.Graphics.DrawString("Giới tính", headerFont, Brushes.Black, 300, y);
            e.Graphics.DrawString("Sức chứa", headerFont, Brushes.Black, 430, y);
            e.Graphics.DrawString("Hiện tại", headerFont, Brushes.Black, 550, y);
            e.Graphics.DrawString("Trạng thái", headerFont, Brushes.Black, 670, y);

            y += 35;

            while (currentRow < dgvPhong.Rows.Count)
            {
                DataGridViewRow row = dgvPhong.Rows[currentRow];

                if (row.IsNewRow)
                {
                    currentRow++;
                    continue;
                }

                // Nếu gần hết trang → sang trang mới
                if (y > e.MarginBounds.Bottom - 40)
                {
                    e.HasMorePages = true;
                    return;
                }

                e.Graphics.DrawString(
                    row.Cells["MaPhong"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    leftMargin,
                    y
                );

                e.Graphics.DrawString(
                    row.Cells["KhuVuc"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    170,
                    y
                );

                e.Graphics.DrawString(
                    row.Cells["GioiTinh"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    300,
                    y
                );

                e.Graphics.DrawString(
                    row.Cells["SucChua"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    430,
                    y
                );

                e.Graphics.DrawString(
                    row.Cells["SoLuongHienTai"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    550,
                    y
                );

                e.Graphics.DrawString(
                    row.Cells["TrangThai"].Value?.ToString(),
                    contentFont,
                    Brushes.Black,
                    670,
                    y
                );

                y += 30;
                currentRow++;
            }

            // In xong toàn bộ
            currentRow = 0;
            e.HasMorePages = false;
        }
        private void DinhDangBangPhong()
        {
            if (dgvPhong.Columns.Count == 0) return;

            if (dgvPhong.Columns["MaPhong"] != null)
                dgvPhong.Columns["MaPhong"].HeaderText = "Mã phòng";

            if (dgvPhong.Columns["KhuVuc"] != null)
                dgvPhong.Columns["KhuVuc"].HeaderText = "Khu vực";

            if (dgvPhong.Columns["GioiTinh"] != null)
                dgvPhong.Columns["GioiTinh"].HeaderText = "Giới tính";

            if (dgvPhong.Columns["SucChua"] != null)
                dgvPhong.Columns["SucChua"].HeaderText = "Sức chứa";

            if (dgvPhong.Columns["SoLuongHienTai"] != null)
                dgvPhong.Columns["SoLuongHienTai"].HeaderText = "Số lượng hiện tại";

            if (dgvPhong.Columns["GiaPhong"] != null)
            {
                dgvPhong.Columns["GiaPhong"].HeaderText = "Giá phòng";
                dgvPhong.Columns["GiaPhong"].DefaultCellStyle.Format = "N0";
            }

            if (dgvPhong.Columns["TrangThai"] != null)
                dgvPhong.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgvPhong.ColumnHeadersVisible = true;
            dgvPhong.EnableHeadersVisualStyles = false;
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvPhong.ColumnHeadersHeight = 35;

            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.ReadOnly = true;
            dgvPhong.AllowUserToAddRows = false;

            dgvPhong.DefaultCellStyle.Font = new Font("Times New Roman", 13);
            dgvPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 13, FontStyle.Bold);

            dgvPhong.RowTemplate.Height = 35;
        }
    }
}
