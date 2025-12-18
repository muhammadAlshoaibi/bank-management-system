namespace Bank_Management_System.PL
{
    partial class frm_addaccount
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
            this.cmb_client_name = new System.Windows.Forms.ComboBox();
            this.l_acccnum = new System.Windows.Forms.Label();
            this.l_acc_type = new System.Windows.Forms.Label();
            this.l_balance = new System.Windows.Forms.Label();
            this.l_accstatus = new System.Windows.Forms.Label();
            this.l_client_name = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtbalance = new System.Windows.Forms.TextBox();
            this.txtaccount_number = new System.Windows.Forms.TextBox();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.labpassword = new System.Windows.Forms.Label();
            this.cmb_account_type = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmb_accountstatus = new System.Windows.Forms.ComboBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.labtitle = new System.Windows.Forms.Label();
            this.btnclose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmb_client_name
            // 
            this.cmb_client_name.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmb_client_name.FormattingEnabled = true;
            this.cmb_client_name.Location = new System.Drawing.Point(255, 98);
            this.cmb_client_name.Name = "cmb_client_name";
            this.cmb_client_name.Size = new System.Drawing.Size(203, 24);
            this.cmb_client_name.TabIndex = 18;
            // 
            // l_acccnum
            // 
            this.l_acccnum.AutoSize = true;
            this.l_acccnum.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.l_acccnum.ForeColor = System.Drawing.Color.Teal;
            this.l_acccnum.Location = new System.Drawing.Point(69, 132);
            this.l_acccnum.Name = "l_acccnum";
            this.l_acccnum.Size = new System.Drawing.Size(164, 21);
            this.l_acccnum.TabIndex = 12;
            this.l_acccnum.Text = "Account Number :";
            // 
            // l_acc_type
            // 
            this.l_acc_type.AutoSize = true;
            this.l_acc_type.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.l_acc_type.ForeColor = System.Drawing.Color.Teal;
            this.l_acc_type.Location = new System.Drawing.Point(96, 181);
            this.l_acc_type.Name = "l_acc_type";
            this.l_acc_type.Size = new System.Drawing.Size(137, 21);
            this.l_acc_type.TabIndex = 10;
            this.l_acc_type.Text = "Account Type :";
            // 
            // l_balance
            // 
            this.l_balance.AutoSize = true;
            this.l_balance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.l_balance.ForeColor = System.Drawing.Color.Teal;
            this.l_balance.Location = new System.Drawing.Point(145, 259);
            this.l_balance.Name = "l_balance";
            this.l_balance.Size = new System.Drawing.Size(88, 21);
            this.l_balance.TabIndex = 8;
            this.l_balance.Text = "Balance :";
            // 
            // l_accstatus
            // 
            this.l_accstatus.AutoSize = true;
            this.l_accstatus.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.l_accstatus.ForeColor = System.Drawing.Color.Teal;
            this.l_accstatus.Location = new System.Drawing.Point(82, 219);
            this.l_accstatus.Name = "l_accstatus";
            this.l_accstatus.Size = new System.Drawing.Size(151, 21);
            this.l_accstatus.TabIndex = 4;
            this.l_accstatus.Text = "Account Status :";
            this.l_accstatus.Click += new System.EventHandler(this.l_accstatus_Click);
            // 
            // l_client_name
            // 
            this.l_client_name.AutoSize = true;
            this.l_client_name.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.l_client_name.ForeColor = System.Drawing.Color.Teal;
            this.l_client_name.Location = new System.Drawing.Point(109, 100);
            this.l_client_name.Name = "l_client_name";
            this.l_client_name.Size = new System.Drawing.Size(124, 21);
            this.l_client_name.TabIndex = 2;
            this.l_client_name.Text = "Client Name :";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Teal;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(320, 384);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(172, 57);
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
            this.btnClear.Location = new System.Drawing.Point(113, 384);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(172, 57);
            this.btnClear.TabIndex = 115;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // txtbalance
            // 
            this.txtbalance.BackColor = System.Drawing.Color.White;
            this.txtbalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtbalance.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtbalance.ForeColor = System.Drawing.Color.Teal;
            this.txtbalance.Location = new System.Drawing.Point(255, 254);
            this.txtbalance.Margin = new System.Windows.Forms.Padding(4);
            this.txtbalance.Name = "txtbalance";
            this.txtbalance.Size = new System.Drawing.Size(203, 34);
            this.txtbalance.TabIndex = 113;
            // 
            // txtaccount_number
            // 
            this.txtaccount_number.BackColor = System.Drawing.Color.White;
            this.txtaccount_number.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtaccount_number.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtaccount_number.ForeColor = System.Drawing.Color.Teal;
            this.txtaccount_number.Location = new System.Drawing.Point(255, 133);
            this.txtaccount_number.Margin = new System.Windows.Forms.Padding(4);
            this.txtaccount_number.Name = "txtaccount_number";
            this.txtaccount_number.Size = new System.Drawing.Size(203, 34);
            this.txtaccount_number.TabIndex = 112;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.Teal;
            this.panel10.Location = new System.Drawing.Point(255, 278);
            this.panel10.Margin = new System.Windows.Forms.Padding(4);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(203, 12);
            this.panel10.TabIndex = 114;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Teal;
            this.panel5.Location = new System.Drawing.Point(255, 113);
            this.panel5.Margin = new System.Windows.Forms.Padding(4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(203, 12);
            this.panel5.TabIndex = 110;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Teal;
            this.panel4.Location = new System.Drawing.Point(255, 156);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(203, 12);
            this.panel4.TabIndex = 109;
            // 
            // labpassword
            // 
            this.labpassword.AutoSize = true;
            this.labpassword.BackColor = System.Drawing.Color.Transparent;
            this.labpassword.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labpassword.ForeColor = System.Drawing.Color.Teal;
            this.labpassword.Location = new System.Drawing.Point(118, 299);
            this.labpassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labpassword.Name = "labpassword";
            this.labpassword.Size = new System.Drawing.Size(115, 23);
            this.labpassword.TabIndex = 118;
            this.labpassword.Tag = "1";
            this.labpassword.Text = "Password :";
            // 
            // cmb_account_type
            // 
            this.cmb_account_type.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmb_account_type.FormattingEnabled = true;
            this.cmb_account_type.Location = new System.Drawing.Point(255, 183);
            this.cmb_account_type.Name = "cmb_account_type";
            this.cmb_account_type.Size = new System.Drawing.Size(203, 24);
            this.cmb_account_type.TabIndex = 120;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Location = new System.Drawing.Point(255, 198);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 12);
            this.panel1.TabIndex = 121;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Teal;
            this.panel3.Location = new System.Drawing.Point(255, 236);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(203, 12);
            this.panel3.TabIndex = 123;
            // 
            // cmb_accountstatus
            // 
            this.cmb_accountstatus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmb_accountstatus.FormattingEnabled = true;
            this.cmb_accountstatus.Location = new System.Drawing.Point(255, 221);
            this.cmb_accountstatus.Name = "cmb_accountstatus";
            this.cmb_accountstatus.Size = new System.Drawing.Size(203, 24);
            this.cmb_accountstatus.TabIndex = 122;
            // 
            // txtpassword
            // 
            this.txtpassword.BackColor = System.Drawing.Color.White;
            this.txtpassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtpassword.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtpassword.ForeColor = System.Drawing.Color.Teal;
            this.txtpassword.Location = new System.Drawing.Point(255, 297);
            this.txtpassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(203, 34);
            this.txtpassword.TabIndex = 125;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Teal;
            this.panel6.Location = new System.Drawing.Point(255, 321);
            this.panel6.Margin = new System.Windows.Forms.Padding(4);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(203, 12);
            this.panel6.TabIndex = 126;
            // 
            // labtitle
            // 
            this.labtitle.AutoSize = true;
            this.labtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labtitle.ForeColor = System.Drawing.Color.Black;
            this.labtitle.Location = new System.Drawing.Point(168, 9);
            this.labtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labtitle.Name = "labtitle";
            this.labtitle.Size = new System.Drawing.Size(303, 39);
            this.labtitle.TabIndex = 127;
            this.labtitle.Text = "Add New Account";
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(514, -2);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(66, 37);
            this.btnclose.TabIndex = 128;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // frm_addaccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(587, 506);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.labtitle);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.cmb_accountstatus);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.cmb_account_type);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmb_client_name);
            this.Controls.Add(this.labpassword);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtbalance);
            this.Controls.Add(this.txtaccount_number);
            this.Controls.Add(this.panel10);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.l_client_name);
            this.Controls.Add(this.l_acccnum);
            this.Controls.Add(this.l_accstatus);
            this.Controls.Add(this.l_acc_type);
            this.Controls.Add(this.l_balance);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_addaccount";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Account";
            this.Load += new System.EventHandler(this.frm_addaccount_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmb_client_name;
        private System.Windows.Forms.Label l_acccnum;
        private System.Windows.Forms.Label l_acc_type;
        private System.Windows.Forms.Label l_balance;
        private System.Windows.Forms.Label l_accstatus;
        private System.Windows.Forms.Label l_client_name;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtbalance;
        private System.Windows.Forms.TextBox txtaccount_number;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labpassword;
        private System.Windows.Forms.ComboBox cmb_account_type;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox cmb_accountstatus;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label labtitle;
        private System.Windows.Forms.Button btnclose;
    }
}