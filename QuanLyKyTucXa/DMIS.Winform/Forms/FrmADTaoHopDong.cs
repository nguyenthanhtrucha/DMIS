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

namespace DMIS.Winform.Forms
{
    public partial class FrmADTaoHopDong: Form
    {
        private readonly HopDongService hopDongService=new HopDongService();
        public FrmADTaoHopDong()
        {
            InitializeComponent();
        }

      
    }
}
