using ClosedXML.Excel;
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
    public partial class FrmADQuanLyHoaDon: Form
    {
        private HoaDonService hoaDonService = new HoaDonService();
        public FrmADQuanLyHoaDon()
        {
            InitializeComponent();
        }

        private void btnTaoHoaDon_Click(object sender, EventArgs e)
        {
            FrmADTaoHoaDon frm = new FrmADTaoHoaDon();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachHoaDon();
            }
        }
        private void DinhDang()
        {
            if (dgvHoaDon.Columns.Count == 0) return;

            if (dgvHoaDon.Columns.Contains("MaHD"))
            {
                dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HĐ";
                dgvHoaDon.Columns["MaHD"].Width = 120;
            }

            if (dgvHoaDon.Columns.Contains("MSSV"))
            {
                dgvHoaDon.Columns["MSSV"].HeaderText = "MSSV";
                dgvHoaDon.Columns["MSSV"].Width = 120;
            }

            if (dgvHoaDon.Columns.Contains("HoTen"))
            {
                dgvHoaDon.Columns["HoTen"].HeaderText = "Họ tên";
                dgvHoaDon.Columns["HoTen"].Width = 220;
            }

            if (dgvHoaDon.Columns.Contains("Phong"))
            {
                dgvHoaDon.Columns["Phong"].HeaderText = "Phòng";
                dgvHoaDon.Columns["Phong"].Width = 80;
            }

            if (dgvHoaDon.Columns.Contains("Thang"))
            {
                dgvHoaDon.Columns["Thang"].HeaderText = "Tháng";
                dgvHoaDon.Columns["Thang"].Width = 80;
            }

            if (dgvHoaDon.Columns.Contains("Nam"))
            {
                dgvHoaDon.Columns["Nam"].HeaderText = "Năm";
                dgvHoaDon.Columns["Nam"].Width = 80;
            }

            if (dgvHoaDon.Columns.Contains("TienPhong"))
            {
                dgvHoaDon.Columns["TienPhong"].HeaderText = "Tiền phòng";
                dgvHoaDon.Columns["TienPhong"].Width = 120;
            }

            if (dgvHoaDon.Columns.Contains("TienDien"))
            {
                dgvHoaDon.Columns["TienDien"].HeaderText = "Tiền điện";
                dgvHoaDon.Columns["TienDien"].Width = 120;
            }

            if (dgvHoaDon.Columns.Contains("TienNuoc"))
            {
                dgvHoaDon.Columns["TienNuoc"].HeaderText = "Tiền nước";
                dgvHoaDon.Columns["TienNuoc"].Width = 120;
            }

            if (dgvHoaDon.Columns.Contains("TongTien"))
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["TongTien"].Width = 130;
            }

            if (dgvHoaDon.Columns.Contains("TrangThai"))
            {
                dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvHoaDon.Columns["TrangThai"].Width = 150;
            }

            if (dgvHoaDon.Columns.Contains("TrangThaiHD"))
            {
                dgvHoaDon.Columns["TrangThaiHD"].HeaderText = "Trạng thái";
                dgvHoaDon.Columns["TrangThaiHD"].Width = 150;
            }

            if (dgvHoaDon.Columns.Contains("NgayHH"))
            {
                dgvHoaDon.Columns["NgayHH"].HeaderText = "Ngày hết hạn";
                dgvHoaDon.Columns["NgayHH"].Width = 130;
            }

            if (dgvHoaDon.Columns.Contains("MaDN"))
            {
                dgvHoaDon.Columns["MaDN"].HeaderText = "Mã điện nước";
                dgvHoaDon.Columns["MaDN"].Width = 120;
            }

            dgvHoaDon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvHoaDon.ColumnHeadersHeight = 45;

            dgvHoaDon.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvHoaDon.EnableHeadersVisualStyles = false;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font =
                new Font("Times New Roman", 12, FontStyle.Bold);

            dgvHoaDon.DefaultCellStyle.Font =
                new Font("Times New Roman", 11);

            dgvHoaDon.ReadOnly = true;

            dgvHoaDon.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHoaDon.MultiSelect = false;

            dgvHoaDon.AllowUserToAddRows = false;

            dgvHoaDon.ScrollBars = ScrollBars.Both;
        }
        private void LoadDanhSachHoaDon()
        {
            string trangThai = cbBoLoc.Text;
            dgvHoaDon.DataSource = hoaDonService.LayDanhSachHoaDon(trangThai);

            DinhDang();
        }
        private void FrmADQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            cbBoLoc.Items.Clear();
            cbBoLoc.Items.Add("Tất cả");
            cbBoLoc.Items.Add("Chưa thanh toán");
            cbBoLoc.Items.Add("Đã thanh toán");
            cbBoLoc.Items.Add("Quá hạn");
            cbBoLoc.SelectedIndex = 0;

            LoadDanhSachHoaDon();
        }

        private void cbBoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

            txtMSSV.Text = row.Cells["MSSV"].Value?.ToString();
            txtPhong.Text = row.Cells["Phong"].Value?.ToString();
            txtThang.Text = row.Cells["Thang"].Value?.ToString();
            txtNam.Text = row.Cells["Nam"].Value?.ToString();
            txtTienPhong.Text = row.Cells["TienPhong"].Value?.ToString();
            txtTienDien.Text = row.Cells["TienDien"].Value?.ToString();
            txtTienNuoc.Text = row.Cells["TienNuoc"].Value?.ToString();
            txtTongTien.Text = row.Cells["TongTien"].Value?.ToString();
            txtTrangThai.Text = row.Cells["TrangThaiHD"].Value?.ToString();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "DanhSachHoaDon.xlsx";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("HoaDon");

                for (int i = 0; i < dgvHoaDon.Columns.Count; i++)
                {
                    ws.Cell(1, i + 1).Value = dgvHoaDon.Columns[i].HeaderText;
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                }

                for (int i = 0; i < dgvHoaDon.Rows.Count; i++)
                {
                    if (dgvHoaDon.Rows[i].IsNewRow) continue;

                    for (int j = 0; j < dgvHoaDon.Columns.Count; j++)
                    {
                        ws.Cell(i + 2, j + 1).Value =
                            dgvHoaDon.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(sfd.FileName);
            }

            MessageBox.Show("Xuất danh sách hóa đơn thành công.");
        }
    }
}
