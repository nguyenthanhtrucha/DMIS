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
    public partial class FrmSDBaoCaoSuCo: Form
    {
        public FrmSDBaoCaoSuCo()
        {
            InitializeComponent();
        }
        private string imagePath = "";
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFile.FileName;
                picSuCo.Image = Image.FromFile(imagePath);
                picSuCo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}

