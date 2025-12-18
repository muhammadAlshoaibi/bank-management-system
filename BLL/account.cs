using Bank_Management_System.Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System.BLL
{
    internal class account
    {
        public enum enmode
        {
            AddNew,
            Update
        }
        enmode mode;
        public int ID {  get; set; }
        public int ClientID { get; set; }
        public string AccountNumber { get; set; }
        public string Type { get; set; } 
        public string Status { get; set; }
        public decimal Balance {  get; set; }
        public string Password { get; set; }

        public account() {
        this.ID = -1;
        this.ClientID = -1;
            this.AccountNumber = "";
            this.Type = "";
            this.Status = "";
            this.Balance = 0;
            this.Password= "";
            
            mode=enmode.AddNew;
        }
        private account(int id,int clientid,string accountNumber,string type,string status,decimal balance,string password)
        { 
            this.ID = id;
            this.ClientID = clientid;
            this.AccountNumber = accountNumber;
            this.Type = type;
            this.Status = status;
            this.Balance = balance;
            this.Password = password;
            mode=enmode.Update;
        }
        public static account FindAccount(int id)
        {
            int clientid = -1;
            decimal balance = 0;
            string accountNumber = "",
                 type = "",
                 status = "",
                 password = "";
            if (accountDA.GetAccountInfoByID(id,ref type,ref status,ref clientid,ref accountNumber,ref balance,ref password))
            {
                return new account(id,clientid,accountNumber,type,status,balance,password);
            }else
                return null;
        }
        public static account FindAccountByAccountNumber(string accountnumber)
        {
            int clientid= -1,id = -1;
            decimal balance = 0;
            string 
                 type = "",
                 status = "",
                 password = "";
            if (accountDA.GetAccountInfoByAccountNumber (accountnumber, ref type, ref status, ref clientid, ref id, ref balance, ref password))
            {
                return new account(id, clientid, accountnumber, type, status, balance, password);
            }
            else
                return null;
        }
        public static DataTable Getallaccounts()
        {
            return accountDA.GetAllAccount();
        }
        public DataTable Getclientaccount()
        {
         
            return accountDA.GetClientAccount(this.ClientID);
        }
        public static int GetAccountCount()
        {
            return accountDA.GetAccountCount();
        }
        private bool _AddNewAccount()
        {
            
         this.ID= accountDA.AddNewAccount(this.Type,this.Status,this.ClientID,this.AccountNumber,this.Balance,this.Password);
        
            return this.ID > 0;
        }
        private bool _UpdateAccount()
        {
           return accountDA.UpdateAccount(this.ID,this.Type, this.Status, this.ClientID, this.AccountNumber, this.Balance, this.Password);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enmode.AddNew:
                    if (_AddNewAccount())
                    {
                        mode = enmode.Update;
                        return true;
                    }else
                        return false;
                    case enmode.Update:
                    return _UpdateAccount();
                    default:return false;
            }
        }
        public bool DeleteAccount()
        {
            return accountDA.DeleteAccount(this.ID);
        }

        public static DataTable SearchAccount(string search)
        {
            return accountDA.SearchAccount(search);
        }

    }
}
