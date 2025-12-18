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
    public partial class frm_deposit : Form
    {
        public frm_deposit()
        {
            InitializeComponent();
        }
        private account account;
        private client client;


        public void RefreshClientInfo()
        {
          
            account = account.FindAccountByAccountNumber(tbAccountNumber.Text);
            client = client.Find(account.ClientID);
            if (client != null && account!=null)
            {
            
            lblFullName.Text = client.Fname+" "+client.Lname;
            lblClientID.Text =account.ClientID.ToString();
            lblBalance.Text =account.Balance.ToString();
            }
            else
            {
                MessageBox.Show("The Account is Not Exists");
            }
        }
        private bool _SaveTransaction()
        {
            transaction transaction = new transaction();
            transaction.TransferFrom = tbAccountNumber.Text;
            transaction.ClientID = account.ClientID;
            transaction.Amount =decimal.Parse(tbDepositAmount.Text);
            transaction.Type = "Transfer";
            transaction.UserID = 1;

            if (transaction.Deposit())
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
        private void pbSearch_Click(object sender, EventArgs e)
        {
                RefreshClientInfo();
        }

        private void pbSaveDeposit_Click(object sender, EventArgs e)
        {

            Decimal Amount = Decimal.Parse(tbDepositAmount.Text);

            if (MessageBox.Show("Are you sure you want to Deposit " + tbDepositAmount.Text + " To " + tbAccountNumber.Text + " Account",
              "Confirm Deposit", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (_SaveTransaction())
                {
                    RefreshClientInfo();
                    MessageBox.Show("Amount Deposited Successfully\nNew Amount is [" + (account.Balance + Amount) + "]");
                }
                else
                {
                    MessageBox.Show("Amount was not Deposited.");
                }

            }
        }

        private void pbClear_Click(object sender, EventArgs e)
        {
            tbAccountNumber.Text = string.Empty;
            tbDepositAmount.Text = string.Empty;
            ClearClientInfolbls();
    }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
