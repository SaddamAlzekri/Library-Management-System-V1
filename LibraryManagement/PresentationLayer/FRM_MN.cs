using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.BusnissLayer;
using System.Windows.Forms;


namespace LibraryManagement.PresentationLayer
{
    public partial class FRM_MN : Form
    {
        public FRM_MN()
        {
            InitializeComponent();
        }

        public int Permission = -1;
        BusinessClass Business = new BusinessClass();

        public string FullName = "";
        public string TypeOfUser = "";
        string state = "";



        //public void RefreshCateGory()
        //{
        //    dataGridView1.DataSource = Business.GetAllCategories();
        //    if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("CategoryName"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "الأصناف";
        //    }
        //}

        //public void RefreshStudents()
        //{
        //    dataGridView1.DataSource = Business.GetAllStudents();
        //    if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Location"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "اسم الطالب";
        //        dataGridView1.Columns[2].HeaderText = "الموقع";
        //        dataGridView1.Columns[3].HeaderText = "رقم الهاتف";
        //        dataGridView1.Columns[4].HeaderText = "البريد الإلكتروني";
        //        dataGridView1.Columns[5].HeaderText = "المدرسة";
        //        dataGridView1.Columns[6].HeaderText = "القسم";
        //        dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
        //    }
        //}

        //public void RefreshBookSell()
        //{
        //    dataGridView1.DataSource = Business.GetAllBookSell();
        //    if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("BooksTitle"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
        //        dataGridView1.Columns[2].HeaderText = "المشتري";
        //        dataGridView1.Columns[3].HeaderText = "السعر";
        //        dataGridView1.Columns[4].HeaderText = "التاريخ";
        //    }
        //}

        //public void RefreshBooks()
        //{
        //    dataGridView1.DataSource = Business.GetAllBooks();
        //    if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Title"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
        //        dataGridView1.Columns[2].HeaderText = "المؤلف";
        //        dataGridView1.Columns[3].HeaderText = "التصنيف";
        //        dataGridView1.Columns[4].HeaderText = "السعر";
        //        dataGridView1.Columns[5].HeaderText = "التاريخ";
        //        dataGridView1.Columns[6].HeaderText = "التقييم";
        //        dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
        //    }
        //}

        //public void RefreshBorrow()
        //{
        //    dataGridView1.DataSource = Business.GetAllBookBorrow();
        //    if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Date1"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "اسم المشتري";
        //        dataGridView1.Columns[2].HeaderText = "اسم الكتاب";
        //        dataGridView1.Columns[3].HeaderText = "بداية الاستعارة";
        //        dataGridView1.Columns[4].HeaderText = "نهاية الاستعارة";
        //        dataGridView1.Columns[5].HeaderText = "السعر";
        //    }
        //}

        //public void RefreshUsers()
        //{
        //    dataGridView1.DataSource = Business.GetAllUsers();
        //    if (dataGridView1.Columns.Contains("UserName") && dataGridView1.Columns.Contains("PassWord"))
        //    {
        //        dataGridView1.Columns[0].HeaderText = "التسلسل";
        //        dataGridView1.Columns[1].HeaderText = "الاسم الكامل";
        //        dataGridView1.Columns[2].HeaderText = "اسم المستخدم";
        //        dataGridView1.Columns[3].HeaderText = "كلمة المرور";
        //        dataGridView1.Columns[4].HeaderText = "نوع المستخدم";
        //        dataGridView1.Columns[5].HeaderText = "الصلاحيات";
        //    }
        //}

        //private void SetPermission(int Permission)
        //{
        //    if (Permission == -1)
        //    {

        //        button2.Enabled = true;
        //        button3.Enabled = true;
        //        button4.Enabled = true;
        //        button5.Enabled = true;
        //        button6.Enabled = true;
        //        button7.Enabled = true;

        //    }
        //    else
        //    {
        //        if ((Permission & 1) != 1)
        //        {
        //            button2.Enabled = false;
        //        }

        //        if ((Permission & 2) != 2)
        //        {
        //            button3.Enabled = false;
        //        }

        //        if ((Permission & 4) != 4)
        //        {
        //            button4.Enabled = false;
        //        }

        //        if ((Permission & 8) != 8)
        //        {
        //            button5.Enabled = false;
        //        }

        //        if ((Permission & 16) != 16)
        //        {
        //            button6.Enabled = false;
        //        }

        //        if ((Permission & 32) != 32)
        //        {
        //            button7.Enabled = false;
        //        }
        //    }
        //}

        //private void setCountOfLIMB()
        //{
        //    DataTable dt1 = new DataTable();
        //    dt1 = Business.CountOfBookSell();
        //    lbl1.Text = dt1.Rows[0][0].ToString();
        //    ////////////////////////////////////
        //    DataTable dt2 = new DataTable();
        //    dt2 = Business.CountOfBookBorrow();
        //    lbl2.Text = dt2.Rows[0][0].ToString();
        //    //////////////////////////////////////
        //    DataTable dt3 = new DataTable();
        //    dt3 = Business.CountOfBooks();
        //    lbl3.Text = dt3.Rows[0][0].ToString();
        //    ////////////////////////////////////
        //    DataTable dt4 = new DataTable();
        //    dt4 = Business.CountOfCategories();
        //    lbl4.Text = dt4.Rows[0][0].ToString();
        //    //////////////////////////////////////
        //    DataTable dt5 = new DataTable();
        //    dt5 = Business.CountOfStudents();
        //    lbl5.Text = dt5.Rows[0][0].ToString();
        //    ////////////////////////////////////
        //    DataTable dt6 = new DataTable();
        //    dt6 = Business.CountOfUsers();
        //    lbl6.Text = dt6.Rows[0][0].ToString();
        //}

        private void FRM_MN_Load(object sender, EventArgs e)
        {
            P_MAIN.Visible = true;
            P_HOME.Visible = false;
            lblTitle.Text = "الرئيسية";
            lbl_FullName.Text = FullName;
            lbl_TypeOfUser.Text = TypeOfUser;
           // setCountOfLIMB();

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

            //SetPermission(Permission);

            if (Permission == -1)
            {

                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;
                button7.Enabled = true;

            }
            else
            {
                if ((Permission & 1) != 1)
                {
                    button2.Enabled = false;
                }

                if ((Permission & 2) != 2)
                {
                    button3.Enabled = false;
                }

                if ((Permission & 4) != 4)
                {
                    button4.Enabled = false;
                }

                if ((Permission & 8) != 8)
                {
                    button5.Enabled = false;
                }

                if ((Permission & 16) != 16)
                {
                    button6.Enabled = false;
                }

                if ((Permission & 32) != 32)
                {
                    button7.Enabled = false;
                }
            }
        }

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            if (P_MB.Size.Width == 205)
            {
                P_MB.Width = 50;
                button1.RightToLeft = RightToLeft.Yes;
                button2.RightToLeft = RightToLeft.Yes;
                button3.RightToLeft = RightToLeft.Yes;
                button4.RightToLeft = RightToLeft.Yes;
                button5.RightToLeft = RightToLeft.Yes;
                button6.RightToLeft = RightToLeft.Yes;
                button7.RightToLeft = RightToLeft.Yes;
            }
            else
            {
                P_MB.Width = 205;
                button1.RightToLeft = RightToLeft.No;
                button2.RightToLeft = RightToLeft.No;
                button3.RightToLeft = RightToLeft.No;
                button4.RightToLeft = RightToLeft.No;
                button5.RightToLeft = RightToLeft.No;
                button6.RightToLeft = RightToLeft.No;
                button7.RightToLeft = RightToLeft.No;
            }
        }

        private void BnfImgBtnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void BnfImgBtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            P_MAIN.Visible = true;
            P_HOME.Visible = false;
            lblTitle.Text = "الرئيسية";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "الكتب";
            P_Diplay.Controls.Clear();

            FrmHome frmHome = new FrmHome("Books");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "الطلاب";
            P_Diplay.Controls.Clear();


            FrmHome frmHome = new FrmHome("Students");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "المبيعات";
            P_Diplay.Controls.Clear();

            FrmHome frmHome = new FrmHome("Sell");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "الاستعارة";
            P_Diplay.Controls.Clear();


            FrmHome frmHome = new FrmHome("Borrow");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "المستخدمين";
            P_Diplay.Controls.Clear();

            FrmHome frmHome = new FrmHome("Users");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            P_MAIN.Visible = false;
            P_HOME.Visible = true;
            lblTitle.Text = "الاصناف";
            P_Diplay.Controls.Clear();

            FrmHome frmHome = new FrmHome("Categories");
            frmHome.TopLevel = false;
            frmHome.Dock = DockStyle.Fill;
            P_Diplay.Controls.Add(frmHome);
            frmHome.Show();
            frmHome.BringToFront();
        }

        private void FRM_MN_Activated(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();
            dt1 = Business.CountOfBookSell();
            lbl1.Text = dt1.Rows[0][0].ToString();
            ////////////////////////////////////
            DataTable dt2 = new DataTable();
            dt2 =  Business.CountOfStudents();
            lbl2.Text = dt2.Rows[0][0].ToString();
            //////////////////////////////////////
            DataTable dt3 = new DataTable();
            dt3 = Business.CountOfBooks();
            lbl3.Text = dt3.Rows[0][0].ToString();
            ////////////////////////////////////
            DataTable dt4 = new DataTable();
            dt4 =  Business.CountOfUsers();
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

        private void BnfImgBtnInfo_Click(object sender, EventArgs e)
        {
            FRM_REPORT frm = new FRM_REPORT();
            frm.Show();
        }

        private void BnfImgBtnLock_Click(object sender, EventArgs e)
        {
            this.Hide();
            FRM_LOGIN frm = new FRM_LOGIN();
            frm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            FRM_ADDBOOKS frm = new FRM_ADDBOOKS();
            frm.ID = 0;
            frm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            FRM_ADDSTUDENTS FCAT = new FRM_ADDSTUDENTS();
            FCAT.ID = 0;
            FCAT.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            FRM_MAKESELL FCAT = new FRM_MAKESELL();
            FCAT.ID = 0;
            FCAT.StateDel = "Insert";
            FCAT.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            PresentationLayer.FRM_Borrow FCAT = new FRM_Borrow();
            FCAT.ID = 0;
            FCAT.StateDel = "Insert";
            FCAT.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            PresentationLayer.FRM_ADDCAT FCAT = new FRM_ADDCAT();
            FCAT.ID = 0;
            FCAT.Show();
        }
    }
}
