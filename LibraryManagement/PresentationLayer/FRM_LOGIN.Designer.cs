namespace LibraryManagement.PresentationLayer
{
    partial class FRM_LOGIN
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_LOGIN));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddBooks = new Bunifu.Framework.UI.BunifuThinButton2();
            this.label3 = new System.Windows.Forms.Label();
            this.Txt_UserName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label9 = new System.Windows.Forms.Label();
            this.Txt_PassWord = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BnfImgBtnClose = new Bunifu.Framework.UI.BunifuImageButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BnfImgBtnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnAddBooks);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Txt_UserName);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.Txt_PassWord);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(288, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(357, 496);
            this.panel1.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Papyrus", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(31, 452);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(303, 30);
            this.label4.TabIndex = 32;
            this.label4.Text = "By Saddam Alzekri Programmer";
            // 
            // btnAddBooks
            // 
            this.btnAddBooks.ActiveBorderThickness = 1;
            this.btnAddBooks.ActiveCornerRadius = 20;
            this.btnAddBooks.ActiveFillColor = System.Drawing.Color.Teal;
            this.btnAddBooks.ActiveForecolor = System.Drawing.Color.White;
            this.btnAddBooks.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddBooks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddBooks.BackColor = System.Drawing.Color.White;
            this.btnAddBooks.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBooks.BackgroundImage")));
            this.btnAddBooks.ButtonText = "اضافة";
            this.btnAddBooks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddBooks.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBooks.ForeColor = System.Drawing.Color.Black;
            this.btnAddBooks.IdleBorderThickness = 1;
            this.btnAddBooks.IdleCornerRadius = 20;
            this.btnAddBooks.IdleFillColor = System.Drawing.Color.White;
            this.btnAddBooks.IdleForecolor = System.Drawing.Color.Black;
            this.btnAddBooks.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddBooks.Location = new System.Drawing.Point(12, 390);
            this.btnAddBooks.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAddBooks.Name = "btnAddBooks";
            this.btnAddBooks.Size = new System.Drawing.Size(336, 44);
            this.btnAddBooks.TabIndex = 31;
            this.btnAddBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddBooks.Click += new System.EventHandler(this.btnAddBooks_Click);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("LBC", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(60, 52);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(245, 41);
            this.label3.TabIndex = 30;
            this.label3.Text = "نظام ادارة مكتبة";
            // 
            // Txt_UserName
            // 
            this.Txt_UserName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Txt_UserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txt_UserName.Font = new System.Drawing.Font("LBC", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_UserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txt_UserName.HintForeColor = System.Drawing.Color.Empty;
            this.Txt_UserName.HintText = "";
            this.Txt_UserName.isPassword = true;
            this.Txt_UserName.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txt_UserName.LineIdleColor = System.Drawing.Color.Gray;
            this.Txt_UserName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txt_UserName.LineThickness = 5;
            this.Txt_UserName.Location = new System.Drawing.Point(5, 180);
            this.Txt_UserName.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_UserName.Name = "Txt_UserName";
            this.Txt_UserName.Size = new System.Drawing.Size(343, 41);
            this.Txt_UserName.TabIndex = 1;
            this.Txt_UserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("LBC", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(219, 145);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 25);
            this.label9.TabIndex = 27;
            this.label9.Text = "اسم المستخدم";
            // 
            // Txt_PassWord
            // 
            this.Txt_PassWord.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Txt_PassWord.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txt_PassWord.Font = new System.Drawing.Font("LBC", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_PassWord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txt_PassWord.HintForeColor = System.Drawing.Color.Empty;
            this.Txt_PassWord.HintText = "";
            this.Txt_PassWord.isPassword = true;
            this.Txt_PassWord.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txt_PassWord.LineIdleColor = System.Drawing.Color.Gray;
            this.Txt_PassWord.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txt_PassWord.LineThickness = 5;
            this.Txt_PassWord.Location = new System.Drawing.Point(7, 268);
            this.Txt_PassWord.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_PassWord.Name = "Txt_PassWord";
            this.Txt_PassWord.Size = new System.Drawing.Size(343, 41);
            this.Txt_PassWord.TabIndex = 0;
            this.Txt_PassWord.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("LBC", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(247, 225);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(105, 25);
            this.label12.TabIndex = 25;
            this.label12.Text = "كلمة المرور";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.panel2.Controls.Add(this.BnfImgBtnClose);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(291, 496);
            this.panel2.TabIndex = 1;
            // 
            // BnfImgBtnClose
            // 
            this.BnfImgBtnClose.BackColor = System.Drawing.Color.Transparent;
            this.BnfImgBtnClose.Image = global::LibraryManagement.Properties.Resources.Close;
            this.BnfImgBtnClose.ImageActive = null;
            this.BnfImgBtnClose.Location = new System.Drawing.Point(2, 2);
            this.BnfImgBtnClose.Margin = new System.Windows.Forms.Padding(2);
            this.BnfImgBtnClose.Name = "BnfImgBtnClose";
            this.BnfImgBtnClose.Size = new System.Drawing.Size(39, 29);
            this.BnfImgBtnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.BnfImgBtnClose.TabIndex = 30;
            this.BnfImgBtnClose.TabStop = false;
            this.BnfImgBtnClose.Zoom = 10;
            this.BnfImgBtnClose.Click += new System.EventHandler(this.BnfImgBtnClose_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("LBC", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(73, 371);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 51);
            this.label2.TabIndex = 29;
            this.label2.Text = "LIBMS";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(4, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 25);
            this.label1.TabIndex = 29;
            this.label1.Text = "Library Management System";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LibraryManagement.Properties.Resources.Bookmark_Book;
            this.pictureBox1.Location = new System.Drawing.Point(24, 119);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(239, 217);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // FRM_LOGIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(645, 496);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("LBC", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "FRM_LOGIN";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_LOGIN";
            this.Load += new System.EventHandler(this.FRM_LOGIN_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BnfImgBtnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        public Bunifu.Framework.UI.BunifuMaterialTextbox Txt_UserName;
        private System.Windows.Forms.Label label9;
        public Bunifu.Framework.UI.BunifuMaterialTextbox Txt_PassWord;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public Bunifu.Framework.UI.BunifuThinButton2 btnAddBooks;
        private System.Windows.Forms.Label label4;
        private Bunifu.Framework.UI.BunifuImageButton BnfImgBtnClose;
    }
}