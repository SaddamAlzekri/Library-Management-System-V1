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
    public partial class FRM_ADDBOOKS : Form
    {
        FrmHome frmHome;
        public FRM_ADDBOOKS()
        {
            InitializeComponent();
        }

        public FRM_ADDBOOKS(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome; 
        }

        public string image = "";
        string imagePath = "";
        public string hide = "";
        public int ID;
        BusinessClass Business = new BusinessClass();
        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog OPF = new OpenFileDialog();
            OPF.Filter = "Image files (*.jpg;*.jpeg;*.png;*.gif;*.bmp) | *.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.Title = "Choose Cover to book";

            if (OPF.ShowDialog() == DialogResult.OK)
            {
                imagePath = OPF.FileName;
                pictureBox2.Image = Image.FromFile(imagePath);
            }
        }

        private void btnAddBooks_Click(object sender, EventArgs e)
        {
            OpenFileDialog OPFD = new OpenFileDialog();
            //int ID = Convert.ToInt16(bnmTxt_ID.Text);
            string Title = bnmTxt_Title.Text;
            string Author = bnmtxt_Author.Text;
            string Category = cb_Categories.Text;
            string price = bnmtxt_Price.Text;
            string Date = bunifuDatepicker2.Value.ToString();
            int Rate = bunifuRating2.Value;

            if (string.IsNullOrEmpty(imagePath))
                imagePath = image;

            if (Convert.ToInt16(bnmTxt_ID.Text) > 0 && Title != "" && Author != "" && Category != "" && price != "" && Date != "" && Rate > 0 && imagePath != "")
            {
                if(ID == 0)
                {
                    if (Business.IsBooksIDExist(Convert.ToInt16(bnmTxt_ID.Text)))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewBooks(Convert.ToInt16(bnmTxt_ID.Text), bnmTxt_Title.Text, bnmtxt_Author.Text, cb_Categories.Text,
                            bnmtxt_Price.Text, bunifuDatepicker2.Value.ToString(), bunifuRating2.Value, imagePath);
                        frmHome.RefreshBooks();

                        FRM_DADD FRM = new FRM_DADD();
                        FRM.Show();
                        this.Close();
                    }
                }else
                {
                    Business.UpdateBooks(Convert.ToInt16(bnmTxt_ID.Text), bnmTxt_Title.Text, bnmtxt_Author.Text, cb_Categories.Text,
                            bnmtxt_Price.Text, bunifuDatepicker2.Value.ToString(), bunifuRating2.Value, image);
                    frmHome.RefreshBooks();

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

        private void FRM_ADDBOOKS_Activated(object sender, EventArgs e)
        {
            try
            {
                cb_Categories.Items.Clear();
                DataTable dt = new DataTable();
                dt = Business.GetAllBooksCategory();

                object[] obj = new object[dt.Rows.Count];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    obj[i] = dt.Rows[i]["CategoryName"];
                    cb_Categories.Items.Add(obj[i]);
                }

            }
            catch { }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

       public void RefreshCategoriesForCombobox()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = Business.GetAllBooksCategory();

                object[] obj = new object[dt.Rows.Count];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    obj[i] = dt.Rows[i]["CategoryName"];
                    cb_Categories.Items.Add(obj[i]);
                }

            }
            catch { }
        }

        private void FRM_ADDBOOKS_Load(object sender, EventArgs e)
        {
            RefreshCategoriesForCombobox();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FRM_ADDCAT frm = new FRM_ADDCAT(this, "FromAddBooks");
            frm.Show();

        }

    }
}
