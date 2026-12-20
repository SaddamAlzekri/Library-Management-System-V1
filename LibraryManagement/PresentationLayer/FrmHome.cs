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
    public partial class FrmHome : Form
    {
        BusinessClass Business = new BusinessClass();
        string state = "";

        public FrmHome()
        {
            InitializeComponent();
        }

        public FrmHome(string _State)
        {
            InitializeComponent();
            this.state = _State;
        }

        void GetId()
        {
            PresentationLayer.FRM_DELETEMESSAGE frm = new FRM_DELETEMESSAGE();
            frm.ID = (int)dataGridView1.CurrentRow.Cells[1].Value;
        }

        public void RefreshBooks()
        {
            dataGridView1.DataSource = Business.GetAllBooks();
            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Title"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                dataGridView1.Columns[2].HeaderText = "المؤلف";
                dataGridView1.Columns[3].HeaderText = "التصنيف";
                dataGridView1.Columns[4].HeaderText = "السعر";
                dataGridView1.Columns[5].HeaderText = "التاريخ";
                dataGridView1.Columns[6].HeaderText = "التقييم";
                dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
            }
        }

        public void RefreshCateGory()
        {
            dataGridView1.DataSource = Business.GetAllCategories();
            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("CategoryName"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "الأصناف";
            }
        }

        public void RefreshStudents()
        {
            dataGridView1.DataSource = Business.GetAllStudents();
            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Location"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الطالب";
                dataGridView1.Columns[2].HeaderText = "الموقع";
                dataGridView1.Columns[3].HeaderText = "رقم الهاتف";
                dataGridView1.Columns[4].HeaderText = "البريد الإلكتروني";
                dataGridView1.Columns[5].HeaderText = "المدرسة";
                dataGridView1.Columns[6].HeaderText = "القسم";
                dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
            }
        }

        public void RefreshBookSell()
        {
            dataGridView1.DataSource = Business.GetAllBookSell();
            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("BooksTitle"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                dataGridView1.Columns[2].HeaderText = "المشتري";
                dataGridView1.Columns[3].HeaderText = "السعر";
                dataGridView1.Columns[4].HeaderText = "التاريخ";
            }
        }

        public void RefreshBorrow()
        {
            dataGridView1.DataSource = Business.GetAllBookBorrow();
            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Date1"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم المشتري";
                dataGridView1.Columns[2].HeaderText = "اسم الكتاب";
                dataGridView1.Columns[3].HeaderText = "بداية الاستعارة";
                dataGridView1.Columns[4].HeaderText = "نهاية الاستعارة";
                dataGridView1.Columns[5].HeaderText = "السعر";
            }
        }

        public void RefreshUsers()
        {
            dataGridView1.DataSource = Business.GetAllUsers();
            if (dataGridView1.Columns.Contains("UserName") && dataGridView1.Columns.Contains("PassWord"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "الاسم الكامل";
                dataGridView1.Columns[2].HeaderText = "اسم المستخدم";
                dataGridView1.Columns[3].HeaderText = "كلمة المرور";
                dataGridView1.Columns[4].HeaderText = "نوع المستخدم";
                dataGridView1.Columns[5].HeaderText = "الصلاحيات";
            }
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            if (state == "Categories")
            {
                PresentationLayer.FRM_ADDCAT FCAT = new FRM_ADDCAT(this);
                FCAT.ID = 0;
                FCAT.Show();
            }
            else if (state == "Books")
            {
                PresentationLayer.FRM_ADDBOOKS FCAT = new FRM_ADDBOOKS(this);
                FCAT.ID = 0;
                FCAT.Show();
            }
            else if (state == "Students")
            {
                PresentationLayer.FRM_ADDSTUDENTS FCAT = new FRM_ADDSTUDENTS(this);
                FCAT.ID = 0;
                FCAT.Show();
            }
            else if (state == "Sell")
            {
                PresentationLayer.FRM_MAKESELL FCAT = new FRM_MAKESELL(this);
                FCAT.ID = 0;
                FCAT.StateDel = "Insert";
                FCAT.Show();
            }
            else if (state == "Borrow")
            {
                PresentationLayer.FRM_Borrow FCAT = new FRM_Borrow(this);
                FCAT.ID = 0;
                FCAT.StateDel = "Insert";
                FCAT.Show();
            }
            else if (state == "Users")
            {
                PresentationLayer.FRM_ADDUSER FCAT = new FRM_ADDUSER(this);
                FCAT.ID = 0;
                FCAT.Permission = 0;
                FCAT.StateDel = "Users";
                FCAT.Show();
            }
        }

        private void bunifuThinButton22_Click(object sender, EventArgs e)
        {
            if (state == "Categories")
            {
                PresentationLayer.FRM_ADDCAT FCAT = new FRM_ADDCAT(this);
                FCAT.bunifuThinButton21.ButtonText = "تعديل";
                FCAT.bmtxtCategoryName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Books")
            {

                FRM_ADDBOOKS frm = new FRM_ADDBOOKS(this);
                frm.bnmTxt_ID.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[0].Value);
                frm.bnmTxt_Title.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
                frm.bnmtxt_Author.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[2].Value);
                frm.cb_Categories.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);
                frm.bnmtxt_Price.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[4].Value);
                string dateString = dataGridView1.CurrentRow.Cells[5].Value.ToString();

                string imagePath = "";
                imagePath = Convert.ToString(dataGridView1.CurrentRow.Cells[7].Value);

                if (imagePath.Length > 5)
                {
                    frm.pictureBox2.Image = Image.FromFile(imagePath);
                }
                
                frm.image = dataGridView1.CurrentRow.Cells[7].Value.ToString();

                DateTime date = DateTime.Parse(dateString);
                frm.bunifuDatepicker1.Value = date;
                frm.bunifuRating1.Value = Convert.ToInt16(dataGridView1.CurrentRow.Cells[6].Value);
                frm.btnAddBooks.ButtonText = "تعديل";
                frm.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                frm.Show();
            }
            else if (state == "Students")
            {
                FRM_ADDSTUDENTS frm = new FRM_ADDSTUDENTS(this);

                frm.bnmTxt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                frm.bnmTxt_Name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                frm.bnmtxt_Location.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                frm.bnmtxt_Phone.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                frm.bnmtxt_Email.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                frm.bnmtxt_School.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                frm.bnmtxt_Dept.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();

                string imagePath = dataGridView1.CurrentRow.Cells[7].Value.ToString();
                frm.image = dataGridView1.CurrentRow.Cells[7].Value.ToString();
                frm.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                frm.Cover.Image = Image.FromFile(imagePath);

                frm.btnAddStudents.ButtonText = "تعديل";

                frm.Show();
            }
            else if (state == "Sell")
            {
                FRM_MAKESELL frm = new FRM_MAKESELL(this);

                frm.txt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                frm.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);

                frm.StateDel = "Update";
                frm.txt_Price.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

                frm.btnAddSells.ButtonText = "تعديل";
                string dateString = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                DateTime date = DateTime.Parse(dateString);
                frm.bunifuDatepicker2.Value = date;
                frm.Show();
            }
            else if (state == "Borrow")
            {
                FRM_Borrow frm = new FRM_Borrow(this);

                frm.txt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                frm.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);

                frm.StateDel = "Update";

                frm.btnAddBookBorrow.ButtonText = "تعديل";

                string dateString = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                DateTime date = DateTime.Parse(dateString);
                frm.bunifuDatepicker1.Value = date;

                string dateString2 = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                DateTime date2 = DateTime.Parse(dateString2);
                frm.bunifuDatepicker2.Value = date2;

                frm.txt_Price.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();

                frm.Show();
            }
            else if (state == "Users")
            {
                FRM_ADDUSER frm = new FRM_ADDUSER(this);

                frm.Txt_UserId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                frm.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);

                frm.StateDel = "Update";

                frm.btnAddUser.ButtonText = "تعديل";

                frm.Txt_FullName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();

                frm.Txt_UserName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();

                frm.Txt_PassWord.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

                frm.StateUser = dataGridView1.CurrentRow.Cells[4].Value.ToString();

                frm.Permission = Convert.ToInt16(dataGridView1.CurrentRow.Cells[5].Value);

                frm.Show();
            }
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {
            if (state == "Categories")
            {
                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Categories";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Books")
            {

                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Books";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Students")
            {
                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Students";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Sell")
            {
                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Sell";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Borrow")
            {
                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Borrow";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
            else if (state == "Users")
            {
                PresentationLayer.FRM_DELETEMESSAGE FCAT = new FRM_DELETEMESSAGE(this);
                FCAT.DelState = "Users";
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FCAT.Show();
            }
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            if (state == "Books")
            {
                PresentationLayer.FRM_DETBOOKS frm = new FRM_DETBOOKS();
                DataTable dt = new System.Data.DataTable();
                dt = Business.GetAllCategoriesByID((int)dataGridView1.CurrentRow.Cells[0].Value);

                object obj1 = dt.Rows[0]["ID"];
                object obj2 = dt.Rows[0]["Title"];
                object obj3 = dt.Rows[0]["Author"];
                object obj4 = dt.Rows[0]["Category"];
                object obj5 = dt.Rows[0]["Price"];
                object obj6 = dt.Rows[0]["Date"];
                object obj7 = dt.Rows[0]["Rate"];
                object obj8 = dt.Rows[0]["Cover"];

                frm.txt_ID.Text = obj1.ToString();
                frm.txt_Title.Text = obj2.ToString();
                frm.txt_Category.Text = obj3.ToString();
                frm.txt_Author.Text = obj4.ToString();
                frm.txt_Price.Text = obj5.ToString();

                DateTime date = DateTime.Parse(obj6.ToString());
                frm.bunifuDatepicker2.Value = date;
                frm.bunifuRating2.Value = Convert.ToInt16(obj7);
                string image = obj8.ToString();
                frm.pictureBox2.Image = Image.FromFile(image);

                frm.Show();
            }
            else if (state == "Students")
            {
                FRM_DETSTUDENTS frm = new FRM_DETSTUDENTS();
                frm.txt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                frm.txt_Name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                frm.txt_Location.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                frm.txt_Phone.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                frm.txt_Email.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                frm.txt_School.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                frm.txt_Dept.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();

                string imagePath = dataGridView1.CurrentRow.Cells[7].Value.ToString();

                frm.Cover.Image = Image.FromFile(imagePath);
                frm.Show();
            }
            else if (state == "Sell")
            {
                FRM_MAKESELL frm = new FRM_MAKESELL();

                frm.txt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                frm.Name = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                frm.Title = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                frm.btnAddSells.Visible = true;
                frm.txt_Price.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

                string dateString = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                DateTime date = DateTime.Parse(dateString);
                frm.bunifuDatepicker2.Value = date;
                frm.Show();
            }
        }

        private void FrmHome_Activated(object sender, EventArgs e)
        {

            if (state == "Categories")
            {
                RefreshCateGory();
            }
            else if (state == "Books")
            {
                RefreshBooks();
            }
            else if (state == "Students")
            {
                RefreshStudents();
            }
            else if (state == "Sell")
            {
                RefreshBookSell();
            }
            else if (state == "Borrow")
            {
                RefreshBorrow();
            }
            else if (state == "Users")
            {
                RefreshUsers();
            }
        }

        private void bunifuMaterialTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            if (state == "Categories")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchCategories(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
            else if (state == "Books")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchBooks(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
            else if (state == "Students")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchStudents(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
            else if (state == "Sell")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchBookSell(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
            else if (state == "Borrow")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchBookBorrow(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
            else if (state == "Users")
            {
                DataTable dt = new System.Data.DataTable();
                dt = Business.SearchUsers(bunifuMaterialTextbox1.Text);

                dataGridView1.DataSource = dt;
            }
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
           // MessageBox.Show(state);

            if (state == "Categories")
            {
                //RefreshCateGory();
                bunifuThinButton24.Visible = false;

                dataGridView1.DataSource = Business.GetAllCategories();
                if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("CategoryName"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "الأصناف";
                }
            }
            else if (state == "Books")
            {
                //  RefreshBooks();
                bunifuThinButton24.Visible = true;

                dataGridView1.DataSource = Business.GetAllBooks();
                if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Title"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                    dataGridView1.Columns[2].HeaderText = "المؤلف";
                    dataGridView1.Columns[3].HeaderText = "التصنيف";
                    dataGridView1.Columns[4].HeaderText = "السعر";
                    dataGridView1.Columns[5].HeaderText = "التاريخ";
                    dataGridView1.Columns[6].HeaderText = "التقييم";
                    dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
                }
            }
            else if (state == "Students")
            {
                //RefreshStudents();
                bunifuThinButton24.Visible = true;

                dataGridView1.DataSource = Business.GetAllStudents();
                if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Location"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الطالب";
                    dataGridView1.Columns[2].HeaderText = "الموقع";
                    dataGridView1.Columns[3].HeaderText = "رقم الهاتف";
                    dataGridView1.Columns[4].HeaderText = "البريد الإلكتروني";
                    dataGridView1.Columns[5].HeaderText = "المدرسة";
                    dataGridView1.Columns[6].HeaderText = "القسم";
                    dataGridView1.Columns[7].HeaderText = "صورة الغلاف";
                }
            }
            else if (state == "Sell")
            {
                //RefreshBookSell();

                dataGridView1.DataSource = Business.GetAllBookSell();
                bunifuThinButton24.Visible = true;

                if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("BooksTitle"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                    dataGridView1.Columns[2].HeaderText = "المشتري";
                    dataGridView1.Columns[3].HeaderText = "السعر";
                    dataGridView1.Columns[4].HeaderText = "التاريخ";
                }
            }
            else if (state == "Borrow")
            {
                // RefreshBorrow();
                bunifuThinButton24.Visible = false;

                dataGridView1.DataSource = Business.GetAllBookBorrow();
                if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Date1"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم المشتري";
                    dataGridView1.Columns[2].HeaderText = "اسم الكتاب";
                    dataGridView1.Columns[3].HeaderText = "بداية الاستعارة";
                    dataGridView1.Columns[4].HeaderText = "نهاية الاستعارة";
                    dataGridView1.Columns[5].HeaderText = "السعر";
                }
            }
            else if (state == "Users")
            {
                // RefreshUsers();
                bunifuThinButton24.Visible = false;

                dataGridView1.DataSource = Business.GetAllUsers();
                if (dataGridView1.Columns.Contains("UserName") && dataGridView1.Columns.Contains("PassWord"))
                {
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "الاسم الكامل";
                    dataGridView1.Columns[2].HeaderText = "اسم المستخدم";
                    dataGridView1.Columns[3].HeaderText = "كلمة المرور";
                    dataGridView1.Columns[4].HeaderText = "نوع المستخدم";
                    dataGridView1.Columns[5].HeaderText = "الصلاحيات";
                }
            }
        }


    }
}
