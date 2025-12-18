namespace Bank_Management_System.PL
{
    partial class frm_client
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_client));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.p_view_customer = new System.Windows.Forms.Panel();
            this.labtotalclie = new System.Windows.Forms.Label();
            this.labtotalclient = new System.Windows.Forms.Label();
            this.btn_refresh = new System.Windows.Forms.Button();
            this.btn_search = new System.Windows.Forms.Button();
            this.btn_add_client = new System.Windows.Forms.Button();
            this.btn_update_client = new System.Windows.Forms.Button();
            this.btn_delete_client = new System.Windows.Forms.Button();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.dgv_customer = new System.Windows.Forms.DataGridView();
            this.customer_contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.p_customer_header = new System.Windows.Forms.Panel();
            this.btnclose = new System.Windows.Forms.Button();
            this.pb_logo = new System.Windows.Forms.PictureBox();
            this.lab_heading = new System.Windows.Forms.Label();
            this.Tip_client = new System.Windows.Forms.ToolTip(this.components);
            this.p_view_customer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customer)).BeginInit();
            this.customer_contextMenu.SuspendLayout();
            this.p_customer_header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // p_view_customer
            // 
            this.p_view_customer.AutoSize = true;
            this.p_view_customer.BackColor = System.Drawing.Color.White;
            this.p_view_customer.Controls.Add(this.labtotalclie);
            this.p_view_customer.Controls.Add(this.labtotalclient);
            this.p_view_customer.Controls.Add(this.btn_refresh);
            this.p_view_customer.Controls.Add(this.btn_search);
            this.p_view_customer.Controls.Add(this.btn_add_client);
            this.p_view_customer.Controls.Add(this.btn_update_client);
            this.p_view_customer.Controls.Add(this.btn_delete_client);
            this.p_view_customer.Controls.Add(this.txt_search);
            this.p_view_customer.Controls.Add(this.dgv_customer);
            this.p_view_customer.Location = new System.Drawing.Point(-3, 148);
            this.p_view_customer.Name = "p_view_customer";
            this.p_view_customer.Size = new System.Drawing.Size(1230, 560);
            this.p_view_customer.TabIndex = 4;
            this.p_view_customer.Paint += new System.Windows.Forms.PaintEventHandler(this.p_view_customer_Paint);
            // 
            // labtotalclie
            // 
            this.labtotalclie.AutoSize = true;
            this.labtotalclie.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labtotalclie.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labtotalclie.Location = new System.Drawing.Point(138, 476);
            this.labtotalclie.Name = "labtotalclie";
            this.labtotalclie.Size = new System.Drawing.Size(0, 23);
            this.labtotalclie.TabIndex = 22;
            // 
            // labtotalclient
            // 
            this.labtotalclient.AutoSize = true;
            this.labtotalclient.Font = new System.Drawing.Font("Tahoma", 11F);
            this.labtotalclient.ForeColor = System.Drawing.Color.Teal;
            this.labtotalclient.Location = new System.Drawing.Point(15, 472);
            this.labtotalclient.Name = "labtotalclient";
            this.labtotalclient.Size = new System.Drawing.Size(130, 23);
            this.labtotalclient.TabIndex = 21;
            this.labtotalclient.Text = "Total Clients : ";
            // 
            // btn_refresh
            // 
            this.btn_refresh.BackColor = System.Drawing.Color.Blue;
            this.btn_refresh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_refresh.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_refresh.Location = new System.Drawing.Point(927, 458);
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(102, 42);
            this.btn_refresh.TabIndex = 20;
            this.btn_refresh.Text = "Refresh";
            this.Tip_client.SetToolTip(this.btn_refresh, "Refresh the Data");
            this.btn_refresh.UseVisualStyleBackColor = false;
            this.btn_refresh.Click += new System.EventHandler(this.btn_refresh_Click);
            // 
            // btn_search
            // 
            this.btn_search.BackColor = System.Drawing.Color.Blue;
            this.btn_search.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_search.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_search.Location = new System.Drawing.Point(505, 9);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(93, 31);
            this.btn_search.TabIndex = 16;
            this.btn_search.Text = "Search";
            this.Tip_client.SetToolTip(this.btn_search, "Search");
            this.btn_search.UseVisualStyleBackColor = false;
            // 
            // btn_add_client
            // 
            this.btn_add_client.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add_client.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_add_client.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_add_client.Image = ((System.Drawing.Image)(resources.GetObject("btn_add_client.Image")));
            this.btn_add_client.Location = new System.Drawing.Point(618, 458);
            this.btn_add_client.Name = "btn_add_client";
            this.btn_add_client.Size = new System.Drawing.Size(84, 42);
            this.btn_add_client.TabIndex = 15;
            this.btn_add_client.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip_client.SetToolTip(this.btn_add_client, "Add New Customer");
            this.btn_add_client.UseVisualStyleBackColor = false;
            this.btn_add_client.Click += new System.EventHandler(this.btn_add_customer_Click);
            // 
            // btn_update_client
            // 
            this.btn_update_client.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_update_client.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_update_client.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_update_client.Image = ((System.Drawing.Image)(resources.GetObject("btn_update_client.Image")));
            this.btn_update_client.Location = new System.Drawing.Point(708, 458);
            this.btn_update_client.Name = "btn_update_client";
            this.btn_update_client.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_update_client.Size = new System.Drawing.Size(84, 42);
            this.btn_update_client.TabIndex = 16;
            this.btn_update_client.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip_client.SetToolTip(this.btn_update_client, "Update Customer");
            this.btn_update_client.UseVisualStyleBackColor = false;
            this.btn_update_client.Click += new System.EventHandler(this.btn_update_customer_Click);
            // 
            // btn_delete_client
            // 
            this.btn_delete_client.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_client.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_delete_client.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_client.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete_client.Image")));
            this.btn_delete_client.Location = new System.Drawing.Point(808, 458);
            this.btn_delete_client.Name = "btn_delete_client";
            this.btn_delete_client.Size = new System.Drawing.Size(84, 42);
            this.btn_delete_client.TabIndex = 17;
            this.btn_delete_client.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Tip_client.SetToolTip(this.btn_delete_client, "Delete Customer");
            this.btn_delete_client.UseVisualStyleBackColor = false;
            this.btn_delete_client.Click += new System.EventHandler(this.btn_delete_customer_Click);
            // 
            // txt_search
            // 
            this.txt_search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_search.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txt_search.Location = new System.Drawing.Point(186, 12);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(287, 26);
            this.txt_search.TabIndex = 12;
            this.txt_search.Text = "search....";
            this.txt_search.Click += new System.EventHandler(this.txt_search_Click);
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            this.txt_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_search_KeyPress);
            // 
            // dgv_customer
            // 
            this.dgv_customer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgv_customer.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_customer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_customer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_customer.ContextMenuStrip = this.customer_contextMenu;
            this.dgv_customer.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv_customer.Location = new System.Drawing.Point(15, 44);
            this.dgv_customer.Name = "dgv_customer";
            this.dgv_customer.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.dgv_customer.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_customer.RowTemplate.Height = 26;
            this.dgv_customer.Size = new System.Drawing.Size(1212, 400);
            this.dgv_customer.TabIndex = 0;
            this.dgv_customer.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_customer_CellContentClick);
            // 
            // customer_contextMenu
            // 
            this.customer_contextMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.customer_contextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.customer_contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.customer_contextMenu.Name = "customer_contextMenu";
            this.customer_contextMenu.Size = new System.Drawing.Size(144, 60);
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
            // 
            // p_customer_header
            // 
            this.p_customer_header.AutoSize = true;
            this.p_customer_header.BackColor = System.Drawing.Color.White;
            this.p_customer_header.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_customer_header.Controls.Add(this.btnclose);
            this.p_customer_header.Controls.Add(this.pb_logo);
            this.p_customer_header.Controls.Add(this.lab_heading);
            this.p_customer_header.ForeColor = System.Drawing.Color.Black;
            this.p_customer_header.Location = new System.Drawing.Point(0, -7);
            this.p_customer_header.Name = "p_customer_header";
            this.p_customer_header.Size = new System.Drawing.Size(1252, 165);
            this.p_customer_header.TabIndex = 3;
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(1153, 17);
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
            this.pb_logo.Size = new System.Drawing.Size(156, 130);
            this.pb_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_logo.TabIndex = 1;
            this.pb_logo.TabStop = false;
            // 
            // lab_heading
            // 
            this.lab_heading.AutoSize = true;
            this.lab_heading.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_heading.ForeColor = System.Drawing.Color.Teal;
            this.lab_heading.Location = new System.Drawing.Point(472, 15);
            this.lab_heading.Name = "lab_heading";
            this.lab_heading.Size = new System.Drawing.Size(216, 24);
            this.lab_heading.TabIndex = 0;
            this.lab_heading.Text = "Clients Management";
            // 
            // Tip_client
            // 
            this.Tip_client.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // frm_client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1226, 677);
            this.Controls.Add(this.p_view_customer);
            this.Controls.Add(this.p_customer_header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_client";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_customer";
            this.Load += new System.EventHandler(this.frm_customer_Load);
            this.p_view_customer.ResumeLayout(false);
            this.p_view_customer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customer)).EndInit();
            this.customer_contextMenu.ResumeLayout(false);
            this.p_customer_header.ResumeLayout(false);
            this.p_customer_header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel p_view_customer;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.Button btn_add_client;
        private System.Windows.Forms.Button btn_update_client;
        private System.Windows.Forms.Button btn_delete_client;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.DataGridView dgv_customer;
        private System.Windows.Forms.Panel p_customer_header;
        private System.Windows.Forms.PictureBox pb_logo;
        private System.Windows.Forms.Label lab_heading;
        private System.Windows.Forms.Button btn_refresh;
        private System.Windows.Forms.ToolTip Tip_client;
        private System.Windows.Forms.ContextMenuStrip customer_contextMenu;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.Label labtotalclie;
        private System.Windows.Forms.Label labtotalclient;
        private System.Windows.Forms.Button btnclose;
    }
}