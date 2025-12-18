using Bank_Management_System.BLL;
using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System.PL
{
    public partial class frm_account : Form
    {
        public frm_account()
        {
            InitializeComponent();
        }
        enum ensearchMode { Hide, NotHide }
        ensearchMode searchMode;
        account account;
        private void _refresh()
        {
            dgv_account.DataSource=account.Getallaccounts();
            dgv_account.Columns["clientid"].Visible=false;
            dgv_account.Columns["client_Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            labtotalaccount.Text=account.GetAccountCount().ToString();
        }
        private void _Delete()
        {
            if (account.DeleteAccount())
            {       
                _refresh();
                MessageBox.Show("Account Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Failed to delete Account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void txt_search_MouseClick(object sender, MouseEventArgs e)
        {
               
            txt_search.Clear();
                
        }

        private void frm_account_Load(object sender, EventArgs e)
        {
            _refresh();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            //frm_dashboard f=new frm_dashboard();
            //f.Show();

        }


        private void btn_add_account_Click(object sender, EventArgs e)
        {
            frm_addaccount f = new frm_addaccount(-1);  
            f.Show();
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            _refresh();
        }

        private void btn_delete_account_Click(object sender, EventArgs e)
        {
            int id = -1;
            account = new account();
            id =(int)dgv_account.CurrentRow.Cells["accountID"].Value;
            if (id != -1)
            {
                if (MessageBox.Show("Are you sure you want to delete this Account ", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    account.ID = id;
                    _Delete();
                   
                    return;
                }
            }
            else
                MessageBox.Show("Please Select the Account to delete", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btn_update_account_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_account.CurrentRow.Cells["accountID"].Value;
            frm_addaccount frm = new frm_addaccount(id);
            frm.Show();

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_account.CurrentRow.Cells["accountID"].Value;
            frm_addaccount frm = new frm_addaccount(id);
            frm.Show();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_account.CurrentRow.Cells["accountID"].Value;
            if (id != -1)
            {
                if (MessageBox.Show("Are you sure you want to delete this Account ", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    account.ID = id;
                    _Delete();
                   
                    return;
                }
            }
            else
                MessageBox.Show("Please Select the Account to delete", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        
    }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {

          dgv_account.DataSource=account.SearchAccount(txt_search.Text);
        }

        private void txt_search_MouseDown(object sender, MouseEventArgs e)
        {
            txt_search.Clear();
        }
    }
}
