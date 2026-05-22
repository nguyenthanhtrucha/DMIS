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
using DMIS.Winform.Helpers;

namespace DMIS.Winform.Forms
{
    public partial class FrmSDLuuTru: Form
    {
        private SinhVienService svService =new SinhVienService();
        public FrmSDLuuTru()
        {
            InitializeComponent();
            LoadLuuTru();
        }
        private void LoadLuuTru()
        {
            if (SessionHelper.CurrentSV == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên đang đăng nhập.");
                return;
            }

            var data = svService.LaySvInfo(SessionHelper.CurrentSV.MSSV);

            if (data == null)
            {
                MessageBox.Show("Không tìm thấy thông tin lưu trú.");
                return;
            }

            txtMSSV.Text = data.MSSV;
            txtHoLot.Text = data.HoLot;
            txtTen.Text = data.Ten;
            txtSDT.Text = data.SDT;
            txtEmail.Text = data.EmailEdu;
            txtNgaySinh.Text = data.NgaySinh?.ToString("dd/MM/yyyy");
            txtGioiTinh.Text = data.GioiTinh;
            txtDTUT.Text = data.DoiTuongUuTien;
            txtDiaChiChiTiet.Text = data.DiaChi_ChiTiet;
            txtTinh.Text = data.DiaChi_Tinh;

            txtPhong.Text = data.MaPHG;
            txtNgayBatDau.Text = data.NgayBD?.ToString("dd/MM/yyyy");
            txtNgayKetThuc.Text = data.NgayKT?.ToString("dd/MM/yyyy");
            txtTrangThai.Text = DoiTrangThaiHD(data.TrangThaiHD);
        }
        private string DoiTrangThaiHD(string status)
        {
            switch (status)
            {
                case "ACTIVE":
                    return "Còn hiệu lực";

                case "EXPIRED":
                    return "Hết hạn";

                case "TERMINATED":
                    return "Đã kết thúc";

                default:
                    return status;
            }
        }
    }
}
