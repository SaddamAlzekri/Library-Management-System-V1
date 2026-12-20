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
    public partial class FRM_DELETEMESSAGE : Form
    {
        public int ID;
        public string DelState = "";
        FrmHome frmHome;

        public FRM_DELETEMESSAGE(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }


        public FRM_DELETEMESSAGE()
        {
            InitializeComponent();
        }
        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        BusinessClass BusinessClass = new BusinessClass();

        private void btnOk_Click(object sender, EventArgs e)
        {
           // FrmHome frmHome = new FrmHome();

            if (DelState == "Categories")
            {
                BusinessClass.DeleteContact(ID);
                frmHome.RefreshCateGory();
                this.Hide();
            }
            else if (DelState == "Books")
            {
                BusinessClass.DeleteBooks(ID);
                this.Hide();
                frmHome.RefreshBooks();
            }
            else if (DelState == "Students")
            {
                BusinessClass.DeleteStudents(ID);
                this.Hide();
                frmHome.RefreshStudents();
            }
            else if (DelState == "Sell")
            {
                BusinessClass.DeleteBookSell(ID);
                this.Hide();
                frmHome.RefreshBookSell();
            }
            else if (DelState == "Borrow")
            {
                BusinessClass.DeleteBookBorrow(ID);
                this.Hide();
                frmHome.RefreshBorrow();
            }
            else if (DelState == "Users")
            {
                BusinessClass.DeleteUSer(ID);
                this.Hide();
                frmHome.RefreshUsers();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
