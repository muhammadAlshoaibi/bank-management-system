using Bank_Management_System.Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System.BLL
{
    internal class transfer
    {
        public int ID {  get; set; }
        public int FromAccountID { get; set; }
        public int ToAccountID { get; set; }
        public decimal Amount { get; set; }

        public int UserID {  get; set; }
            
        public transfer() {
        this.ID = 0;
            this.FromAccountID = 0;
            this.ToAccountID = 0;
            this.Amount = 0;
            this.UserID = 0;
        }

        public transfer(int iD, int fromAccountID, int toAccountID, decimal amount, int userID)
        {
            ID = iD;
            FromAccountID = fromAccountID;
            ToAccountID = toAccountID;
            Amount = amount;
            UserID = userID;
        }

        public static transfer FindTransfer(int id)
        {
           decimal amount = 0;
            int fromAccountID=0, toAccountID=0,  userID = 0;
            if (transferDA.GetTransferByID(id,ref fromAccountID,ref toAccountID,ref amount,ref userID))
            {
                return new transfer(id,fromAccountID,toAccountID,amount,userID);
            }else
                return null;

        }

        public bool _AddNewTransfer()
        {
            return transferDA.AddNewTransfer(this.FromAccountID,this.ToAccountID,this.Amount,this.UserID);
        }
        public bool _UpdateTransfer()
        {
            return transferDA.UpdateTransfer(this.ID,this.FromAccountID,this.ToAccountID,this.Amount, this.UserID);
        }

        public bool DeleteTransfer()
        {
            return transferDA.DeleteTransfer(this.ID);
        }

        public static DataTable GetAllTransfers()
        {
            return transferDA.GetALlTransfers();
        }

        public static int GetTransfersCount()
        {
            return transferDA.GetALlTransfersCount();
        }

        public bool UpdateBalanceMines()
        {     
            return transferDA.UpdateBalanceMines(this.FromAccountID, this.Amount);
        }


    }
}
