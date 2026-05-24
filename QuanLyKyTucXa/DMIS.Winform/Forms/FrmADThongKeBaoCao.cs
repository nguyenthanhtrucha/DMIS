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
using ClosedXML.Excel;
using System.IO;

namespace DMIS.Winform.Forms
{
    public partial class FrmADThongKeBaoCao: Form
    {
        public FrmADThongKeBaoCao()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cbThang.SelectedItem == null ||cbNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tháng và năm");
                return;
            }

            int thang = Convert.ToInt32(cbThang.SelectedItem);
            int nam = Convert.ToInt32(cbNam.SelectedItem);

            BaoCaoService service = new BaoCaoService();

            var tk = service.LayThongKe(thang, nam);

            if (tk == null)
            {
                MessageBox.Show("Không có dữ liệu");
                return;
            }

            txtSoLuongSV.Text = tk.SoLuongSinhVienLuuTru.ToString();

            txtSoLuongPhong.Text = tk.SoLuongPhong.ToString();

            txtPhongTrong.Text = tk.SoLuongPhongTrong0Nguoi.ToString();

            txtPhongThieu.Text = tk.SoLuongPhongConThieuNguoi.ToString();

            txtLapDay.Text = tk.TyLeLapDay + "%";

            txtDoanhThu.Text = tk.TongDoanhThu.ToString("N0") + " VNĐ";

            txtNo.Text = tk.SinhVienNo.ToString();
        }

        private void FrmADThongKeBaoCao_Load(object sender, EventArgs e)
        {
            cbThang.Items.Clear();
            cbNam.Items.Clear();

            for (int i = 1; i <= 12; i++)
                cbThang.Items.Add(i);

            for (int y = 2024; y <= 2035; y++)
                cbNam.Items.Add(y);

            cbThang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNam.DropDownStyle = ComboBoxStyle.DropDownList;

            cbThang.SelectedItem = DateTime.Now.Month;
            cbNam.SelectedItem = DateTime.Now.Year;
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (cbThang.SelectedItem == null || cbNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tháng và năm cần xuất báo cáo.");
                return;
            }

            int thang = Convert.ToInt32(cbThang.SelectedItem);
            int nam = Convert.ToInt32(cbNam.SelectedItem);

            BaoCaoService service = new BaoCaoService();
            var tk = service.LayThongKe(thang, nam);

            if (tk == null)
            {
                MessageBox.Show("Không có dữ liệu thống kê cho tháng/năm đã chọn.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = $"BC_THONG_KE_KTX_T{thang:00}_{nam}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add($"BC T{thang:00}-{nam}");

                    ws.Cell("A1").Value = "TRƯỜNG ĐẠI HỌC MỞ TP. HỒ CHÍ MINH";
                    ws.Cell("A2").Value = "BAN QUẢN LÝ KÝ TÚC XÁ";

                    ws.Cell("A4").Value = "BÁO CÁO THỐNG KÊ KÝ TÚC XÁ";
                    ws.Range("A4:G4").Merge();
                    ws.Cell("A4").Style.Font.Bold = true;
                    ws.Cell("A4").Style.Font.FontSize = 16;
                    ws.Cell("A4").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell("A5").Value = $"Kỳ báo cáo: Tháng {thang}/{nam}";
                    ws.Range("A5:G5").Merge();
                    ws.Cell("A5").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell("A7").Value = "STT";
                    ws.Cell("B7").Value = "Chỉ tiêu";
                    ws.Cell("C7").Value = "Giá trị";
                    ws.Cell("D7").Value = "Đơn vị";
                    ws.Cell("E7").Value = "Ghi chú";

                    ws.Range("A7:E7").Style.Font.Bold = true;
                    ws.Range("A7:E7").Style.Fill.BackgroundColor = XLColor.LightGray;
                    ws.Range("A7:E7").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range("A7:E7").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    int row = 8;

                    ws.Cell(row, 1).Value = 1;
                    ws.Cell(row, 2).Value = "Số lượng sinh viên lưu trú";
                    ws.Cell(row, 3).Value = tk.SoLuongSinhVienLuuTru;
                    ws.Cell(row, 4).Value = "Sinh viên";
                    row++;

                    ws.Cell(row, 1).Value = 2;
                    ws.Cell(row, 2).Value = "Số lượng phòng";
                    ws.Cell(row, 3).Value = tk.SoLuongPhong;
                    ws.Cell(row, 4).Value = "Phòng";
                    row++;

                    ws.Cell(row, 1).Value = 3;
                    ws.Cell(row, 2).Value = "Số lượng phòng trống 0 người ở";
                    ws.Cell(row, 3).Value = tk.SoLuongPhongTrong0Nguoi;
                    ws.Cell(row, 4).Value = "Phòng";
                    row++;

                    ws.Cell(row, 1).Value = 4;
                    ws.Cell(row, 2).Value = "Số lượng phòng còn thiếu người";
                    ws.Cell(row, 3).Value = tk.SoLuongPhongConThieuNguoi;
                    ws.Cell(row, 4).Value = "Phòng";
                    row++;

                    ws.Cell(row, 1).Value = 5;
                    ws.Cell(row, 2).Value = "Tỷ lệ lấp đầy";
                    ws.Cell(row, 3).Value = tk.TyLeLapDay / 100;
                    ws.Cell(row, 3).Style.NumberFormat.Format = "0.00%";
                    ws.Cell(row, 4).Value = "%";
                    row++;

                    ws.Cell(row, 1).Value = 6;
                    ws.Cell(row, 2).Value = "Tổng doanh thu";
                    ws.Cell(row, 3).Value = tk.TongDoanhThu;
                    ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(row, 4).Value = "VNĐ";
                    row++;

                    ws.Cell(row, 1).Value = 7;
                    ws.Cell(row, 2).Value = "Sinh viên nợ";
                    ws.Cell(row, 3).Value = tk.SinhVienNo;
                    ws.Cell(row, 4).Value = "Sinh viên";
                    row++;

                    ws.Range(8, 1, row - 1, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(8, 1, row - 1, 5).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    row += 2;
                    ws.Cell(row, 1).Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    row += 2;

                    ws.Cell(row, 2).Value = "Người lập báo cáo";
                    ws.Cell(row, 5).Value = "Ban quản lý KTX";

                    ws.Cell(row + 4, 2).Value = "(Ký, ghi rõ họ tên)";
                    ws.Cell(row + 4, 5).Value = "(Ký, ghi rõ họ tên)";

                    ws.Columns().AdjustToContents();

                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Xuất báo cáo thành công.");
            }
        }
    }
}
