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
    public partial class FrmDangKy: Form
    {
        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void picMinhChung_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            //openFile.Title = "Chọn ảnh";
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picMinhChung.Image = Image.FromFile(openFile.FileName);
                picMinhChung.SizeMode = PictureBoxSizeMode.Zoom;
                lbChonAnh.Visible = false;
            }
        }
    }
}
