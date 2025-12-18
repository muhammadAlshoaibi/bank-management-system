using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bank_Management_System.BLL;
namespace Bank_Management_System.PL
{
    public partial class frm_transfer : Form
    {
        public frm_transfer()
        {
            InitializeComponent();
        }
        private account fromaccount;
        private account account_to;
        private client client;

        private void ClearSourceClientInfolbls()
        {
            lblFromClientID.Text = string.Empty;
            lblFromBalance.Text = string.Empty;
            lblFromFullName.Text = string.Empty;
        }

        private void ClearDestinationClientInfolbls()
        {
            lblToClientID.Text = string.Empty;
            lblToBalance.Text = string.Empty;
            lblToFullName.Text = string.Empty;
        }  
        private void RefreshSourceClientInfo()
        {
              client clientsender;
          
         fromaccount = account.FindAccountByAccountNumber(tbFromAccountNumber.Text);
     

            if (fromaccount != null)
            {
                if (fromaccount.ClientID.ToString() == lblToClientID.Text)
                {
                    MessageBox.Show("Client with this AccountNumber Already Exist in Destination Account");
                    return;
                }
             clientsender = client.Find(fromaccount.ClientID);
            lblFromClientID.Text = fromaccount.ClientID.ToString();
            lblFromFullName.Text = clientsender.Fname + " " + clientsender.Lname;
            lblFromBalance.Text = fromaccount.Balance.ToString();
               
            }
            else
            {
                MessageBox.Show("The Account Number is not Exists ");
            }
        }

        private void RefreshDestinationClientInfo()
        {
            account_to = account.FindAccountByAccountNumber(tbToAccountNumber.Text);
            client = client.Find(account_to.ClientID);
         

            if (account_to != null)
            {
                if (account_to.ClientID.ToString() == lblFromClientID.Text)
                {
                    MessageBox.Show("Client with this AccountNumber Already Exist in Source Account");
                    return;
                }
             lblToClientID.Text = account_to.ClientID.ToString();
            lblToFullName.Text = client.Fname + " " + client.Lname;
            lblToBalance.Text = account_to.Balance.ToString();

            }
            else
            {
                MessageBox.Show("The Account Number is not Exists ");
            }
        }

        private bool _SaveTransfer()
        {
            transfer transfer = new transfer();
            transfer.FromAccountID = int.Parse(tbFromAccountNumber.Text);
            transfer.ToAccountID = int.Parse(tbToAccountNumber.Text);
            transfer.Amount = decimal.Parse(tbTransferAmount.Text);
            transfer.UserID = 1;
            if (transfer._AddNewTransfer() && transfer.UpdateBalanceMines() && _SaveTransaction())
            {
                return true;
                //MessageBox.Show("Transfer Added succeffuly");
            }
            else
                return false;
               // MessageBox.Show("Not Transfer Added succeffuly");

        }

        private bool _SaveTransaction()
        {   
            transaction transaction = new transaction();
            transaction.TransferFrom = tbFromAccountNumber.Text;
            transaction.ClientID = fromaccount.ClientID;
            transaction.TransferTo = tbToAccountNumber.Text;
            transaction.Amount = transaction.Amount;
            transaction.Type ="Transfer";
            transaction.UserID = 1;

            if (transaction.AddNewTransaction() && transaction.UpdateBalancePlus())
            {
                //MessageBox.Show("Transacton Added succeffuly");
                return true;
            }
            else
                return false;
               // MessageBox.Show("Not Transaction Added succeffuly");


        }

        private void pbSearchFrom_Click(object sender, EventArgs e)
        {
            RefreshSourceClientInfo();
           
        }

        private void pbSearchTo_Click(object sender, EventArgs e)
        {
          RefreshDestinationClientInfo();

        }

        private void pbSave_Click(object sender, EventArgs e)
        {
            if (fromaccount != null && account_to != null)
            {
                Decimal Amount;
                bool success = Decimal.TryParse(tbTransferAmount.Text, out Amount);
                if (success)
                {  if (Amount > fromaccount.Balance)
                        { MessageBox.Show("The Amount To Transfer [" + Amount + "] exceeded the amount [" + fromaccount.Balance + "] for " + 
                            tbFromAccountNumber.Text + " Account", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }else
                    if (MessageBox.Show("Are you sure you want to Transfer " + tbTransferAmount.Text + " From " + tbFromAccountNumber.Text + " To " + tbToAccountNumber.Text + " Account",
                        "Confirm Deposit", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                      
                       
                        if (_SaveTransfer())
                        {
                            _SaveTransaction();
                            RefreshSourceClientInfo();
                            RefreshDestinationClientInfo();
                            MessageBox.Show(@"Amount Transfered Successfully" + "\n" + "New Amount for Account " + tbFromAccountNumber.Text + " is [" + (fromaccount.Balance) + "]\n " +
                                "New Amount for Account " + tbToAccountNumber.Text + " is [" + (account_to.Balance) + "]");
                        }
                    }
                }
              
            }  else
                {
                    MessageBox.Show("The entry is invalid");
                }

        }

        private void tbFromAccountNumber_TextChanged(object sender, EventArgs e)
        {
            //if (lblFromClientID.Text == "")
            //{
            //    ClearSourceClientInfolbls();
            //    RefreshSourceClientInfo();
            //}
            //else
            //{
            //    ClearSourceClientInfolbls();
              
            //}
    
        }

        private void tbToAccountNumber_TextChanged(object sender, EventArgs e)
        {
        //if (lblToClientID.Text == "")
        //    {
        //        ClearDestinationClientInfolbls();
        //        RefreshDestinationClientInfo();
        //    }
        //    else
        //    {
        //        ClearDestinationClientInfolbls();
               
        //    }
        }

        private void pbClear_Click(object sender, EventArgs e)
        {
            tbFromAccountNumber.Text = string.Empty;
            ClearSourceClientInfolbls();
           

            tbToAccountNumber.Text = string.Empty;
            ClearDestinationClientInfolbls();
           

            tbTransferAmount.Text = string.Empty;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
