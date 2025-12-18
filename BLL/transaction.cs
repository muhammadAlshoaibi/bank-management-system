using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Bank_Management_System.Data_Access_Layer;

namespace Bank_Management_System.BLL
{
    internal class transaction
    {
        public int ID { get; set; }
        public int ClientID { get; set; }
        public string Type { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string TransferFrom { get; set; } 
        public string TransferTo { get; set; }
         public int UserID {  get; set; }
        public transaction() {
            this.ID = 0;
            this.ClientID = 0;
            
        } 
        public transaction(int iD, int accountID, string type, decimal amount, string transferFrom, string transferTo, int userID)
        {
            ID = iD;
            ClientID = accountID;
            Type = type;
            Amount = amount;
            TransferFrom = transferFrom;
            TransferTo = transferTo;
            UserID = userID;
        }
        public bool AddNewTransaction()
        {
            return transactionDA.AddNewTransaction(this.ClientID,this.Type,this.Amount,this.TransferFrom,this.TransferTo,this.UserID)>0;
        }
        public bool UpdateBalancePlus()
        {
            return transactionDA.UpdateAccountBalance(this.TransferTo, this.Amount);
        }

        public bool Deposit()
        {
            return transactionDA.Deposit(this.TransferFrom, this.ClientID, this.Amount, this.UserID);
        }

        public bool WithDraw()
        {
            return transactionDA.WithDraw(this.TransferFrom, this.ClientID, this.Amount, this.UserID);
        }

        public static DataTable GetAllTransactions()
        {
            return transactionDA.GetAllTransaction();
        }


    }
}
