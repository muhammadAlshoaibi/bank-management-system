namespace Bank_Management_System.PL
{
    partial class frm_account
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_account));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pb_logo = new System.Windows.Forms.PictureBox();
            this.lab_heading = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.dgv_account = new System.Windows.Forms.DataGridView();
            this.account_contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_delete_account = new System.Windows.Forms.Button();
            this.btn_update_account = new System.Windows.Forms.Button();
            this.btn_add_account = new System.Windows.Forms.Button();
            this.btn_refresh = new System.Windows.Forms.Button();
            this.labtotalaccount = new System.Windows.Forms.Label();
            this.labtotalacco = new System.Windows.Forms.Label();
            this.Tip = new System.Windows.Forms.ToolTip(this.components);
            this.btnclose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_account)).BeginInit();
            this.account_contextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb_logo
            // 
            this.pb_logo.Image = ((System.Drawing.Image)(resources.GetObject("pb_logo.Image")));
            this.pb_logo.Location = new System.Drawing.Point(16, 12);
            this.pb_logo.Name = "pb_logo";
            this.pb_logo.Size = new System.Drawing.Size(135, 129);
            this.pb_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_logo.TabIndex = 1;
            this.pb_logo.TabStop = false;
            // 
            // lab_heading
            // 
            this.lab_heading.AutoSize = true;
            this.lab_heading.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_heading.ForeColor = System.Drawing.Color.Teal;
            this.lab_heading.Location = new System.Drawing.Point(512, 27);
            this.lab_heading.Name = "lab_heading";
            this.lab_heading.Size = new System.Drawing.Size(240, 24);
            this.lab_heading.TabIndex = 0;
            this.lab_heading.Text = "Accounts Management";
            // 
            // txt_search
            // 
            this.txt_search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_search.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txt_search.Location = new System.Drawing.Point(219, 160);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(278, 26);
            this.txt_search.TabIndex = 12;
            this.txt_search.Text = "Search Here";
            this.txt_search.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_search_MouseClick);
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            this.txt_search.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txt_search_MouseDown);
            // 
            // btn_search
            // 
            this.btn_search.BackColor = System.Drawing.Color.Blue;
            this.btn_search.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_search.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_search.Location = new System.Drawing.Point(516, 160);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(93, 31);
            this.btn_search.TabIndex = 16;
            this.btn_search.Text = "Search";
            this.Tip.SetToolTip(this.btn_search, "Search");
            this.btn_search.UseVisualStyleBackColor = false;
            // 
            // dgv_account
            // 
            this.dgv_account.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgv_account.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_account.BackgroundColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_account.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_account.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_account.ContextMenuStrip = this.account_contextMenu;
            this.dgv_account.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv_account.Location = new System.Drawing.Point(53, 192);
            this.dgv_account.Name = "dgv_account";
            this.dgv_account.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            this.dgv_account.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_account.RowTemplate.Height = 26;
            this.dgv_account.Size = new System.Drawing.Size(1057, 423);
            this.dgv_account.TabIndex = 21;
            // 
            // account_contextMenu
            // 
            this.account_contextMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.account_contextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.account_contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.account_contextMenu.Name = "customer_contextMenu";
            this.account_contextMenu.Size = new System.Drawing.Size(144, 60);
            // 
            // updateToolStripMenuItem
            // 
            this.updateToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("updateToolStripMenuItem.Image")));
            this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            this.updateToolStripMenuItem.Size = new System.Drawing.Size(143, 28);
            this.updateToolStripMenuItem.Text = "Update";
            this.updateToolStripMenuItem.Click += new System.EventHandler(this.updateToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(143, 28);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // btn_delete_account
            // 
            this.btn_delete_account.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_account.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_delete_account.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_account.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete_account.Image")));
            this.btn_delete_account.Location = new System.Drawing.Point(799, 646);
            this.btn_delete_account.Name = "btn_delete_account";
            this.btn_delete_account.Size = new System.Drawing.Size(87, 42);
            this.btn_delete_account.TabIndex = 24;
            this.btn_delete_account.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Tip.SetToolTip(this.btn_delete_account, "Delete Account");
            this.btn_delete_account.UseVisualStyleBackColor = false;
            this.btn_delete_account.Click += new System.EventHandler(this.btn_delete_account_Click);
            // 
            // btn_update_account
            // 
            this.btn_update_account.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_update_account.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_update_account.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_update_account.Image = ((System.Drawing.Image)(resources.GetObject("btn_update_account.Image")));
            this.btn_update_account.Location = new System.Drawing.Point(699, 646);
            this.btn_update_account.Name = "btn_update_account";
            this.btn_update_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_update_account.Size = new System.Drawing.Size(87, 42);
            this.btn_update_account.TabIndex = 23;
            this.btn_update_account.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip.SetToolTip(this.btn_update_account, "Update Account");
            this.btn_update_account.UseVisualStyleBackColor = false;
            this.btn_update_account.Click += new System.EventHandler(this.btn_update_account_Click);
            // 
            // btn_add_account
            // 
            this.btn_add_account.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add_account.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_add_account.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_add_account.Image = ((System.Drawing.Image)(resources.GetObject("btn_add_account.Image")));
            this.btn_add_account.Location = new System.Drawing.Point(609, 646);
            this.btn_add_account.Name = "btn_add_account";
            this.btn_add_account.Size = new System.Drawing.Size(87, 42);
            this.btn_add_account.TabIndex = 22;
            this.btn_add_account.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip.SetToolTip(this.btn_add_account, "Add New Account");
            this.btn_add_account.UseVisualStyleBackColor = false;
            this.btn_add_account.Click += new System.EventHandler(this.btn_add_account_Click);
            // 
            // btn_refresh
            // 
            this.btn_refresh.BackColor = System.Drawing.Color.Blue;
            this.btn_refresh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_refresh.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_refresh.Location = new System.Drawing.Point(918, 646);
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(105, 42);
            this.btn_refresh.TabIndex = 25;
            this.btn_refresh.Text = "Refresh";
            this.Tip.SetToolTip(this.btn_refresh, "Refresh Data");
            this.btn_refresh.UseVisualStyleBackColor = false;
            this.btn_refresh.Click += new System.EventHandler(this.btn_refresh_Click);
            // 
            // labtotalaccount
            // 
            this.labtotalaccount.AutoSize = true;
            this.labtotalaccount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labtotalaccount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labtotalaccount.Location = new System.Drawing.Point(135, 659);
            this.labtotalaccount.Name = "labtotalaccount";
            this.labtotalaccount.Size = new System.Drawing.Size(0, 23);
            this.labtotalaccount.TabIndex = 27;
            // 
            // labtotalacco
            // 
            this.labtotalacco.AutoSize = true;
            this.labtotalacco.Font = new System.Drawing.Font("Tahoma", 11F);
            this.labtotalacco.ForeColor = System.Drawing.Color.Teal;
            this.labtotalacco.Location = new System.Drawing.Point(12, 655);
            this.labtotalacco.Name = "labtotalacco";
            this.labtotalacco.Size = new System.Drawing.Size(130, 23);
            this.labtotalacco.TabIndex = 26;
            this.labtotalacco.Text = "Total Clients : ";
            // 
            // Tip
            // 
            this.Tip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(1214, 11);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(61, 40);
            this.btnclose.TabIndex = 181;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            // 
            // frm_account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1286, 706);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.lab_heading);
            this.Controls.Add(this.pb_logo);
            this.Controls.Add(this.labtotalaccount);
            this.Controls.Add(this.labtotalacco);
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.btn_refresh);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.dgv_account);
            this.Controls.Add(this.btn_add_account);
            this.Controls.Add(this.btn_delete_account);
            this.Controls.Add(this.btn_update_account);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_account";
            this.Load += new System.EventHandler(this.frm_account_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_account)).EndInit();
            this.account_contextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lab_heading;
        private System.Windows.Forms.PictureBox pb_logo;
        private System.Windows.Forms.Button btn_refresh;
        private System.Windows.Forms.Button btn_add_account;
        private System.Windows.Forms.Button btn_update_account;
        private System.Windows.Forms.Button btn_delete_account;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.DataGridView dgv_account;
        private System.Windows.Forms.Label labtotalaccount;
        private System.Windows.Forms.Label labtotalacco;
        private System.Windows.Forms.ToolTip Tip;
        private System.Windows.Forms.ContextMenuStrip account_contextMenu;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.Button btnclose;
    }
}