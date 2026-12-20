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
    public partial class FRM_Borrow: Form
    {
        public int ID;
        public string Name = "";
        public string Title = "";
        public string StateDel = "";
        FrmHome frmHome;

        public FRM_Borrow()
        {
            InitializeComponent();
        }

        public FRM_Borrow(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }


        BusinessClass Business = new BusinessClass();

        private void GetAllSellData()
        {
            DataTable dt = new DataTable();
            dt = Business.GetAllIDAndNameForStudent();
            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Name"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم المشتري";
            }


            DataTable dt2 = new DataTable();
            dt2 = Business.GetAllIDAndNameForBooks();
            dataGridView2.DataSource = dt2;
            if (dataGridView2.Columns.Contains("ID") && dataGridView2.Columns.Contains("Title"))
            {
                dataGridView2.Columns[0].HeaderText = "التسلسل";
                dataGridView2.Columns[1].HeaderText = "اسم الكتاب";
            }
        }

        private void GetSellData()
        {
            DataTable dt = new DataTable();
            dt = Business.GetIDAndNameForStudent(Name);
            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns.Contains("ID") && dataGridView1.Columns.Contains("Name"))
            {
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم المشتري";
            }


            DataTable dt2 = new DataTable();
            dt2 = Business.GetIDAndNameForBooks(Title);
            dataGridView2.DataSource = dt2;
            if (dataGridView2.Columns.Contains("ID") && dataGridView2.Columns.Contains("Title"))
            {
                dataGridView2.Columns[0].HeaderText = "التسلسل";
                dataGridView2.Columns[1].HeaderText = "اسم الكتاب";
            }
        }

        private void btnAddSells_Click(object sender, EventArgs e)
        {
            int BorrowID = Convert.ToInt16(txt_ID.Text);
            string Name = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            string Title = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            string Date1 = bunifuDatepicker1.Value.ToString();
            string Date2 = bunifuDatepicker2.Value.ToString();
            string Price = txt_Price.Text;


            if (BorrowID > 0 && Name != "" && Title != "" && Date1 != "" && Date2 != "" && Price != "")
            {
                if (ID == 0)
                {
                    if (Business.IsBookBorrowIDExist(BorrowID))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewBookBorrow(BorrowID, Name, Title, Date1, Date2, Price);
                        frmHome.RefreshBorrow();

                        FRM_DADD FRM = new FRM_DADD();
                        FRM.Show();
                        this.Close();
                    }
                }
                else
                {
                    Business.UpdateBookBorrow(BorrowID, Name, Title, Date1, Date2, Price);
                    frmHome.RefreshBorrow();

                    FRM_DEDIT frm = new FRM_DEDIT();
                    frm.ShowDialog();
                    this.Close();
                }
            }
            else
            {
                FRM_ERRORINSERT frm2 = new FRM_ERRORINSERT();
                frm2.ShowDialog();
            }
        }

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_Borrow_Load(object sender, EventArgs e)
        {
            if (StateDel == "Update" || StateDel == "Insert")
            {
                GetAllSellData();
            }
            else
            {
                GetSellData();
            }
        }

   
    }
}
