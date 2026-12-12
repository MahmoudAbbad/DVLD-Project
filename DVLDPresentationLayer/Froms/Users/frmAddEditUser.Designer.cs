namespace DVLDPresentationLayer.Froms.Users
{
    partial class frmAddEditUser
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditUser));
            lblTitle = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button1 = new Button();
            btnNext = new Button();
            cntrlShowPersonInfoWithFilter1 = new DVLDPresentationLayer.Froms.Person.Controls.cntrlShowPersonInfoWithFilter();
            tabPage2 = new TabPage();
            cbIsActive = new CheckBox();
            tbConfirmPassword = new TextBox();
            tbPassword = new TextBox();
            tbUserName = new TextBox();
            lblUserID = new Label();
            pictureBox4 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            btnPrevious = new Button();
            btnClose = new Button();
            btnSave = new Button();
            errorProvider1 = new ErrorProvider(components);
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(390, 73);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New User";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ImeMode = ImeMode.NoControl;
            tabControl1.Location = new Point(35, 162);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(902, 600);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(btnNext);
            tabPage1.Controls.Add(cntrlShowPersonInfoWithFilter1);
            tabPage1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(894, 572);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Personal Info";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Enabled = false;
            button1.Font = new Font("Segoe UI", 11F);
            button1.ForeColor = SystemColors.ControlText;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(26, 6);
            button1.Name = "button1";
            button1.Size = new Size(43, 48);
            button1.TabIndex = 16;
            button1.UseVisualStyleBackColor = false;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.Font = new Font("Segoe UI", 11F);
            btnNext.ForeColor = SystemColors.ControlText;
            btnNext.Image = (Image)resources.GetObject("btnNext.Image");
            btnNext.ImageAlign = ContentAlignment.MiddleLeft;
            btnNext.Location = new Point(75, 6);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(44, 48);
            btnNext.TabIndex = 11;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // cntrlShowPersonInfoWithFilter1
            // 
            cntrlShowPersonInfoWithFilter1.Location = new Point(8, 56);
            cntrlShowPersonInfoWithFilter1.Name = "cntrlShowPersonInfoWithFilter1";
            cntrlShowPersonInfoWithFilter1.Size = new Size(886, 510);
            cntrlShowPersonInfoWithFilter1.TabIndex = 0;
            cntrlShowPersonInfoWithFilter1.OnPersonSelected += cntrlShowPersonInfoWithFilter1_OnPersonSelected;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(cbIsActive);
            tabPage2.Controls.Add(tbConfirmPassword);
            tabPage2.Controls.Add(tbPassword);
            tabPage2.Controls.Add(tbUserName);
            tabPage2.Controls.Add(lblUserID);
            tabPage2.Controls.Add(pictureBox4);
            tabPage2.Controls.Add(pictureBox1);
            tabPage2.Controls.Add(pictureBox3);
            tabPage2.Controls.Add(pictureBox2);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(btnPrevious);
            tabPage2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(894, 572);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Login Info";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // cbIsActive
            // 
            cbIsActive.AutoSize = true;
            cbIsActive.Location = new Point(267, 313);
            cbIsActive.Name = "cbIsActive";
            cbIsActive.Size = new Size(86, 25);
            cbIsActive.TabIndex = 29;
            cbIsActive.Text = "Is Active";
            cbIsActive.UseVisualStyleBackColor = true;
            // 
            // tbConfirmPassword
            // 
            tbConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            tbConfirmPassword.Location = new Point(267, 263);
            tbConfirmPassword.Name = "tbConfirmPassword";
            tbConfirmPassword.Size = new Size(166, 29);
            tbConfirmPassword.TabIndex = 28;
            tbConfirmPassword.Validated += tbConfirmPassword_Validated;
            // 
            // tbPassword
            // 
            tbPassword.BorderStyle = BorderStyle.FixedSingle;
            tbPassword.Location = new Point(267, 219);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(166, 29);
            tbPassword.TabIndex = 27;
            tbPassword.Validated += tbPassword_Validated;
            // 
            // tbUserName
            // 
            tbUserName.BorderStyle = BorderStyle.FixedSingle;
            tbUserName.Location = new Point(267, 169);
            tbUserName.Name = "tbUserName";
            tbUserName.Size = new Size(166, 29);
            tbUserName.TabIndex = 26;
            tbUserName.Validated += tbUserName_Validated;
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserID.Location = new Point(277, 120);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(43, 21);
            lblUserID.TabIndex = 25;
            lblUserID.Text = "[???]";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(231, 218);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(30, 35);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 24;
            pictureBox4.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(231, 267);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(231, 120);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 22;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(231, 169);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 31);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(45, 267);
            label4.Name = "label4";
            label4.Size = new Size(180, 25);
            label4.TabIndex = 20;
            label4.Text = "Confirm Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(123, 218);
            label3.Name = "label3";
            label3.Size = new Size(102, 25);
            label3.TabIndex = 19;
            label3.Text = "Password:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(116, 169);
            label2.Name = "label2";
            label2.Size = new Size(109, 25);
            label2.TabIndex = 18;
            label2.Text = "UserName:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(148, 120);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 17;
            label1.Text = "UserID:";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.Enabled = false;
            button2.Font = new Font("Segoe UI", 11F);
            button2.ForeColor = SystemColors.ControlText;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(79, 6);
            button2.Name = "button2";
            button2.Size = new Size(44, 48);
            button2.TabIndex = 16;
            button2.UseVisualStyleBackColor = false;
            // 
            // btnPrevious
            // 
            btnPrevious.BackColor = Color.Transparent;
            btnPrevious.Font = new Font("Segoe UI", 11F);
            btnPrevious.ForeColor = SystemColors.ControlText;
            btnPrevious.Image = (Image)resources.GetObject("btnPrevious.Image");
            btnPrevious.ImageAlign = ContentAlignment.MiddleLeft;
            btnPrevious.Location = new Point(30, 6);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(43, 48);
            btnPrevious.TabIndex = 15;
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11F);
            btnClose.ForeColor = SystemColors.ControlText;
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(604, 792);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(144, 48);
            btnClose.TabIndex = 13;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += button1_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.ForeColor = SystemColors.ControlText;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(754, 792);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(144, 48);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddEditUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(971, 851);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(tabControl1);
            Controls.Add(lblTitle);
            Name = "frmAddEditUser";
            ShowIcon = false;
            Text = "frmAddEditUser";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Person.Controls.cntrlShowPersonInfoWithFilter cntrlShowPersonInfoWithFilter1;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnClose;
        private Button btnSave;
        private Button button1;
        private Button button2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox tbPassword;
        private TextBox tbUserName;
        private Label lblUserID;
        private PictureBox pictureBox4;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private TextBox tbConfirmPassword;
        private CheckBox cbIsActive;
        private ErrorProvider errorProvider1;
    }
}