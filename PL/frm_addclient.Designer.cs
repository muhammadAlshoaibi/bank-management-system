namespace Bank_Management_System.PL
{
    partial class frm_addclient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_addclient));
            this.labtitle = new System.Windows.Forms.Label();
            this.rbF = new System.Windows.Forms.RadioButton();
            this.rbM = new System.Windows.Forms.RadioButton();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.llblSetImage = new System.Windows.Forms.LinkLabel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.labcountry = new System.Windows.Forms.Label();
            this.labdofb = new System.Windows.Forms.Label();
            this.labphone = new System.Windows.Forms.Label();
            this.lablname = new System.Windows.Forms.Label();
            this.labfname = new System.Windows.Forms.Label();
            this.tbcountry = new System.Windows.Forms.TextBox();
            this.tbPhone = new System.Windows.Forms.TextBox();
            this.tbLastName = new System.Windows.Forms.TextBox();
            this.tbFirstName = new System.Windows.Forms.TextBox();
            this.labemail = new System.Windows.Forms.Label();
            this.labcity = new System.Windows.Forms.Label();
            this.lab_clientid = new System.Windows.Forms.Label();
            this.tbcity = new System.Windows.Forms.TextBox();
            this.tbclientid = new System.Windows.Forms.TextBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.labgender = new System.Windows.Forms.Label();
            this.ofd_clientimage = new System.Windows.Forms.OpenFileDialog();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnclose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labtitle
            // 
            this.labtitle.AutoSize = true;
            this.labtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labtitle.ForeColor = System.Drawing.Color.Black;
            this.labtitle.Location = new System.Drawing.Point(406, 33);
            this.labtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labtitle.Name = "labtitle";
            this.labtitle.Size = new System.Drawing.Size(267, 39);
            this.labtitle.TabIndex = 59;
            this.labtitle.Text = "Add New Client";
            // 
            // rbF
            // 
            this.rbF.AutoSize = true;
            this.rbF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbF.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbF.Location = new System.Drawing.Point(613, 416);
            this.rbF.Margin = new System.Windows.Forms.Padding(4);
            this.rbF.Name = "rbF";
            this.rbF.Size = new System.Drawing.Size(96, 28);
            this.rbF.TabIndex = 126;
            this.rbF.TabStop = true;
            this.rbF.Text = "Female";
            this.rbF.UseVisualStyleBackColor = true;
            // 
            // rbM
            // 
            this.rbM.AutoSize = true;
            this.rbM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbM.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbM.Location = new System.Drawing.Point(521, 416);
            this.rbM.Margin = new System.Windows.Forms.Padding(4);
            this.rbM.Name = "rbM";
            this.rbM.Size = new System.Drawing.Size(73, 28);
            this.rbM.TabIndex = 125;
            this.rbM.TabStop = true;
            this.rbM.Text = "Male";
            this.rbM.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Teal;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(521, 613);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(218, 69);
            this.btnAdd.TabIndex = 116;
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
            this.btnClear.Location = new System.Drawing.Point(298, 613);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(218, 69);
            this.btnClear.TabIndex = 115;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // llblSetImage
            // 
            this.llblSetImage.AutoSize = true;
            this.llblSetImage.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblSetImage.LinkColor = System.Drawing.Color.DodgerBlue;
            this.llblSetImage.Location = new System.Drawing.Point(826, 326);
            this.llblSetImage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.llblSetImage.Name = "llblSetImage";
            this.llblSetImage.Size = new System.Drawing.Size(77, 18);
            this.llblSetImage.TabIndex = 114;
            this.llblSetImage.TabStop = true;
            this.llblSetImage.Text = "Set Image";
            this.llblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblSetImage_LinkClicked);
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(506, 225);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(233, 24);
            this.dtpDate.TabIndex = 113;
            // 
            // labcountry
            // 
            this.labcountry.AutoSize = true;
            this.labcountry.BackColor = System.Drawing.Color.Transparent;
            this.labcountry.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labcountry.ForeColor = System.Drawing.Color.Teal;
            this.labcountry.Location = new System.Drawing.Point(409, 298);
            this.labcountry.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labcountry.Name = "labcountry";
            this.labcountry.Size = new System.Drawing.Size(79, 24);
            this.labcountry.TabIndex = 111;
            this.labcountry.Tag = "1";
            this.labcountry.Text = "Country";
            // 
            // labdofb
            // 
            this.labdofb.AutoSize = true;
            this.labdofb.BackColor = System.Drawing.Color.Transparent;
            this.labdofb.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labdofb.ForeColor = System.Drawing.Color.Teal;
            this.labdofb.Location = new System.Drawing.Point(361, 224);
            this.labdofb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labdofb.Name = "labdofb";
            this.labdofb.Size = new System.Drawing.Size(127, 24);
            this.labdofb.TabIndex = 110;
            this.labdofb.Tag = "1";
            this.labdofb.Text = "Date Of Birth";
            // 
            // labphone
            // 
            this.labphone.AutoSize = true;
            this.labphone.BackColor = System.Drawing.Color.Transparent;
            this.labphone.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labphone.ForeColor = System.Drawing.Color.Teal;
            this.labphone.Location = new System.Drawing.Point(58, 475);
            this.labphone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labphone.Name = "labphone";
            this.labphone.Size = new System.Drawing.Size(65, 24);
            this.labphone.TabIndex = 109;
            this.labphone.Tag = "1";
            this.labphone.Text = "Phone";
            // 
            // lablname
            // 
            this.lablname.AutoSize = true;
            this.lablname.BackColor = System.Drawing.Color.Transparent;
            this.lablname.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lablname.ForeColor = System.Drawing.Color.Teal;
            this.lablname.Location = new System.Drawing.Point(43, 352);
            this.lablname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lablname.Name = "lablname";
            this.lablname.Size = new System.Drawing.Size(105, 24);
            this.lablname.TabIndex = 108;
            this.lablname.Tag = "1";
            this.lablname.Text = "Last Name";
            // 
            // labfname
            // 
            this.labfname.AutoSize = true;
            this.labfname.BackColor = System.Drawing.Color.Transparent;
            this.labfname.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labfname.ForeColor = System.Drawing.Color.Teal;
            this.labfname.Location = new System.Drawing.Point(42, 282);
            this.labfname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labfname.Name = "labfname";
            this.labfname.Size = new System.Drawing.Size(106, 24);
            this.labfname.TabIndex = 107;
            this.labfname.Tag = "1";
            this.labfname.Text = "First Name";
            // 
            // tbcountry
            // 
            this.tbcountry.BackColor = System.Drawing.Color.White;
            this.tbcountry.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbcountry.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbcountry.ForeColor = System.Drawing.Color.Teal;
            this.tbcountry.Location = new System.Drawing.Point(506, 293);
            this.tbcountry.Margin = new System.Windows.Forms.Padding(4);
            this.tbcountry.Name = "tbcountry";
            this.tbcountry.Size = new System.Drawing.Size(203, 34);
            this.tbcountry.TabIndex = 106;
            // 
            // tbPhone
            // 
            this.tbPhone.BackColor = System.Drawing.Color.White;
            this.tbPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPhone.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbPhone.ForeColor = System.Drawing.Color.Teal;
            this.tbPhone.Location = new System.Drawing.Point(150, 470);
            this.tbPhone.Margin = new System.Windows.Forms.Padding(4);
            this.tbPhone.Name = "tbPhone";
            this.tbPhone.Size = new System.Drawing.Size(203, 34);
            this.tbPhone.TabIndex = 105;
            // 
            // tbLastName
            // 
            this.tbLastName.BackColor = System.Drawing.Color.White;
            this.tbLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbLastName.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbLastName.ForeColor = System.Drawing.Color.Teal;
            this.tbLastName.Location = new System.Drawing.Point(150, 349);
            this.tbLastName.Margin = new System.Windows.Forms.Padding(4);
            this.tbLastName.Name = "tbLastName";
            this.tbLastName.Size = new System.Drawing.Size(203, 34);
            this.tbLastName.TabIndex = 104;
            // 
            // tbFirstName
            // 
            this.tbFirstName.BackColor = System.Drawing.Color.White;
            this.tbFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbFirstName.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbFirstName.ForeColor = System.Drawing.Color.Teal;
            this.tbFirstName.Location = new System.Drawing.Point(150, 277);
            this.tbFirstName.Margin = new System.Windows.Forms.Padding(4);
            this.tbFirstName.Name = "tbFirstName";
            this.tbFirstName.Size = new System.Drawing.Size(203, 34);
            this.tbFirstName.TabIndex = 103;
            // 
            // labemail
            // 
            this.labemail.AutoSize = true;
            this.labemail.BackColor = System.Drawing.Color.Transparent;
            this.labemail.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labemail.ForeColor = System.Drawing.Color.Teal;
            this.labemail.Location = new System.Drawing.Point(49, 426);
            this.labemail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labemail.Name = "labemail";
            this.labemail.Size = new System.Drawing.Size(59, 24);
            this.labemail.TabIndex = 102;
            this.labemail.Tag = "1";
            this.labemail.Text = "Email";
            // 
            // labcity
            // 
            this.labcity.AutoSize = true;
            this.labcity.BackColor = System.Drawing.Color.Transparent;
            this.labcity.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labcity.ForeColor = System.Drawing.Color.Teal;
            this.labcity.Location = new System.Drawing.Point(444, 362);
            this.labcity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labcity.Name = "labcity";
            this.labcity.Size = new System.Drawing.Size(44, 24);
            this.labcity.TabIndex = 100;
            this.labcity.Tag = "1";
            this.labcity.Text = "City";
            // 
            // lab_clientid
            // 
            this.lab_clientid.AutoSize = true;
            this.lab_clientid.BackColor = System.Drawing.Color.Transparent;
            this.lab_clientid.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_clientid.ForeColor = System.Drawing.Color.Teal;
            this.lab_clientid.Location = new System.Drawing.Point(5, 211);
            this.lab_clientid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lab_clientid.Name = "lab_clientid";
            this.lab_clientid.Size = new System.Drawing.Size(137, 24);
            this.lab_clientid.TabIndex = 99;
            this.lab_clientid.Tag = "1";
            this.lab_clientid.Text = "Client Number";
            // 
            // tbcity
            // 
            this.tbcity.BackColor = System.Drawing.Color.White;
            this.tbcity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbcity.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbcity.ForeColor = System.Drawing.Color.Teal;
            this.tbcity.Location = new System.Drawing.Point(506, 352);
            this.tbcity.Margin = new System.Windows.Forms.Padding(4);
            this.tbcity.Name = "tbcity";
            this.tbcity.Size = new System.Drawing.Size(203, 34);
            this.tbcity.TabIndex = 97;
            // 
            // tbclientid
            // 
            this.tbclientid.BackColor = System.Drawing.Color.White;
            this.tbclientid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbclientid.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbclientid.ForeColor = System.Drawing.Color.Teal;
            this.tbclientid.Location = new System.Drawing.Point(150, 202);
            this.tbclientid.Margin = new System.Windows.Forms.Padding(4);
            this.tbclientid.Name = "tbclientid";
            this.tbclientid.ReadOnly = true;
            this.tbclientid.Size = new System.Drawing.Size(203, 34);
            this.tbclientid.TabIndex = 96;
            this.tbclientid.Text = "??";
            // 
            // tbEmail
            // 
            this.tbEmail.BackColor = System.Drawing.Color.White;
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbEmail.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbEmail.ForeColor = System.Drawing.Color.Teal;
            this.tbEmail.Location = new System.Drawing.Point(150, 416);
            this.tbEmail.Margin = new System.Windows.Forms.Padding(4);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(203, 34);
            this.tbEmail.TabIndex = 95;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.Teal;
            this.panel8.Location = new System.Drawing.Point(506, 316);
            this.panel8.Margin = new System.Windows.Forms.Padding(4);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(203, 12);
            this.panel8.TabIndex = 118;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Teal;
            this.panel7.Location = new System.Drawing.Point(150, 493);
            this.panel7.Margin = new System.Windows.Forms.Padding(4);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(203, 12);
            this.panel7.TabIndex = 119;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Teal;
            this.panel6.Location = new System.Drawing.Point(150, 372);
            this.panel6.Margin = new System.Windows.Forms.Padding(4);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(203, 12);
            this.panel6.TabIndex = 120;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Teal;
            this.panel4.Location = new System.Drawing.Point(150, 301);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(203, 12);
            this.panel4.TabIndex = 121;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Teal;
            this.panel3.Location = new System.Drawing.Point(150, 439);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(203, 12);
            this.panel3.TabIndex = 122;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Location = new System.Drawing.Point(506, 375);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 12);
            this.panel1.TabIndex = 124;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Teal;
            this.panel5.Location = new System.Drawing.Point(150, 225);
            this.panel5.Margin = new System.Windows.Forms.Padding(4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(203, 12);
            this.panel5.TabIndex = 117;
            // 
            // labgender
            // 
            this.labgender.AutoSize = true;
            this.labgender.BackColor = System.Drawing.Color.Transparent;
            this.labgender.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labgender.ForeColor = System.Drawing.Color.Teal;
            this.labgender.Location = new System.Drawing.Point(414, 416);
            this.labgender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labgender.Name = "labgender";
            this.labgender.Size = new System.Drawing.Size(74, 24);
            this.labgender.TabIndex = 127;
            this.labgender.Tag = "1";
            this.labgender.Text = "Gender";
            // 
            // ofd_clientimage
            // 
            this.ofd_clientimage.FileName = "openFileDialog1";
            // 
            // pbImage
            // 
            this.pbImage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbImage.Location = new System.Drawing.Point(829, 76);
            this.pbImage.Margin = new System.Windows.Forms.Padding(4);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(233, 246);
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImage.TabIndex = 112;
            this.pbImage.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(24, 11);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(159, 87);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 57;
            this.pictureBox1.TabStop = false;
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(1091, 2);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(67, 36);
            this.btnclose.TabIndex = 129;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // frm_addclient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1169, 717);
            this.Controls.Add(this.rbM);
            this.Controls.Add(this.rbF);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.labgender);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.llblSetImage);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.pbImage);
            this.Controls.Add(this.labcountry);
            this.Controls.Add(this.labdofb);
            this.Controls.Add(this.labphone);
            this.Controls.Add(this.lablname);
            this.Controls.Add(this.labfname);
            this.Controls.Add(this.tbcountry);
            this.Controls.Add(this.tbPhone);
            this.Controls.Add(this.tbLastName);
            this.Controls.Add(this.tbFirstName);
            this.Controls.Add(this.labemail);
            this.Controls.Add(this.labcity);
            this.Controls.Add(this.lab_clientid);
            this.Controls.Add(this.tbcity);
            this.Controls.Add(this.tbclientid);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.labtitle);
            this.Controls.Add(this.pictureBox1);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_addclient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_addcustomer";
            this.Load += new System.EventHandler(this.frm_addcustomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labtitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rbF;
        private System.Windows.Forms.RadioButton rbM;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.LinkLabel llblSetImage;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Label labcountry;
        private System.Windows.Forms.Label labdofb;
        private System.Windows.Forms.Label labphone;
        private System.Windows.Forms.Label lablname;
        private System.Windows.Forms.Label labfname;
        private System.Windows.Forms.TextBox tbcountry;
        private System.Windows.Forms.TextBox tbPhone;
        private System.Windows.Forms.TextBox tbLastName;
        private System.Windows.Forms.TextBox tbFirstName;
        private System.Windows.Forms.Label labemail;
        private System.Windows.Forms.Label labcity;
        private System.Windows.Forms.Label lab_clientid;
        private System.Windows.Forms.TextBox tbcity;
        private System.Windows.Forms.TextBox tbclientid;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label labgender;
        private System.Windows.Forms.OpenFileDialog ofd_clientimage;
        private System.Windows.Forms.Button btnclose;
    }
}