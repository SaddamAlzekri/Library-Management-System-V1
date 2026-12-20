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
    public partial class FRM_ADDUSER : Form
    {
        FrmHome frmHome;

        public FRM_ADDUSER()
        {
            InitializeComponent();
        }

        public FRM_ADDUSER(FrmHome frmHome)
        {
            InitializeComponent();
            this.frmHome = frmHome;
        }
        public int ID = 0;
        public string StateDel = "";
        public int Permission = 0;
        public string StateUser = "";

        BusinessClass Business = new BusinessClass();
        private int ReadPermission()
        {
            Permission = 0;
            if(rdio_Manager.Checked == true)
            {
                Permission = -1;
                return Permission;
            }else
            {
                if (chb_Book.Checked == true)
                {
                    Permission += 1;
                }
                if (chb_Students.Checked == true)
                {
                    Permission += 2;
                }
                if (chb_Sell.Checked == true)
                {
                    Permission += 4;
                }
                if (chb_Borrow.Checked == true)
                {
                    Permission += 8;
                }
                if (chb_Users.Checked == true)
                {
                    Permission += 16;
                }
                if (chb_Categories.Checked == true)
                {
                    Permission += 32;
                }
            }
           
            return Permission;
        }

        private void SetPermission()
        {
            if ((Permission & 1) == 1)
            {
                chb_Book.Checked = true;
            }

            if ((Permission & 2) == 2)
            {
                chb_Students.Checked = true;
            }

            if ((Permission & 4) == 4)
            {
                chb_Sell.Checked = true;
            }

            if ((Permission & 8) == 8)
            {
                chb_Borrow.Checked = true;
            }

            if ((Permission & 16) == 16)
            {
                chb_Users.Checked = true;
            }

            if ((Permission & 32) == 32)
            {
                chb_Categories.Checked = true;
            }
        }


        private void BnfImgBtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_ADDUSER_Load(object sender, EventArgs e)
        {
            lbl_Timer.Text = DateTime.Now.ToString();
            rdio_Manager.Checked = true;
            groupBox1.Visible = false;
            if (StateUser == "مستخدم")
            {
                rdio_User.Checked = true;
                SetPermission();
            }
            else
            {
                rdio_Manager.Checked = true;

                
            }
        }

        private void rdio_User_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = rdio_User.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

            string UserID = Txt_UserId.Text;
            string FullName = Txt_FullName.Text;
            string UserName = Txt_UserName.Text;
            string PassWord = Txt_PassWord.Text;
            string TypeOfUser = "";

            if (rdio_User.Checked == true)
            {
                TypeOfUser = "مستخدم";
            }

            if (rdio_Manager.Checked == true)
            {
                TypeOfUser = "مدير";
            }
            int Permission = ReadPermission();

            if (UserID != "" && FullName != "" && UserName != "" && PassWord != "" && TypeOfUser != "")
            {
                if (ID == 0)
                {
                    if (Business.IsUserIDExist(Convert.ToInt16(UserID)))
                    {
                        FRM_IDMESSAGE frm = new FRM_IDMESSAGE();
                        frm.ShowDialog();
                    }
                    else
                    {
                        Business.AddNewUser(Convert.ToInt16(UserID), FullName, UserName, PassWord, TypeOfUser, Permission);
                        frmHome.RefreshUsers();

                        FRM_DADD frm = new FRM_DADD();
                        frm.ShowDialog();
                        this.Close();
                    }
                }
                else
                {
                    Business.UpdateUser(Convert.ToInt16(UserID), FullName, UserName, PassWord, TypeOfUser, Permission);
                    frmHome.RefreshUsers();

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

        private void rdio_Manager_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
