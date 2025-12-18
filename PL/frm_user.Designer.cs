namespace Bank_Management_System.PL
{
    partial class frm_user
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_user));
            this.btn_refresh = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.dgv_user = new System.Windows.Forms.DataGridView();
            this.user_contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lab_heading = new System.Windows.Forms.Label();
            this.btnclose = new System.Windows.Forms.Button();
            this.pb_logo = new System.Windows.Forms.PictureBox();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.Tip = new System.Windows.Forms.ToolTip(this.components);
            this.btn_add_user = new System.Windows.Forms.Button();
            this.btn_update_user = new System.Windows.Forms.Button();
            this.btn_delete_user = new System.Windows.Forms.Button();
            this.labtotaluser = new System.Windows.Forms.Label();
            this.labtotaluse = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user)).BeginInit();
            this.user_contextMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_refresh
            // 
            this.btn_refresh.BackColor = System.Drawing.Color.Blue;
            this.btn_refresh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_refresh.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_refresh.Location = new System.Drawing.Point(584, 602);
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(102, 38);
            this.btn_refresh.TabIndex = 29;
            this.btn_refresh.Text = "Refresh";
            this.Tip.SetToolTip(this.btn_refresh, "Refresh Data");
            this.btn_refresh.UseVisualStyleBackColor = false;
            this.btn_refresh.Click += new System.EventHandler(this.btn_refresh_Click);
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.Teal;
            this.btn_back.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_back.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_back.Location = new System.Drawing.Point(745, 594);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(129, 45);
            this.btn_back.TabIndex = 28;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = false;
            // 
            // dgv_user
            // 
            this.dgv_user.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgv_user.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_user.BackgroundColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_user.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_user.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_user.ContextMenuStrip = this.user_contextMenu;
            this.dgv_user.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv_user.Location = new System.Drawing.Point(22, 206);
            this.dgv_user.Name = "dgv_user";
            this.dgv_user.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            this.dgv_user.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_user.RowTemplate.Height = 26;
            this.dgv_user.Size = new System.Drawing.Size(892, 372);
            this.dgv_user.TabIndex = 21;
            // 
            // user_contextMenu
            // 
            this.user_contextMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.user_contextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.user_contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.user_contextMenu.Name = "customer_contextMenu";
            this.user_contextMenu.Size = new System.Drawing.Size(144, 60);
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
            // lab_heading
            // 
            this.lab_heading.AutoSize = true;
            this.lab_heading.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_heading.ForeColor = System.Drawing.Color.Teal;
            this.lab_heading.Location = new System.Drawing.Point(361, 12);
            this.lab_heading.Name = "lab_heading";
            this.lab_heading.Size = new System.Drawing.Size(204, 24);
            this.lab_heading.TabIndex = 0;
            this.lab_heading.Text = "Users Management";
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(912, 12);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(61, 40);
            this.btnclose.TabIndex = 180;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // pb_logo
            // 
            this.pb_logo.Image = ((System.Drawing.Image)(resources.GetObject("pb_logo.Image")));
            this.pb_logo.Location = new System.Drawing.Point(3, 12);
            this.pb_logo.Name = "pb_logo";
            this.pb_logo.Size = new System.Drawing.Size(136, 137);
            this.pb_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_logo.TabIndex = 1;
            this.pb_logo.TabStop = false;
            // 
            // txt_search
            // 
            this.txt_search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_search.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txt_search.Location = new System.Drawing.Point(162, 162);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(287, 26);
            this.txt_search.TabIndex = 23;
            this.txt_search.Text = "search....";
            // 
            // Tip
            // 
            this.Tip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // btn_add_user
            // 
            this.btn_add_user.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add_user.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_add_user.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_add_user.Image = ((System.Drawing.Image)(resources.GetObject("btn_add_user.Image")));
            this.btn_add_user.Location = new System.Drawing.Point(275, 602);
            this.btn_add_user.Name = "btn_add_user";
            this.btn_add_user.Size = new System.Drawing.Size(84, 38);
            this.btn_add_user.TabIndex = 24;
            this.btn_add_user.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip.SetToolTip(this.btn_add_user, "Add New User");
            this.btn_add_user.UseVisualStyleBackColor = false;
            this.btn_add_user.Click += new System.EventHandler(this.btn_add_user_Click);
            // 
            // btn_update_user
            // 
            this.btn_update_user.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_update_user.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_update_user.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_update_user.Image = ((System.Drawing.Image)(resources.GetObject("btn_update_user.Image")));
            this.btn_update_user.Location = new System.Drawing.Point(365, 602);
            this.btn_update_user.Name = "btn_update_user";
            this.btn_update_user.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_update_user.Size = new System.Drawing.Size(84, 38);
            this.btn_update_user.TabIndex = 26;
            this.btn_update_user.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip.SetToolTip(this.btn_update_user, "Update User");
            this.btn_update_user.UseVisualStyleBackColor = false;
            this.btn_update_user.Click += new System.EventHandler(this.btn_update_user_Click);
            // 
            // btn_delete_user
            // 
            this.btn_delete_user.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_user.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_delete_user.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_user.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete_user.Image")));
            this.btn_delete_user.Location = new System.Drawing.Point(465, 602);
            this.btn_delete_user.Name = "btn_delete_user";
            this.btn_delete_user.Size = new System.Drawing.Size(84, 38);
            this.btn_delete_user.TabIndex = 27;
            this.btn_delete_user.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Tip.SetToolTip(this.btn_delete_user, "Delete User");
            this.btn_delete_user.UseVisualStyleBackColor = false;
            this.btn_delete_user.Click += new System.EventHandler(this.btn_delete_user_Click);
            // 
            // labtotaluser
            // 
            this.labtotaluser.AutoSize = true;
            this.labtotaluser.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labtotaluser.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labtotaluser.Location = new System.Drawing.Point(141, 606);
            this.labtotaluser.Name = "labtotaluser";
            this.labtotaluser.Size = new System.Drawing.Size(0, 23);
            this.labtotaluser.TabIndex = 32;
            // 
            // labtotaluse
            // 
            this.labtotaluse.AutoSize = true;
            this.labtotaluse.Font = new System.Drawing.Font("Tahoma", 11F);
            this.labtotaluse.ForeColor = System.Drawing.Color.Teal;
            this.labtotaluse.Location = new System.Drawing.Point(18, 602);
            this.labtotaluse.Name = "labtotaluse";
            this.labtotaluse.Size = new System.Drawing.Size(121, 23);
            this.labtotaluse.TabIndex = 31;
            this.labtotaluse.Text = "Total Users : ";
            // 
            // frm_user
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 652);
            this.Controls.Add(this.pb_logo);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.lab_heading);
            this.Controls.Add(this.labtotaluser);
            this.Controls.Add(this.labtotaluse);
            this.Controls.Add(this.btn_refresh);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_add_user);
            this.Controls.Add(this.btn_update_user);
            this.Controls.Add(this.btn_delete_user);
            this.Controls.Add(this.dgv_user);
            this.Controls.Add(this.txt_search);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_user";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_user";
            this.Load += new System.EventHandler(this.frm_user_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user)).EndInit();
            this.user_contextMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_refresh;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.Button btn_add_user;
        private System.Windows.Forms.Button btn_update_user;
        private System.Windows.Forms.Button btn_delete_user;
        private System.Windows.Forms.DataGridView dgv_user;
        private System.Windows.Forms.Label lab_heading;
        private System.Windows.Forms.PictureBox pb_logo;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.ContextMenuStrip user_contextMenu;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolTip Tip;
        private System.Windows.Forms.Label labtotaluser;
        private System.Windows.Forms.Label labtotaluse;
        private System.Windows.Forms.Button btnclose;
    }
}