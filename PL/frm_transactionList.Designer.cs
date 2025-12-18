namespace Bank_Management_System.Data_Access_Layer
{
    partial class frm_transactionList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_transactionList));
            this.dgvTransactionList = new System.Windows.Forms.DataGridView();
            this.labtotaltransaction = new System.Windows.Forms.Label();
            this.labtotalclient = new System.Windows.Forms.Label();
            this.btn_refresh = new System.Windows.Forms.Button();
            this.btn_update_transaction = new System.Windows.Forms.Button();
            this.btn_delete_transaction = new System.Windows.Forms.Button();
            this.transaction_contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Tip_transaction = new System.Windows.Forms.ToolTip(this.components);
            this.pbSearchFrom = new System.Windows.Forms.PictureBox();
            this.lab_heading = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.p_customer_header = new System.Windows.Forms.Panel();
            this.btnclose = new System.Windows.Forms.Button();
            this.pb_logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionList)).BeginInit();
            this.transaction_contextMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSearchFrom)).BeginInit();
            this.p_customer_header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTransactionList
            // 
            this.dgvTransactionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactionList.BackgroundColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTransactionList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTransactionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTransactionList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTransactionList.Location = new System.Drawing.Point(28, 175);
            this.dgvTransactionList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTransactionList.Name = "dgvTransactionList";
            this.dgvTransactionList.RowHeadersWidth = 51;
            this.dgvTransactionList.Size = new System.Drawing.Size(944, 366);
            this.dgvTransactionList.TabIndex = 20;
            // 
            // labtotaltransaction
            // 
            this.labtotaltransaction.AutoSize = true;
            this.labtotaltransaction.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labtotaltransaction.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labtotaltransaction.Location = new System.Drawing.Point(217, 566);
            this.labtotaltransaction.Name = "labtotaltransaction";
            this.labtotaltransaction.Size = new System.Drawing.Size(0, 23);
            this.labtotaltransaction.TabIndex = 29;
            // 
            // labtotalclient
            // 
            this.labtotalclient.AutoSize = true;
            this.labtotalclient.Font = new System.Drawing.Font("Tahoma", 11F);
            this.labtotalclient.ForeColor = System.Drawing.Color.Teal;
            this.labtotalclient.Location = new System.Drawing.Point(24, 566);
            this.labtotalclient.Name = "labtotalclient";
            this.labtotalclient.Size = new System.Drawing.Size(193, 23);
            this.labtotalclient.TabIndex = 28;
            this.labtotalclient.Text = "Total  Transactions  : ";
            // 
            // btn_refresh
            // 
            this.btn_refresh.BackColor = System.Drawing.Color.Blue;
            this.btn_refresh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_refresh.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_refresh.Location = new System.Drawing.Point(797, 557);
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(102, 42);
            this.btn_refresh.TabIndex = 27;
            this.btn_refresh.Text = "Refresh";
            this.Tip_transaction.SetToolTip(this.btn_refresh, "Refresh the Data");
            this.btn_refresh.UseVisualStyleBackColor = false;
            // 
            // btn_update_transaction
            // 
            this.btn_update_transaction.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_update_transaction.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_update_transaction.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_update_transaction.Image = ((System.Drawing.Image)(resources.GetObject("btn_update_transaction.Image")));
            this.btn_update_transaction.Location = new System.Drawing.Point(578, 557);
            this.btn_update_transaction.Name = "btn_update_transaction";
            this.btn_update_transaction.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_update_transaction.Size = new System.Drawing.Size(84, 42);
            this.btn_update_transaction.TabIndex = 24;
            this.btn_update_transaction.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Tip_transaction.SetToolTip(this.btn_update_transaction, "Update Transaction");
            this.btn_update_transaction.UseVisualStyleBackColor = false;
            // 
            // btn_delete_transaction
            // 
            this.btn_delete_transaction.BackColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_transaction.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btn_delete_transaction.ForeColor = System.Drawing.Color.GhostWhite;
            this.btn_delete_transaction.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete_transaction.Image")));
            this.btn_delete_transaction.Location = new System.Drawing.Point(678, 557);
            this.btn_delete_transaction.Name = "btn_delete_transaction";
            this.btn_delete_transaction.Size = new System.Drawing.Size(84, 42);
            this.btn_delete_transaction.TabIndex = 25;
            this.btn_delete_transaction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Tip_transaction.SetToolTip(this.btn_delete_transaction, "Delete Customer");
            this.btn_delete_transaction.UseVisualStyleBackColor = false;
            // 
            // transaction_contextMenu
            // 
            this.transaction_contextMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.transaction_contextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.transaction_contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.transaction_contextMenu.Name = "customer_contextMenu";
            this.transaction_contextMenu.Size = new System.Drawing.Size(144, 60);
            // 
            // updateToolStripMenuItem
            // 
            this.updateToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("updateToolStripMenuItem.Image")));
            this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            this.updateToolStripMenuItem.Size = new System.Drawing.Size(143, 28);
            this.updateToolStripMenuItem.Text = "Update";
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(143, 28);
            this.deleteToolStripMenuItem.Text = "Delete";
            // 
            // Tip_transaction
            // 
            this.Tip_transaction.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // pbSearchFrom
            // 
            this.pbSearchFrom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbSearchFrom.Image = ((System.Drawing.Image)(resources.GetObject("pbSearchFrom.Image")));
            this.pbSearchFrom.Location = new System.Drawing.Point(488, 134);
            this.pbSearchFrom.Margin = new System.Windows.Forms.Padding(4);
            this.pbSearchFrom.Name = "pbSearchFrom";
            this.pbSearchFrom.Size = new System.Drawing.Size(48, 33);
            this.pbSearchFrom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbSearchFrom.TabIndex = 167;
            this.pbSearchFrom.TabStop = false;
            this.Tip_transaction.SetToolTip(this.pbSearchFrom, "Search");
            // 
            // lab_heading
            // 
            this.lab_heading.AutoSize = true;
            this.lab_heading.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_heading.ForeColor = System.Drawing.Color.Teal;
            this.lab_heading.Location = new System.Drawing.Point(455, 12);
            this.lab_heading.Name = "lab_heading";
            this.lab_heading.Size = new System.Drawing.Size(169, 24);
            this.lab_heading.TabIndex = 30;
            this.lab_heading.Text = "Transaction List";
            // 
            // txt_search
            // 
            this.txt_search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_search.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txt_search.Location = new System.Drawing.Point(192, 137);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(287, 26);
            this.txt_search.TabIndex = 31;
            this.txt_search.Text = "search....";
            // 
            // p_customer_header
            // 
            this.p_customer_header.AutoSize = true;
            this.p_customer_header.BackColor = System.Drawing.Color.White;
            this.p_customer_header.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_customer_header.Controls.Add(this.btnclose);
            this.p_customer_header.Controls.Add(this.pb_logo);
            this.p_customer_header.Controls.Add(this.lab_heading);
            this.p_customer_header.Location = new System.Drawing.Point(-1, -4);
            this.p_customer_header.Name = "p_customer_header";
            this.p_customer_header.Size = new System.Drawing.Size(1343, 118);
            this.p_customer_header.TabIndex = 33;
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Red;
            this.btnclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(1036, 14);
            this.btnclose.Margin = new System.Windows.Forms.Padding(2);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(61, 40);
            this.btnclose.TabIndex = 144;
            this.btnclose.TabStop = false;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // pb_logo
            // 
            this.pb_logo.Image = ((System.Drawing.Image)(resources.GetObject("pb_logo.Image")));
            this.pb_logo.Location = new System.Drawing.Point(3, 14);
            this.pb_logo.Name = "pb_logo";
            this.pb_logo.Size = new System.Drawing.Size(152, 99);
            this.pb_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_logo.TabIndex = 1;
            this.pb_logo.TabStop = false;
            // 
            // frm_transactionList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1117, 629);
            this.Controls.Add(this.pbSearchFrom);
            this.Controls.Add(this.p_customer_header);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.labtotaltransaction);
            this.Controls.Add(this.labtotalclient);
            this.Controls.Add(this.btn_refresh);
            this.Controls.Add(this.btn_update_transaction);
            this.Controls.Add(this.btn_delete_transaction);
            this.Controls.Add(this.dgvTransactionList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_transactionList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_transactionList";
            this.Load += new System.EventHandler(this.frm_transactionList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionList)).EndInit();
            this.transaction_contextMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbSearchFrom)).EndInit();
            this.p_customer_header.ResumeLayout(false);
            this.p_customer_header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTransactionList;
        private System.Windows.Forms.Label labtotaltransaction;
        private System.Windows.Forms.Label labtotalclient;
        private System.Windows.Forms.Button btn_refresh;
        private System.Windows.Forms.ToolTip Tip_transaction;
        private System.Windows.Forms.Button btn_update_transaction;
        private System.Windows.Forms.Button btn_delete_transaction;
        private System.Windows.Forms.ContextMenuStrip transaction_contextMenu;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.Label lab_heading;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Panel p_customer_header;
        private System.Windows.Forms.PictureBox pb_logo;
        private System.Windows.Forms.PictureBox pbSearchFrom;
        private System.Windows.Forms.Button btnclose;
    }
}