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
    public partial class FRM_MAKESELL : Form
    {
        FrmHome frmHome;
        public FRM_MAKESELL()
        {
            InitializeComponent();
        }

        public FRM_MAKESELL(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }

        public int ID;
        public string Name = "";
        public string Title = "";
        public string StateDel = "";
        BusinessClass Business = new BusinessClass();

        private void RefreshBooks()
        {
            DataTable dt2 = new DataTable();
            dt2 = Business.GetAllIDAndNameForBooks();
            dataGridView3.DataSource = dt2;
            if (dataGridView3.Columns.Contains("ID") && dataGridView3.Columns.Contains("Title"))
            {
                dataGridView3.Columns[0].HeaderText = "التسلسل";
                dataGridView3.Columns[1].HeaderText = "اسم الكتاب";
            }
        }

        private void RefreshStudents()
        {
            DataTable dt = new DataTable();
            dt = Business.GetAllIDAndNameForStudent();
            dataGridView4.DataSource = dt;

            if (dataGridView4.Columns.Contains("ID") && dataGridView4.Columns.Contains("Name"))
            {
                dataGridView4.Columns[0].HeaderText = "التسلسل";
                dataGridView4.Columns[1].HeaderText = "اسم المشتري";
            }
        }

        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_MAKESELL_Activated(object sender, EventArgs e)
        {

        }

        private void btnAddBooks_Click(object sender, EventArgs e)
        {
            int SellID = Convert.ToInt16(txt_ID.Text);
            string StudentName = dataGridView3.CurrentRow.Cells[1].Value.ToString();
            string BooksTitle = dataGridView4.CurrentRow.Cells[1].Value.ToString();
            string price = txt_Price.Text;
            string Date = bunifuDatepicker2.Value.ToString();


            if (SellID > 0 && StudentName != "" && BooksTitle != ""&& price != "" && Date != "")
            {
                if (ID == 0)
                {
                    if (Business.IsBookSellIDExist(SellID))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewSell(SellID, StudentName, BooksTitle, price, Date);
                        frmHome.RefreshBookSell();

                        FRM_DADD FRM = new FRM_DADD();
                        FRM.Show();
                        this.Close();
                    }
                }
                else
                {
                    Business.UpdateBookSell(SellID, StudentName, BooksTitle, price, Date);
                    frmHome.RefreshBookSell();

                    FRM_DEDIT frm = new FRM_DEDIT();
                    frm.ShowDialog();
                    this.Close();
                }
            }else
            {
                FRM_ERRORINSERT frm2 = new FRM_ERRORINSERT();
                frm2.ShowDialog();
            }
        }

        private void bunifuMaterialTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new System.Data.DataTable();
            dt = Business.SearchBooker(bunifuMaterialTextbox1.Text);

            dataGridView4.DataSource = dt;
        }

        private void bunifuMaterialTextbox2_OnValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new System.Data.DataTable();
            dt = Business.SearchSeller(bunifuMaterialTextbox2.Text);

            dataGridView3.DataSource = dt;
        }

        private void FRM_MAKESELL_Load(object sender, EventArgs e)
        {
            RefreshBooks();
            RefreshStudents();
        }

    }
}
