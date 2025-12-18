using Bank_Management_System.BLL;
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
    public partial class frm_addaccount : Form
    {
        private account account;
        private int id = 0;
        public enum enmode
        {
            AddNew = 0, Update = 1
        }
        enmode mode;
        public frm_addaccount(int id)
        {
            InitializeComponent();
            this.id = id;
            if (id == -1)
                mode = enmode.AddNew;
            else
                mode = enmode.Update;
        }
        private void _fillaccountTypecombobox()
        {
            string[] accountType = { "Saving", "Current", "Deposit" };

            cmb_account_type.Items.AddRange(accountType);                           
        }
        private void _fillaccountstatuscombobox()
        {
            string[] accountstatus = {"Active", "InActive", "SUSPENDED","Blocked","Closed"};
            cmb_accountstatus.Items.AddRange(accountstatus);
        }
        private void _fillclientnamecombobox()
        {
 
            cmb_client_name.DataSource = client.Getcustomclient();
            cmb_client_name.DisplayMember = "Name";
            cmb_client_name.ValueMember = "clientid";
        }
        private void _loadData()
        {

            _fillaccountstatuscombobox();
            _fillaccountTypecombobox();
            _fillclientnamecombobox();

            if (mode == enmode.AddNew)
            {
                account = new account();
                return;
            }
            account = account.FindAccount(id);
            if (account == null)
            {
                MessageBox.Show("this Form will be closed because not Find the Account" + id, "not find", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
                return;
            }
            btnAdd.Text = "Update";
            labtitle.Text = "Update Account";
            cmb_client_name.SelectedValue = account.ClientID;
            txtaccount_number.Text=account.AccountNumber;
            cmb_account_type.SelectedItem =account.Type;
            cmb_accountstatus.SelectedItem =account.Status;
            txtbalance.Text =account.Balance.ToString();
            txtpassword.Text = account.Password;
        }

 

        private void _addaccount()
        {
             account.ClientID=(int)cmb_client_name.SelectedValue;
            account.AccountNumber = txtaccount_number.Text;
             account.Type=(string)cmb_account_type.SelectedItem;
            account.Status=(string)cmb_accountstatus.SelectedItem;
            account.Balance =decimal.Parse(txtbalance.Text);
            account.Password = txtpassword.Text;
            if (account.Save())
            {
                    MessageBox.Show("Data Saved successfully");
                }
                else
                    MessageBox.Show(" Data is Not Saved successfully");
        }
        private void txt_account_num_TextChanged(object sender, EventArgs e)
        {

        }

        private void l_accstatus_Click(object sender, EventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_addaccount_Load(object sender, EventArgs e)
        {
            _loadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _addaccount();

        }
    }
}
