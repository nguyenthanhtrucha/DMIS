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
    public partial class FrmADDonTraPhong: Form
    {
        private TraPhongService traPhongService = new TraPhongService();
        private string maDonDangChon = "";
        public FrmADDonTraPhong()
        {
            InitializeComponent();
        }

        private void FrmADDonTraPhong_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDonTraPhong();
        }
        private void LoadComboBox()
        {
            cbBoLoc.Items.Clear();
            cbBoLoc.Items.Add("Tất cả");
            cbBoLoc.Items.Add("Chờ duyệt");
            cbBoLoc.Items.Add("Đã duyệt");
            cbBoLoc.Items.Add("Từ chối");
            cbBoLoc.SelectedIndex = 0;
        }

        private void LoadDonTraPhong()
        {
            string trangThai = cbBoLoc.Text;

            dgvDonTraPhong.DataSource =traPhongService.LayTatCaDonTraPhong(trangThai);

            ChinhHeaderDgv();
            StyleDgv();
        }

        private void dgvDonTraPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDonTraPhong.Rows[e.RowIndex];

            maDonDangChon = row.Cells["MaTraPHG"].Value?.ToString();

            txtMSSV.Text = row.Cells["MSSV"].Value?.ToString();
            txtPhong.Text = row.Cells["Phong"].Value?.ToString();

            txtNgayTraPhong.Text = row.Cells["NgayTraPHG"].Value == null
                ? ""
                : Convert.ToDateTime(row.Cells["NgayTraPHG"].Value).ToString("dd/MM/yyyy");

            object ngayKT = row.Cells["NgayKetThucHopDong"].Value;

            if (ngayKT == null || ngayKT == DBNull.Value)
            {
                txtNgayKTHD.Text = "";
            }
            else
            {
                DateTime ngay = Convert.ToDateTime(ngayKT);

                txtNgayKTHD.Text = ngay.Year <= 1
                    ? ""
                    : ngay.ToString("dd/MM/yyyy");
            }

            txtTrangThai.Text = row.Cells["KQTraPHG"].Value?.ToString();
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            XuLyDon("Đã duyệt");
        }
        private void cbBoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDonTraPhong();
        }
        private void ClearTextBox()
        {
            maDonDangChon = "";

            txtMSSV.Clear();
            txtPhong.Clear();
            txtNgayTraPhong.Clear();
            txtNgayKTHD.Clear();
            txtTrangThai.Clear();
        }

        private void ChinhHeaderDgv()
        {
            if (dgvDonTraPhong.Columns["MaTraPHG"] != null)
                dgvDonTraPhong.Columns["MaTraPHG"].HeaderText = "Mã đơn";

            if (dgvDonTraPhong.Columns["MSSV"] != null)
                dgvDonTraPhong.Columns["MSSV"].HeaderText = "MSSV";

            if (dgvDonTraPhong.Columns["HoTen"] != null)
                dgvDonTraPhong.Columns["HoTen"].HeaderText = "Họ tên";

            if (dgvDonTraPhong.Columns["Phong"] != null)
                dgvDonTraPhong.Columns["Phong"].HeaderText = "Phòng";

            if (dgvDonTraPhong.Columns["NgayTraPHG"] != null)
                dgvDonTraPhong.Columns["NgayTraPHG"].HeaderText = "Ngày muốn trả phòng";

            if (dgvDonTraPhong.Columns["NgayKetThucHopDong"] != null)
                dgvDonTraPhong.Columns["NgayKetThucHopDong"].HeaderText = "Ngày kết thúc HĐ";

            if (dgvDonTraPhong.Columns["DieuKienHpD"] != null)
                dgvDonTraPhong.Columns["DieuKienHpD"].HeaderText = "Điều kiện hợp đồng";

            if (dgvDonTraPhong.Columns["KQTraPHG"] != null)
                dgvDonTraPhong.Columns["KQTraPHG"].HeaderText = "Trạng thái";

            if (dgvDonTraPhong.Columns["CreatedAt"] != null)
                dgvDonTraPhong.Columns["CreatedAt"].HeaderText = "Ngày tạo";
        }
        private void XuLyDon(string ketQua)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maDonDangChon))
                {
                    MessageBox.Show("Vui lòng chọn đơn trả phòng cần xử lý.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc muốn {ketQua.ToLower()} đơn này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No) return;

                traPhongService.CapNhatTrangThaiDonTraPhong(maDonDangChon, ketQua);

                MessageBox.Show(
                    ketQua == "Đã duyệt"
                        ? "Duyệt trả phòng thành công. Hệ thống đã cập nhật sinh viên, lưu trú, hợp đồng và phòng."
                        : "Đã từ chối đơn trả phòng."
                );
                LoadDonTraPhong();
                ClearTextBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void StyleDgv()
        {
            dgvDonTraPhong.EnableHeadersVisualStyles = false;
            dgvDonTraPhong.ColumnHeadersHeightSizeMode =DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvDonTraPhong.ColumnHeadersHeight = 35;
            dgvDonTraPhong.RowHeadersVisible = false;
            dgvDonTraPhong.AllowUserToResizeRows = false;
            dgvDonTraPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonTraPhong.MultiSelect = false;
            dgvDonTraPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 88, 255);

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);

            dgvDonTraPhong.DefaultCellStyle.Font =new Font("Times New Roman", 10);

            dgvDonTraPhong.ColumnHeadersDefaultCellStyle.Alignment =DataGridViewContentAlignment.MiddleCenter;
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            XuLyDon("Từ chối");
        }
    }
    }

