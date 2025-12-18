namespace Bank_Management_System.PL
{
    partial class frm_login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_login));
            this.btn_login = new System.Windows.Forms.Button();
            this.txt_uname = new System.Windows.Forms.TextBox();
            this.lab_uname = new System.Windows.Forms.Label();
            this.label_pass = new System.Windows.Forms.Label();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel_login = new System.Windows.Forms.Panel();
            this.linklab_forgot = new System.Windows.Forms.LinkLabel();
            this.btn_hide = new System.Windows.Forms.Button();
            this.p_logo = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.PB_logo = new System.Windows.Forms.PictureBox();
            this.panel_login.SuspendLayout();
            this.p_logo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PB_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_login
            // 
            this.btn_login.AutoSize = true;
            this.btn_login.BackColor = System.Drawing.Color.Blue;
            this.btn_login.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btn_login.FlatAppearance.BorderSize = 0;
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_login.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_login.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_login.Location = new System.Drawing.Point(265, 168);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(115, 57);
            this.btn_login.TabIndex = 1;
            this.btn_login.Tag = "";
            this.btn_login.Text = "LOGIN";
            this.btn_login.UseVisualStyleBackColor = true;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // txt_uname
            // 
            this.txt_uname.AcceptsTab = true;
            this.txt_uname.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.txt_uname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_uname.Location = new System.Drawing.Point(229, 69);
            this.txt_uname.Name = "txt_uname";
            this.txt_uname.Size = new System.Drawing.Size(202, 24);
            this.txt_uname.TabIndex = 1;
            // 
            // lab_uname
            // 
            this.lab_uname.AutoSize = true;
            this.lab_uname.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lab_uname.Location = new System.Drawing.Point(115, 67);
            this.lab_uname.Name = "lab_uname";
            this.lab_uname.Size = new System.Drawing.Size(99, 18);
            this.lab_uname.TabIndex = 2;
            this.lab_uname.Text = "User Name :";
            // 
            // label_pass
            // 
            this.label_pass.AutoSize = true;
            this.label_pass.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.label_pass.Location = new System.Drawing.Point(124, 108);
            this.label_pass.Name = "label_pass";
            this.label_pass.Size = new System.Drawing.Size(90, 18);
            this.label_pass.TabIndex = 4;
            this.label_pass.Text = "Password :";
            // 
            // txt_password
            // 
            this.txt_password.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.txt_password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_password.Location = new System.Drawing.Point(229, 110);
            this.txt_password.Name = "txt_password";
            this.txt_password.PasswordChar = '*';
            this.txt_password.Size = new System.Drawing.Size(202, 24);
            this.txt_password.TabIndex = 3;
            this.txt_password.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_login_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(304, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "LOGIN";
            // 
            // panel_login
            // 
            this.panel_login.BackColor = System.Drawing.Color.White;
            this.panel_login.Controls.Add(this.linklab_forgot);
            this.panel_login.Controls.Add(this.btn_hide);
            this.panel_login.Controls.Add(this.btn_login);
            this.panel_login.Controls.Add(this.label3);
            this.panel_login.Controls.Add(this.txt_uname);
            this.panel_login.Controls.Add(this.label_pass);
            this.panel_login.Controls.Add(this.lab_uname);
            this.panel_login.Controls.Add(this.txt_password);
            this.panel_login.Location = new System.Drawing.Point(1, 137);
            this.panel_login.Name = "panel_login";
            this.panel_login.Size = new System.Drawing.Size(645, 299);
            this.panel_login.TabIndex = 6;
            // 
            // linklab_forgot
            // 
            this.linklab_forgot.AutoSize = true;
            this.linklab_forgot.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.linklab_forgot.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linklab_forgot.Location = new System.Drawing.Point(238, 239);
            this.linklab_forgot.Name = "linklab_forgot";
            this.linklab_forgot.Size = new System.Drawing.Size(170, 21);
            this.linklab_forgot.TabIndex = 7;
            this.linklab_forgot.TabStop = true;
            this.linklab_forgot.Text = "Forgot Password ?";
            // 
            // btn_hide
            // 
            this.btn_hide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hide.Image = ((System.Drawing.Image)(resources.GetObject("btn_hide.Image")));
            this.btn_hide.Location = new System.Drawing.Point(437, 108);
            this.btn_hide.Margin = new System.Windows.Forms.Padding(2);
            this.btn_hide.Name = "btn_hide";
            this.btn_hide.Size = new System.Drawing.Size(32, 24);
            this.btn_hide.TabIndex = 6;
            this.btn_hide.UseVisualStyleBackColor = true;
            this.btn_hide.Click += new System.EventHandler(this.btn_hide_Click);
            // 
            // p_logo
            // 
            this.p_logo.BackColor = System.Drawing.Color.Teal;
            this.p_logo.Controls.Add(this.label4);
            this.p_logo.Controls.Add(this.PB_logo);
            this.p_logo.Location = new System.Drawing.Point(1, -2);
            this.p_logo.Name = "p_logo";
            this.p_logo.Size = new System.Drawing.Size(645, 138);
            this.p_logo.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(196, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(260, 21);
            this.label4.TabIndex = 1;
            this.label4.Text = "BANK MANAGEMENT SYSTEM";
            // 
            // PB_logo
            // 
            this.PB_logo.BackColor = System.Drawing.Color.Teal;
            this.PB_logo.Image = global::Bank_Management_System.Properties.Resources.icons8_bank_64;
            this.PB_logo.Location = new System.Drawing.Point(265, 35);
            this.PB_logo.Name = "PB_logo";
            this.PB_logo.Size = new System.Drawing.Size(129, 98);
            this.PB_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PB_logo.TabIndex = 0;
            this.PB_logo.TabStop = false;
            // 
            // frm_login
            // 
            this.AcceptButton = this.btn_login;
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(649, 439);
            this.Controls.Add(this.p_logo);
            this.Controls.Add(this.panel_login);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_login";
            this.panel_login.ResumeLayout(false);
            this.panel_login.PerformLayout();
            this.p_logo.ResumeLayout(false);
            this.p_logo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PB_logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.TextBox txt_uname;
        private System.Windows.Forms.Label lab_uname;
        private System.Windows.Forms.Label label_pass;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel_login;
        private System.Windows.Forms.Button btn_hide;
        private System.Windows.Forms.Panel p_logo;
        private System.Windows.Forms.PictureBox PB_logo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel linklab_forgot;
    }
}