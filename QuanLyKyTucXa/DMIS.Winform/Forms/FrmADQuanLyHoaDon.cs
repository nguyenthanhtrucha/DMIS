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
        public FrmADQuanLyHoaDon()
        {
            InitializeComponent();
        }

        private void btnTaoHoaDon_Click(object sender, EventArgs e)
        {
            FrmADTaoHoaDon frm = new FrmADTaoHoaDon();
            frm.Show();
        }
    }
}
