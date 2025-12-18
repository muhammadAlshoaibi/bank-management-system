namespace Bank_Management_System.PL
{
    partial class frm_add_update_user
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
            this.llblSetImage = new System.Windows.Forms.LinkLabel();
            this.gbPermissionsList = new System.Windows.Forms.GroupBox();
            this.cbLoginRegister = new System.Windows.Forms.CheckBox();
            this.cbTransactions = new System.Windows.Forms.CheckBox();
            this.cbDeleteClient = new System.Windows.Forms.CheckBox();
            this.cbUpdateClient = new System.Windows.Forms.CheckBox();
            this.cbAddClient = new System.Windows.Forms.CheckBox();
            this.cbFindClient = new System.Windows.Forms.CheckBox();
            this.cbShowClient = new System.Windows.Forms.CheckBox();
            this.cbManageUsers = new System.Windows.Forms.CheckBox();
            this.cbDashBord = new System.Windows.Forms.CheckBox();
            this.cbAllPermissions = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblpermissionNumber = new System.Windows.Forms.Label();
            this.labpermission = new System.Windows.Forms.Label();
            this.labfname = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labuname = new System.Windows.Forms.Label();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.tbFullName = new System.Windows.Forms.TextBox();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.tbUserName = new System.Windows.Forms.TextBox();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.labtitle = new System.Windows.Forms.Label();
            this.llblRemoveImage = new System.Windows.Forms.LinkLabel();
            this.ofd_userimage = new System.Windows.Forms.OpenFileDialog();
            this.btnclose = new System.Windows.Forms.Button();
            this.gbPermissionsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            this.SuspendLayout();
            // 
            // llblSetImage
            // 
            this.llblSetImage.AutoSize = true;
            this.llblSetImage.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblSetImage.LinkColor = System.Drawing.Color.DodgerBlue;
            this.llblSetImage.Location = new System.Drawing.Point(746, 339);
            this.llblSetImage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.llblSetImage.Name = "llblSetImage";
            this.llblSetImage.Size = new System.Drawing.Size(77, 18);
            this.llblSetImage.TabIndex = 110;
            this.llblSetImage.TabStop = true;
            this.llblSetImage.Text = "Set Image";
            this.llblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblSetImage_LinkClicked);
            // 
            // gbPermissionsList
            // 
            this.gbPermissionsList.BackColor = System.Drawing.Color.Teal;
            this.gbPermissionsList.Controls.Add(this.cbLoginRegister);
            this.gbPermissionsList.Controls.Add(this.cbTransactions);
            this.gbPermissionsList.Controls.Add(this.cbDeleteClient);
            this.gbPermissionsList.Controls.Add(this.cbUpdateClient);
            this.gbPermissionsList.Controls.Add(this.cbAddClient);
            this.gbPermissionsList.Controls.Add(this.cbFindClient);
            this.gbPermissionsList.Controls.Add(this.cbShowClient);
            this.gbPermissionsList.Controls.Add(this.cbManageUsers);
            this.gbPermissionsList.Controls.Add(this.cbDashBord);
            this.gbPermissionsList.Controls.Add(this.cbAllPermissions);
            this.gbPermissionsList.ForeColor = System.Drawing.Color.White;
            this.gbPermissionsList.Location = new System.Drawing.Point(476, 111);
            this.gbPermissionsList.Margin = new System.Windows.Forms.Padding(4);
            this.gbPermissionsList.Name = "gbPermissionsList";
            this.gbPermissionsList.Padding = new System.Windows.Forms.Padding(4);
            this.gbPermissionsList.Size = new System.Drawing.Size(198, 390);
            this.gbPermissionsList.TabIndex = 109;
            this.gbPermissionsList.TabStop = false;
            // 
            // cbLoginRegister
            // 
            this.cbLoginRegister.AutoSize = true;
            this.cbLoginRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbLoginRegister.ForeColor = System.Drawing.Color.White;
            this.cbLoginRegister.Location = new System.Drawing.Point(23, 347);
            this.cbLoginRegister.Margin = new System.Windows.Forms.Padding(4);
            this.cbLoginRegister.Name = "cbLoginRegister";
            this.cbLoginRegister.Size = new System.Drawing.Size(116, 21);
            this.cbLoginRegister.TabIndex = 9;
            this.cbLoginRegister.Tag = "256";
            this.cbLoginRegister.Text = "Login Register";
            this.cbLoginRegister.UseVisualStyleBackColor = true;
            this.cbLoginRegister.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbTransactions
            // 
            this.cbTransactions.AutoSize = true;
            this.cbTransactions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbTransactions.ForeColor = System.Drawing.Color.White;
            this.cbTransactions.Location = new System.Drawing.Point(23, 314);
            this.cbTransactions.Margin = new System.Windows.Forms.Padding(4);
            this.cbTransactions.Name = "cbTransactions";
            this.cbTransactions.Size = new System.Drawing.Size(107, 21);
            this.cbTransactions.TabIndex = 8;
            this.cbTransactions.Tag = "128";
            this.cbTransactions.Text = "Transactions";
            this.cbTransactions.UseVisualStyleBackColor = true;
            this.cbTransactions.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbDeleteClient
            // 
            this.cbDeleteClient.AutoSize = true;
            this.cbDeleteClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbDeleteClient.ForeColor = System.Drawing.Color.White;
            this.cbDeleteClient.Location = new System.Drawing.Point(23, 281);
            this.cbDeleteClient.Margin = new System.Windows.Forms.Padding(4);
            this.cbDeleteClient.Name = "cbDeleteClient";
            this.cbDeleteClient.Size = new System.Drawing.Size(105, 21);
            this.cbDeleteClient.TabIndex = 7;
            this.cbDeleteClient.Tag = "64";
            this.cbDeleteClient.Text = "Delete Client";
            this.cbDeleteClient.UseVisualStyleBackColor = true;
            this.cbDeleteClient.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbUpdateClient
            // 
            this.cbUpdateClient.AutoSize = true;
            this.cbUpdateClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbUpdateClient.ForeColor = System.Drawing.Color.White;
            this.cbUpdateClient.Location = new System.Drawing.Point(23, 247);
            this.cbUpdateClient.Margin = new System.Windows.Forms.Padding(4);
            this.cbUpdateClient.Name = "cbUpdateClient";
            this.cbUpdateClient.Size = new System.Drawing.Size(111, 21);
            this.cbUpdateClient.TabIndex = 6;
            this.cbUpdateClient.Tag = "32";
            this.cbUpdateClient.Text = "Update Client";
            this.cbUpdateClient.UseVisualStyleBackColor = true;
            this.cbUpdateClient.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbAddClient
            // 
            this.cbAddClient.AutoSize = true;
            this.cbAddClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbAddClient.ForeColor = System.Drawing.Color.White;
            this.cbAddClient.Location = new System.Drawing.Point(23, 214);
            this.cbAddClient.Margin = new System.Windows.Forms.Padding(4);
            this.cbAddClient.Name = "cbAddClient";
            this.cbAddClient.Size = new System.Drawing.Size(91, 21);
            this.cbAddClient.TabIndex = 5;
            this.cbAddClient.Tag = "16";
            this.cbAddClient.Text = "Add Client";
            this.cbAddClient.UseVisualStyleBackColor = true;
            this.cbAddClient.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbFindClient
            // 
            this.cbFindClient.AutoSize = true;
            this.cbFindClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbFindClient.ForeColor = System.Drawing.Color.White;
            this.cbFindClient.Location = new System.Drawing.Point(23, 181);
            this.cbFindClient.Margin = new System.Windows.Forms.Padding(4);
            this.cbFindClient.Name = "cbFindClient";
            this.cbFindClient.Size = new System.Drawing.Size(92, 21);
            this.cbFindClient.TabIndex = 4;
            this.cbFindClient.Tag = "8";
            this.cbFindClient.Text = "Find Client";
            this.cbFindClient.UseVisualStyleBackColor = true;
            this.cbFindClient.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbShowClient
            // 
            this.cbShowClient.AutoSize = true;
            this.cbShowClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbShowClient.ForeColor = System.Drawing.Color.White;
            this.cbShowClient.Location = new System.Drawing.Point(23, 148);
            this.cbShowClient.Margin = new System.Windows.Forms.Padding(4);
            this.cbShowClient.Name = "cbShowClient";
            this.cbShowClient.Size = new System.Drawing.Size(101, 21);
            this.cbShowClient.TabIndex = 3;
            this.cbShowClient.Tag = "4";
            this.cbShowClient.Text = "Show Client";
            this.cbShowClient.UseVisualStyleBackColor = true;
            this.cbShowClient.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbManageUsers
            // 
            this.cbManageUsers.AutoSize = true;
            this.cbManageUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbManageUsers.ForeColor = System.Drawing.Color.White;
            this.cbManageUsers.Location = new System.Drawing.Point(23, 114);
            this.cbManageUsers.Margin = new System.Windows.Forms.Padding(4);
            this.cbManageUsers.Name = "cbManageUsers";
            this.cbManageUsers.Size = new System.Drawing.Size(114, 21);
            this.cbManageUsers.TabIndex = 2;
            this.cbManageUsers.Tag = "2";
            this.cbManageUsers.Text = "Manage Users";
            this.cbManageUsers.UseVisualStyleBackColor = true;
            this.cbManageUsers.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbDashBord
            // 
            this.cbDashBord.AutoSize = true;
            this.cbDashBord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbDashBord.ForeColor = System.Drawing.Color.White;
            this.cbDashBord.Location = new System.Drawing.Point(23, 81);
            this.cbDashBord.Margin = new System.Windows.Forms.Padding(4);
            this.cbDashBord.Name = "cbDashBord";
            this.cbDashBord.Size = new System.Drawing.Size(94, 21);
            this.cbDashBord.TabIndex = 1;
            this.cbDashBord.Tag = "1";
            this.cbDashBord.Text = "Dash Bord";
            this.cbDashBord.UseVisualStyleBackColor = true;
            this.cbDashBord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cbDashBord_MouseDown);
            // 
            // cbAllPermissions
            // 
            this.cbAllPermissions.AutoSize = true;
            this.cbAllPermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbAllPermissions.ForeColor = System.Drawing.Color.White;
            this.cbAllPermissions.Location = new System.Drawing.Point(23, 23);
            this.cbAllPermissions.Margin = new System.Windows.Forms.Padding(4);
            this.cbAllPermissions.Name = "cbAllPermissions";
            this.cbAllPermissions.Size = new System.Drawing.Size(116, 21);
            this.cbAllPermissions.TabIndex = 0;
            this.cbAllPermissions.Tag = "-1";
            this.cbAllPermissions.Text = "All Permissions";
            this.cbAllPermissions.UseVisualStyleBackColor = true;
            this.cbAllPermissions.CheckedChanged += new System.EventHandler(this.cbAllPermissions_CheckedChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Teal;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(271, 504);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(117, 69);
            this.btnAdd.TabIndex = 108;
            this.btnAdd.TabStop = false;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Teal;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(88, 504);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(117, 69);
            this.btnClear.TabIndex = 107;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // lblpermissionNumber
            // 
            this.lblpermissionNumber.AutoSize = true;
            this.lblpermissionNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblpermissionNumber.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpermissionNumber.ForeColor = System.Drawing.Color.Teal;
            this.lblpermissionNumber.Location = new System.Drawing.Point(624, 88);
            this.lblpermissionNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblpermissionNumber.Name = "lblpermissionNumber";
            this.lblpermissionNumber.Size = new System.Drawing.Size(19, 21);
            this.lblpermissionNumber.TabIndex = 102;
            this.lblpermissionNumber.Tag = "1";
            this.lblpermissionNumber.Text = "0";
            // 
            // labpermission
            // 
            this.labpermission.AutoSize = true;
            this.labpermission.BackColor = System.Drawing.Color.Transparent;
            this.labpermission.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labpermission.ForeColor = System.Drawing.Color.Teal;
            this.labpermission.Location = new System.Drawing.Point(472, 88);
            this.labpermission.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labpermission.Name = "labpermission";
            this.labpermission.Size = new System.Drawing.Size(161, 21);
            this.labpermission.TabIndex = 101;
            this.labpermission.Tag = "1";
            this.labpermission.Text = "Permissions Number";
            // 
            // labfname
            // 
            this.labfname.AutoSize = true;
            this.labfname.BackColor = System.Drawing.Color.Transparent;
            this.labfname.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labfname.ForeColor = System.Drawing.Color.Teal;
            this.labfname.Location = new System.Drawing.Point(55, 369);
            this.labfname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labfname.Name = "labfname";
            this.labfname.Size = new System.Drawing.Size(99, 24);
            this.labfname.TabIndex = 96;
            this.labfname.Tag = "1";
            this.labfname.Text = "Full Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(60, 296);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 24);
            this.label2.TabIndex = 93;
            this.label2.Tag = "1";
            this.label2.Text = "Password";
            // 
            // labuname
            // 
            this.labuname.AutoSize = true;
            this.labuname.BackColor = System.Drawing.Color.Transparent;
            this.labuname.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labuname.ForeColor = System.Drawing.Color.Teal;
            this.labuname.Location = new System.Drawing.Point(52, 225);
            this.labuname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labuname.Name = "labuname";
            this.labuname.Size = new System.Drawing.Size(108, 24);
            this.labuname.TabIndex = 92;
            this.labuname.Tag = "1";
            this.labuname.Text = "User Name";
            // 
            // pbImage
            // 
            this.pbImage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbImage.Location = new System.Drawing.Point(750, 88);
            this.pbImage.Margin = new System.Windows.Forms.Padding(4);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(233, 246);
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImage.TabIndex = 91;
            this.pbImage.TabStop = false;
            // 
            // tbFullName
            // 
            this.tbFullName.BackColor = System.Drawing.Color.White;
            this.tbFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbFullName.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbFullName.ForeColor = System.Drawing.Color.Teal;
            this.tbFullName.Location = new System.Drawing.Point(164, 364);
            this.tbFullName.Margin = new System.Windows.Forms.Padding(4);
            this.tbFullName.Name = "tbFullName";
            this.tbFullName.Size = new System.Drawing.Size(203, 34);
            this.tbFullName.TabIndex = 87;
            // 
            // tbPassword
            // 
            this.tbPassword.BackColor = System.Drawing.Color.White;
            this.tbPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPassword.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbPassword.ForeColor = System.Drawing.Color.Teal;
            this.tbPassword.Location = new System.Drawing.Point(164, 291);
            this.tbPassword.Margin = new System.Windows.Forms.Padding(4);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(203, 34);
            this.tbPassword.TabIndex = 84;
            // 
            // tbUserName
            // 
            this.tbUserName.BackColor = System.Drawing.Color.White;
            this.tbUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbUserName.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbUserName.ForeColor = System.Drawing.Color.Teal;
            this.tbUserName.Location = new System.Drawing.Point(164, 220);
            this.tbUserName.Margin = new System.Windows.Forms.Padding(4);
            this.tbUserName.Name = "tbUserName";
            this.tbUserName.Size = new System.Drawing.Size(203, 34);
            this.tbUserName.TabIndex = 83;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.Teal;
            this.panel10.Location = new System.Drawing.Point(164, 388);
            this.panel10.Margin = new System.Windows.Forms.Padding(4);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(203, 12);
            this.panel10.TabIndex = 106;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Teal;
            this.panel5.Location = new System.Drawing.Point(164, 243);
            this.panel5.Margin = new System.Windows.Forms.Padding(4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(203, 12);
            this.panel5.TabIndex = 81;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Teal;
            this.panel4.Location = new System.Drawing.Point(164, 314);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(203, 12);
            this.panel4.TabIndex = 80;
            // 
            // labtitle
            // 
            this.labtitle.AutoSize = true;
            this.labtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labtitle.ForeColor = System.Drawing.Color.Black;
            this.labtitle.Location = new System.Drawing.Point(283, 19);
            this.labtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labtitle.Name = "labtitle";
            this.labtitle.Size = new System.Drawing.Size(249, 39);
            this.labtitle.TabIndex = 111;
            this.labtitle.Text = "Add New User";
            // 
            // llblRemoveImage
            // 
            this.llblRemoveImage.AutoSize = true;
            this.llblRemoveImage.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblRemoveImage.LinkColor = System.Drawing.Color.DodgerBlue;
            this.llblRemoveImage.Location = new System.Drawing.Point(873, 339);
            this.llblRemoveImage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.llblRemoveImage.Name = "llblRemoveImage";
            this.llblRemoveImage.Size = new System.Drawing.Size(110, 18);
            this.llblRemoveImage.TabIndex = 112;
            this.llblRemoveImage.TabStop = true;
            this.llblRemoveImage.Text = "Remove Image";
            // 
            // ofd_userimage
            // 
            this.ofd_userimage.FileName = "openFileDialog1";
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(930, 11);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(61, 40);
            this.btnclose.TabIndex = 180;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // frm_add_update_user
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1002, 610);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.llblRemoveImage);
            this.Controls.Add(this.labtitle);
            this.Controls.Add(this.llblSetImage);
            this.Controls.Add(this.gbPermissionsList);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblpermissionNumber);
            this.Controls.Add(this.labpermission);
            this.Controls.Add(this.labfname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labuname);
            this.Controls.Add(this.pbImage);
            this.Controls.Add(this.tbFullName);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.tbUserName);
            this.Controls.Add(this.panel10);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_add_update_user";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_adduser";
            this.Load += new System.EventHandler(this.frm_add_update_user_Load);
            this.gbPermissionsList.ResumeLayout(false);
            this.gbPermissionsList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel llblSetImage;
        private System.Windows.Forms.GroupBox gbPermissionsList;
        private System.Windows.Forms.CheckBox cbLoginRegister;
        private System.Windows.Forms.CheckBox cbTransactions;
        private System.Windows.Forms.CheckBox cbDeleteClient;
        private System.Windows.Forms.CheckBox cbUpdateClient;
        private System.Windows.Forms.CheckBox cbAddClient;
        private System.Windows.Forms.CheckBox cbFindClient;
        private System.Windows.Forms.CheckBox cbShowClient;
        private System.Windows.Forms.CheckBox cbManageUsers;
        private System.Windows.Forms.CheckBox cbDashBord;
        private System.Windows.Forms.CheckBox cbAllPermissions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblpermissionNumber;
        private System.Windows.Forms.Label labpermission;
        private System.Windows.Forms.Label labfname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labuname;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.TextBox tbFullName;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.TextBox tbUserName;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labtitle;
        private System.Windows.Forms.LinkLabel llblRemoveImage;
        private System.Windows.Forms.OpenFileDialog ofd_userimage;
        private System.Windows.Forms.Button btnclose;
    }
}