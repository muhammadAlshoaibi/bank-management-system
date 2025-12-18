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
    public partial class frm_withdraw : Form
    {
        public frm_withdraw()
        {
            InitializeComponent();
        }
        private account account;
        private client client;
        public void RefreshClientInfo()
        {
            account = account.FindAccountByAccountNumber(tbAccountNumber.Text);
            client = client.Find(account.ClientID);
            if (client != null && account != null)
            {

                lblFullName.Text = client.Fname + " " + client.Lname;
                lblClientID.Text = account.ClientID.ToString();
                lblBalance.Text = account.Balance.ToString();
            }
            else
            {
                MessageBox.Show("The Account is Not Exists ,Please try enter the Account Number");
            }
        }

        private bool _SaveTransaction()
        {
            transaction transaction = new transaction();
            transaction.TransferFrom = tbAccountNumber.Text;
            transaction.ClientID = account.ClientID;
            transaction.Amount = decimal.Parse(tbWithDrawAmount.Text);
            transaction.Type = "Withdraw";
            transaction.UserID = 1;

            if (transaction.WithDraw())
            {
                //MessageBox.Show("Deposit Added succeffuly");
                return true;
            }
            else
                return false;
            //MessageBox.Show("Not Deposit Added succeffuly");


        }
        public void ClearClientInfolbls()
        {
            lblClientID.Text = string.Empty;
            lblBalance.Text = string.Empty;
            lblFullName.Text = string.Empty;
        }

        private void frm_withdraw_Load(object sender, EventArgs e)
        {

        }

        private void pbClear_Click(object sender, EventArgs e)
        {
            tbAccountNumber.Text = string.Empty;
            tbWithDrawAmount.Text = string.Empty;
            ClearClientInfolbls();
        }

        private void pbSaveWithdraw_Click(object sender, EventArgs e)
        {
            Decimal Amount=0;
            bool s= Decimal.TryParse(tbWithDrawAmount.Text,out Amount);
            if (s)
            {

                if (Amount > account.Balance)
                {
                    MessageBox.Show("The Amount To Withdraw [" + Amount + "] exceeded the amount [" + account.Balance + "] for " + tbAccountNumber.Text + " Account", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                if (MessageBox.Show("Are you sure you want to Withdraw " + tbWithDrawAmount.Text + " From " + tbAccountNumber.Text + " Account",
                            "Confirm Withdraw", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (_SaveTransaction())
                    {
                        RefreshClientInfo();
                        MessageBox.Show("Amount Withdrawed Successfully\nNew Amount is [" + (account.Balance) + "]");
                    }
                    else
                    {
                        MessageBox.Show("Amount was not WithDraw.");
                    }

                }
            }else
                MessageBox.Show("Please enter the Amount to WithDraw.");
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            RefreshClientInfo();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
