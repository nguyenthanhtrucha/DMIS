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
    public partial class FrmADQuanLyHopDong: Form
    {
        public FrmADQuanLyHopDong()
        {
            InitializeComponent();
        }

        private void btnTaoHopDong_Click(object sender, EventArgs e)
        {
            FrmADTaoHopDong frm = new FrmADTaoHopDong();
            frm.Show();
        }
    }
}
