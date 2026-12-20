using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagement.BusnissLayer;

namespace LibraryManagement.PresentationLayer
{
    public partial class FRM_LOGIN : Form
    {
        public FRM_LOGIN()
        {
            InitializeComponent();
        }
        BusinessClass Business = new BusinessClass();

        private void btnAddBooks_Click(object sender, EventArgs e)
        {
            FRM_MN frm = new FRM_MN();

            string Password = Txt_PassWord.Text;
            string UserName = Txt_UserName.Text;

            DataTable dt1 = new DataTable();

            dt1 = Business.GetUserNameAndPassword(UserName, Password);

            if (dt1.Rows.Count > 0)
            {
                this.Hide();

                frm.FullName = dt1.Rows[0]["FullName"].ToString();
                frm.TypeOfUser = dt1.Rows[0]["TypeOfUser"].ToString();

                int NumPermission = Convert.ToInt16(dt1.Rows[0]["Permission"].ToString());

                frm.Permission = NumPermission;
                frm.Show();

            }
            else
            {
                FRM_NOTICES frm2 = new FRM_NOTICES();
                frm2.Show();
            }

            
        }

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void FRM_LOGIN_Load(object sender, EventArgs e)
        {
        }

    }
}
