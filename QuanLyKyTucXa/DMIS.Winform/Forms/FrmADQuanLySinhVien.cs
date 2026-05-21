using DMIS.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.DataAccess;
using ClosedXML.Excel;

namespace DMIS.Winform.Forms
{
    public partial class FrmADQuanLySinhVien: Form
    {
        private SinhVienService sinhVienService = new SinhVienService();
        public FrmADQuanLySinhVien()
        {
            InitializeComponent();
        }        

        private void FrmADQuanLySinhVien_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadTinh();
            LoadSinhVien();
            ResetForm();
        }

        private void LoadComboBox()
        {
            cbGioiTinh.Items.Clear();
            cbGioiTinh.Items.Add("Nam");
            cbGioiTinh.Items.Add("Nữ");

            cbDTUT.DataSource = sinhVienService.LayDanhSachDoiTuongUuTien();
            cbDTUT.DisplayMember = "TenLoaiUT";
            cbDTUT.ValueMember = "MaLoaiUT";
            cbDTUT.SelectedIndex = -1;
                            
        }
        private void LoadTinh()
        {
            cbTinh.Items.Clear();

            cbTinh.Items.AddRange(new string[]
            {
        "Tuyên Quang",
        "Cao Bằng",
        "Lai Châu",
        "Lào Cai",
        "Thái Nguyên",
        "Điện Biên",
        "Lạng Sơn",
        "Sơn La",
        "Phú Thọ",
        "Bắc Ninh",
        "Quảng Ninh",
        "TP. Hà Nội",
        "TP. Hải Phòng",
        "Hưng Yên",
        "Ninh Bình",
        "Thanh Hóa",
        "Nghệ An",
        "Hà Tĩnh",
        "Quảng Trị",
        "TP. Huế",
        "TP. Đà Nẵng",
        "Quảng Ngãi",
        "Gia Lai",
        "Đắk Lắk",
        "Khánh Hòa",
        "Lâm Đồng",
        "Đồng Nai",
        "Tây Ninh",
        "TP. Hồ Chí Minh",
        "Đồng Tháp",
        "An Giang",
        "Vĩnh Long",
        "TP. Cần Thơ",
        "Cà Mau"
            });
        }
        private void LoadSinhVien()
        {
            dgvSinhVien.DataSource = sinhVienService.LayDanhSachSinhVien();

            dgvSinhVien.Columns["MSSV"].HeaderText = "MSSV";
            dgvSinhVien.Columns["HoLot"].HeaderText = "Họ Lót";
            dgvSinhVien.Columns["Ten"].HeaderText = "Tên";
            dgvSinhVien.Columns["SDT"].HeaderText = "SĐT";
            dgvSinhVien.Columns["EmailEdu"].HeaderText = "Email";
            dgvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvSinhVien.Columns["MaPHG"].HeaderText = "Phòng";
            dgvSinhVien.Columns["MaLoaiUT"].HeaderText = "Đối tượng UT";
            dgvSinhVien.Columns["DiaChi_ChiTiet"].HeaderText = "Địa chỉ";
            dgvSinhVien.Columns["DiaChi_Tinh"].HeaderText = "Tỉnh";
            dgvSinhVien.Columns["TrangThai"].HeaderText = "TT Lưu Trú";
            dgvSinhVien.Columns["MaHopDong"].HeaderText = "Mã HĐ";
            dgvSinhVien.Columns["NgayBD"].HeaderText = "Ngày bắt đầu";
            dgvSinhVien.Columns["NgayKT"].HeaderText = "Ngày kết thúc";
            dgvSinhVien.Columns["TrangThaiHD"].HeaderText = "TT Hợp Đồng";

            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ScrollBars = ScrollBars.Both;

            dgvSinhVien.Font = new Font("Times New Roman", 13, FontStyle.Regular);
            dgvSinhVien.DefaultCellStyle.Font = new Font("Times New Roman", 8, FontStyle.Regular);

            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSinhVien.ColumnHeadersHeight = 40;

            dgvSinhVien.RowTemplate.Height = 35;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
        }

        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng nhập MSSV.");
                txtMSSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoLot.Text))
            {
                MessageBox.Show("Vui lòng nhập họ lót.");
                txtHoLot.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên.");
                txtTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email.");
                txtEmail.Focus();
                return false;
            }

            if (!txtEmail.Text.Trim().EndsWith("@ou.edu.vn"))
            {
                MessageBox.Show("Email phải đúng dạng @ou.edu.vn.");
                txtEmail.Focus();
                return false;
            }

            if (cbGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính.");
                return false;
            }

            if (cbDTUT.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đối tượng ưu tiên.");
                return false;
            }

            if (dtNgayKetThuc.Value.Date <= dtNgayBatDau.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc hợp đồng phải sau ngày bắt đầu.");
                return false;
            }

            return true;
        }
        private string LayMaGioiTinh(string gioiTinh)
        {
            if (gioiTinh == "Nữ")
                return "Nu";

            if (gioiTinh == "Nam")
                return "Nam";

            return gioiTinh;
        }
        private SINHVIEN LaySinhVienTuForm()
        {
            return new SINHVIEN
            {
                MSSV = txtMSSV.Text.Trim(),
                HoLot = txtHoLot.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                EmailEdu = txtEmail.Text.Trim(),
                GioiTinh = LayMaGioiTinh(cbGioiTinh.Text),
                NgaySinh = dtNgaySinh.Value.Date,
                MaPHG = string.IsNullOrWhiteSpace(txtPhong.Text) ? null : txtPhong.Text.Trim(),
                MaLoaiUT = cbDTUT.SelectedValue?.ToString(),
                DiaChi_ChiTiet = txtDiaChiChiTiet.Text.Trim(),
                DiaChi_Tinh = cbTinh.Text,
                TrangThai = "ACTIVE"
            };
        }

        private void btnThemSv_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraNhap())
                    return;

                SINHVIEN sv = LaySinhVienTuForm();

                sinhVienService.ThemSinhVienVaHopDong(
                    sv,
                    dtNgayBatDau.Value,
                    dtNgayKetThuc.Value,
                    txtTrangThai.Text.Trim()
                );

                MessageBox.Show("Thêm sinh viên thành công.");
                LoadSinhVien();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sinh viên: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraNhap())
                    return;

                SINHVIEN sv = LaySinhVienTuForm();

                sinhVienService.SuaSinhVienVaHopDong(
                    sv,
                    dtNgayBatDau.Value,
                    dtNgayKetThuc.Value,
                    txtTrangThai.Text.Trim()
                );

                MessageBox.Show("Sửa sinh viên thành công.");
                LoadSinhVien();
                ResetForm();
            }
            catch (Exception ex)
            {
                string loi = ex.Message;

                if (ex.InnerException != null)
                    loi += "\n\nChi tiết 1: " + ex.InnerException.Message;

                if (ex.InnerException?.InnerException != null)
                    loi += "\n\nChi tiết 2: " + ex.InnerException.InnerException.Message;

                MessageBox.Show("Lỗi sửa sinh viên:\n" + loi);
            }
        }

        private void btnXoaSV_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMSSV.Text))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xóa sinh viên này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                    return;

                sinhVienService.XoaSinhVien(txtMSSV.Text.Trim());

                MessageBox.Show("Xóa sinh viên thành công.");
                LoadSinhVien();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sinh viên: " + ex.Message);
            }
        }

        private void btnTimSV_Click(object sender, EventArgs e)
        {
            string key = txtKey.Text.Trim();

            if (string.IsNullOrWhiteSpace(key))
            {
                LoadSinhVien();
                return;
            }

            dgvSinhVien.DataSource = sinhVienService.TimSinhVien(key);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadSinhVien();
        }

        private void ResetForm()
        {
            txtMSSV.Clear();
            txtHoLot.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtPhong.Clear();
            txtDiaChiChiTiet.Clear();
            txtKey.Clear();

            cbGioiTinh.SelectedIndex = -1;
            cbDTUT.SelectedIndex = -1;
            cbTinh.SelectedIndex = -1;

            dtNgaySinh.Value = DateTime.Now;
            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now.AddMonths(6);

            txtTrangThai.Text = "ACTIVE";

            txtMSSV.Enabled = true;
        }

       

        private DateTime LayNgayAnToan(object value, DateTime ngayMacDinh)
        {
            if (value == null || value == DBNull.Value)
                return ngayMacDinh;

            DateTime ngay;

            if (!DateTime.TryParse(value.ToString(), out ngay))
                return ngayMacDinh;

            if (ngay < dtNgaySinh.MinDate || ngay > dtNgaySinh.MaxDate)
                return ngayMacDinh;

            return ngay;
        }
        private string HienThiTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case "ACTIVE":
                    return "Đang ở";
                case "TEMPORARY_ABSENT":
                    return "Tạm vắng";
                case "LEFT":
                    return "Đã rời";
                default:
                    return trangThai;
            }
        }
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

            txtMSSV.Text = row.Cells["MSSV"].Value?.ToString();
            txtHoLot.Text = row.Cells["HoLot"].Value?.ToString();
            txtTen.Text = row.Cells["Ten"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            txtEmail.Text = row.Cells["EmailEdu"].Value?.ToString();
            cbGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
            txtPhong.Text = row.Cells["MaPHG"].Value?.ToString();
            txtDiaChiChiTiet.Text = row.Cells["DiaChi_ChiTiet"].Value?.ToString();
            cbGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString() == "Nu"? "Nữ": row.Cells["GioiTinh"].Value?.ToString();
            string maLoaiUT = row.Cells["MaLoaiUT"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(maLoaiUT))
                cbDTUT.SelectedValue = maLoaiUT;

            dtNgaySinh.Value = LayNgayAnToan(row.Cells["NgaySinh"].Value,DateTime.Now);

            dtNgayBatDau.Value = LayNgayAnToan(row.Cells["NgayBD"].Value,DateTime.Now
            );

            dtNgayKetThuc.Value = LayNgayAnToan(row.Cells["NgayKT"].Value,DateTime.Now.AddMonths(6));

            if (row.Cells["TrangThai"] != null)
            {
                txtTrangThai.Text = HienThiTrangThai(row.Cells["TrangThai"].Value?.ToString());
            }
            else
            {
                txtTrangThai.Text = "";
            }

            txtMSSV.Enabled = false;
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            save.Title = "Xuất danh sách sinh viên";
            save.FileName = "DanhSachSinhVien.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("SinhVien");

                    int colIndex = 1;

                    // Ghi tiêu đề cột
                    for (int i = 0; i < dgvSinhVien.Columns.Count; i++)
                    {
                        if (dgvSinhVien.Columns[i].Visible)
                        {
                            worksheet.Cell(1, colIndex).Value = dgvSinhVien.Columns[i].HeaderText;
                            worksheet.Cell(1, colIndex).Style.Font.Bold = true;
                            colIndex++;
                        }
                    }

                    // Ghi dữ liệu
                    int rowIndex = 2;

                    foreach (DataGridViewRow row in dgvSinhVien.Rows)
                    {
                        if (row.IsNewRow) continue;

                        colIndex = 1;

                        for (int i = 0; i < dgvSinhVien.Columns.Count; i++)
                        {
                            if (dgvSinhVien.Columns[i].Visible)
                            {
                                worksheet.Cell(rowIndex, colIndex).Value =
                                    row.Cells[i].Value?.ToString() ?? "";

                                colIndex++;
                            }
                        }

                        rowIndex++;
                    }

                    worksheet.Columns().AdjustToContents();

                    workbook.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
        }
    }
}
