using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement.PresentationLayer
{
    public partial class FRM_STARTPROGRAM : Form
    {
        public FRM_STARTPROGRAM()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
             FRM_LOGIN frm = new FRM_LOGIN();
            this.Hide();
            frm.Show();
        }
    }
}
