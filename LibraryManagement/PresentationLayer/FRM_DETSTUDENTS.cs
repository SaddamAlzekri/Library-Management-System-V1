using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagement.BusnissLayer;

namespace LibraryManagement.PresentationLayer
{
    public partial class FRM_DETSTUDENTS: Form
    {
        BusinessClass BusinessClass = new BusinessClass();
       
        public FRM_DETSTUDENTS()
        {
            InitializeComponent();
        }

        private void bunifuDatepicker2_onValueChanged(object sender, EventArgs e)
        {

        }

        private void FRM_DETBOOKS_Load(object sender, EventArgs e)
        {
            

            

        }

        private void btnAddBooks_Click(object sender, EventArgs e)
        {

        }

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_Title_Click(object sender, EventArgs e)
        {

        }

        private void txt_Category_Click(object sender, EventArgs e)
        {

        }

        private void txt_ID_Click(object sender, EventArgs e)
        {

        }

        private void txt_Author_Click(object sender, EventArgs e)
        {

        }

        private void txt_Price_Click(object sender, EventArgs e)
        {

        }
    }
}
