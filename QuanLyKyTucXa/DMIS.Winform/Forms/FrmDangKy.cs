using DMIS.DataAccess;
using DMIS.Winform.Forms;
using DMIS.Winform.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMIS.Services;

namespace DMIS.Winform.Forms
{
    public partial class FrmDangKy: Form
    {
        private string selectedImagePath = "";
        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void picMinhChung_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Title = "Chọn ảnh";
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = openFile.FileName;

                picMinhChung.Image = Image.FromFile(selectedImagePath);
                picMinhChung.SizeMode = PictureBoxSizeMode.Zoom;
                lbChonAnh.Visible = false;
            }
        }
        //hàm lưu ảnh
        private string SaveMinhChungImage(string sourcePath, string mssv)
        {
            if (string.IsNullOrEmpty(sourcePath))
                return null;

            string folder = Path.Combine(Application.StartupPath, "Uploads", "MinhChung");
            Directory.CreateDirectory(folder);

            string ext = Path.GetExtension(sourcePath);
            string fileName = mssv + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ext;
            string destPath = Path.Combine(folder, fileName);

            File.Copy(sourcePath, destPath, true);

            return Path.Combine("Uploads", "MinhChung", fileName);
        }
        private void btnGuiDangKy_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string hoLot = txtHoLot.Text.Trim();
            string ten = txtTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string gioiTinh = rbNam.Checked ? "Nam" : "Nu";
            int namSinh = dtNgaySinh.Value.Year;
            string tinh = cbTinh.Text.Trim();
            string diaChiChiTiet = txtDiaChiChiTiet.Text.Trim();
            string maLoaiUT = cbDTUT.SelectedValue?.ToString();

            if (mssv == "" || hoLot == "" || ten == "" || email == "" || sdt == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!rbNam.Checked && !rbNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return;
            }

            if (tinh == "")
            {
                MessageBox.Show("Vui lòng chọn tỉnh/thành thường trú!");
                return;
            }

            if (maLoaiUT == null)
            {
                MessageBox.Show("Vui lòng chọn đối tượng ưu tiên!");
                return;
            }

            string randomPassword = PasswordHelper.GenerateRandomPassword();
            string minhChungPath = SaveMinhChungImage(selectedImagePath, mssv);

            DangKyService service = new DangKyService();

            var result = service.GuiDonDangKy(mssv,hoLot,ten,email,sdt,gioiTinh,namSinh,tinh,diaChiChiTiet,maLoaiUT,minhChungPath,randomPassword);

            if (!result.Success)
            {
                MessageBox.Show(result.Message);
                return;
            }

            MessageBox.Show(
                result.Message + "\n" +
                "Tài khoản: " + result.TaiKhoan + "\n" +
                "Mật khẩu: " + result.MatKhau + "\n" +
                "Phòng: " + result.MaPhong,
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }

        private void FrmDangKy_Load(object sender, EventArgs e)
        {
            cbTinh.Items.Clear();

            cbTinh.DropDownStyle = ComboBoxStyle.DropDown;
            cbTinh.AutoCompleteMode = AutoCompleteMode.None;
            cbTinh.AutoCompleteSource = AutoCompleteSource.ListItems;

            cbTinh.Items.AddRange(new object[]
            {
            "Tuyên Quang", "Cao Bằng", "Lai Châu", "Lào Cai", "Thái Nguyên",
            "Điện Biên", "Lạng Sơn", "Sơn La", "Phú Thọ", "Bắc Ninh",
            "Quảng Ninh", "TP. Hà Nội", "TP. Hải Phòng", "Hưng Yên",
            "Ninh Bình", "Thanh Hóa", "Nghệ An", "Hà Tĩnh", "Quảng Trị",
            "TP. Huế", "TP. Đà Nẵng", "Quảng Ngãi", "Gia Lai", "Đắk Lắk",
            "Khánh Hòa", "Lâm Đồng", "Đồng Nai", "Tây Ninh",
            "TP. Hồ Chí Minh", "Đồng Tháp", "An Giang", "Vĩnh Long",
            "TP. Cần Thơ", "Cà Mau"
            });

            cbTinh.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            using (var db = new DMIS_dbEntities())
            {
                var ds = db.DOITUONGUUTIENs.ToList();

                foreach (var item in ds)
                {
                    if (item.TenLoaiUT.Contains("Tỉnh xa"))
                        item.TenLoaiUT = "Tỉnh xa";
                }

                cbDTUT.DataSource = ds;
                cbDTUT.DisplayMember = "TenLoaiUT";
                cbDTUT.ValueMember = "MaLoaiUT";
            }
        }
    }
}
