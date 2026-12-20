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
    public partial class FRM_ADDSTUDENTS : Form
    {
        FrmHome frmHome;
        public FRM_ADDSTUDENTS()
        {
            InitializeComponent();
        }

        public FRM_ADDSTUDENTS(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }

        public string image = "";
        string imagePath = "";
        public int ID;
        BusinessClass Business = new BusinessClass();
        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddStudents_Click(object sender, EventArgs e)
        {
            int StudentID   = Convert.ToInt16(bnmTxt_ID.Text);
            string Name = bnmTxt_Name.Text;
            string Location = bnmtxt_Location.Text;
            string Phone = bnmtxt_Phone.Text;
            string Email = bnmtxt_Email.Text;
            string School = bnmtxt_School.Text;
            string Dept = bnmtxt_Dept.Text;

            if (string.IsNullOrEmpty(imagePath))
                imagePath = image;

            if (StudentID > 0 && Name != "" && Location != "" && Phone != "" && Email != "" && School != "" && Dept != "" && imagePath != "")
            {
                if (ID == 0)
                {
                    if (Business.IsStudentIDExist(StudentID))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewStudents(StudentID, Name, Location, Phone, Email, School, Dept, imagePath);
                        frmHome.RefreshStudents();
                        FRM_DADD FRM = new FRM_DADD();
                        FRM.Show();
                        this.Close();
                    }
                }
                else
                {
                    Business.UpdateStudents(StudentID, Name, Location, Phone, Email, School, Dept, imagePath);
                    frmHome.RefreshStudents();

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

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog OPF = new OpenFileDialog();
            OPF.Filter = "Image files (*.jpg;*.jpeg;*.png;*.gif;*.bmp) | *.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.Title = "Choose Cover to student";

            if (OPF.ShowDialog() == DialogResult.OK)
            {
                imagePath = OPF.FileName;
                Cover.Image = Image.FromFile(imagePath);
            }
        }

        private void FRM_ADDSTUDENTS_Load(object sender, EventArgs e)
        {
        }

    }
}
