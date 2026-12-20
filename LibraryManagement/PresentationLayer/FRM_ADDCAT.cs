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
    public partial class FRM_ADDCAT : Form
    {
        FrmHome frmHome;
        FRM_ADDBOOKS frmAddBooks;
        string fromAddBooks = "";

        public FRM_ADDCAT()
        {
            InitializeComponent();
        }

        public FRM_ADDCAT(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }

        public FRM_ADDCAT(FRM_ADDBOOKS frmAddBooks, string fromAddBooks)
        {
            InitializeComponent();
            this.frmAddBooks = frmAddBooks;
            this.fromAddBooks = fromAddBooks;
        }
        public int ID;
       
        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            BusinessClass Business = new BusinessClass();
           
            if (bmtxtCategoryName.Text != "")
            {
                if(ID == 0)
                {
                    if (Business.isIDFound(Convert.ToInt16(bmtxtCategoryId.Text)))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewContact(Convert.ToInt16(bmtxtCategoryId.Text), bmtxtCategoryName.Text);
                        bmtxtCategoryName.Text = "";
                        if (fromAddBooks != "FromAddBooks")
                            frmHome.RefreshCateGory();
                        else
                            frmAddBooks.RefreshCategoriesForCombobox();
                        FRM_DADD frm = new FRM_DADD();
                        frm.ShowDialog();
                        this.Close();
                    }     
                }
                else
                {
                    Business.UpdateContact(ID, bmtxtCategoryName.Text);
                    frmHome.RefreshCateGory();

                    FRM_DEDIT frm = new FRM_DEDIT();
                    frm.ShowDialog();
                    this.Close();
                }                 
            }
            else{
                FRM_ERRORINSERT frm2 = new FRM_ERRORINSERT();
                frm2.ShowDialog();
            }
            }

        private void FRM_ADDCAT_Load(object sender, EventArgs e)
        {
            //FRM_ADDBOOKS frm = new FRM_ADDBOOKS();
            //frm.hide = "Hide";
        }
        }
    }

