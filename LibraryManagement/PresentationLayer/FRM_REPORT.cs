using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.BusnissLayer;
using System.Windows.Forms;

namespace LibraryManagement.PresentationLayer
{
    public partial class FRM_REPORT : Form
    {
        public FRM_REPORT()
        {
            InitializeComponent();
        }
        BusinessClass Business = new BusinessClass();

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void FRM_REPORT_Load(object sender, EventArgs e)
        {
            FRM_MN frm = new FRM_MN();

            lbl_FullName.Text = frm.lbl_FullName.Text;
            lbl_TypeOfUser.Text = frm.lbl_TypeOfUser.Text;
            lbl_NowDate.Text = DateTime.Now.ToString();

            DataTable dt1 = new DataTable();
            dt1 = Business.CountOfBookSell();
            lbl1.Text = dt1.Rows[0][0].ToString();
            ////////////////////////////////////
            DataTable dt2 = new DataTable();
            dt2 = Business.CountOfStudents();
            lbl2.Text = dt2.Rows[0][0].ToString();
            //////////////////////////////////////
            DataTable dt3 = new DataTable();
            dt3 = Business.CountOfBooks();
            lbl3.Text = dt3.Rows[0][0].ToString();
            ////////////////////////////////////
            DataTable dt4 = new DataTable();
            dt4 = Business.CountOfUsers();
            lbl4.Text = dt4.Rows[0][0].ToString();
            //////////////////////////////////////
            DataTable dt5 = new DataTable();
            dt5 = Business.CountOfCategories();
            lbl5.Text = dt5.Rows[0][0].ToString();
            ////////////////////////////////////
            DataTable dt6 = new DataTable();
            dt6 = Business.CountOfBookBorrow();
            lbl6.Text = dt6.Rows[0][0].ToString();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            printDocument1.Print();
        }

        private void btnPrintView_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void btnPrintSetting_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap img = new Bitmap(panel1.Width, panel1.Height);
            panel1.DrawToBitmap(img, new Rectangle(Point.Empty, panel1.Size));
            e.Graphics.DrawImage(img, 0, 0);
        }
    }
}
