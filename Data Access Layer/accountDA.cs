using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System.Data_Access_Layer
{
    internal class accountDA
    {
        public accountDA() { }

        public accountDA(int id) { }
        public static bool GetAccountInfoByID(int AccountID, ref string AccountType, ref string AccountStatus, ref int ClientID,
           ref string AccountNumber, ref decimal Balance, ref string password)
        {
            Data_access da = new Data_access();
            DataTable dt = new DataTable();
            string query = "select * from accounts where accountid=@accountid";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@accountid",AccountID)
            };
            dt = da.ExecuteReader(query, param);
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ClientID = (int)dr["clientid"];
                    AccountNumber = (string)dr["accountNumber"];
                    AccountType = (string)dr["type"];
                    AccountStatus = (string)dr["status"];
                    Balance = (decimal)dr["balance"];
                    password = (string)dr["password"];

                }
                return true;
            }
            else
                return false;
        }


        public static bool GetAccountInfoByAccountNumber(string Accountnumber, ref string AccountType, ref string AccountStatus, ref int ClientID,
        ref int id, ref decimal Balance, ref string password)
        {
            Data_access da = new Data_access();
            DataTable dt = new DataTable();
            string query = "select * from accounts where AccountNumber=@accountnumber";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@accountnumber",Accountnumber)
            };
            dt = da.ExecuteReader(query, param);
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ClientID = (int)dr["clientid"];
                    id = (int)dr["accountid"];
                    AccountType = (string)dr["type"];
                    AccountStatus = (string)dr["status"];
                    Balance = (decimal)dr["balance"];
                    password = (string)dr["password"];

                }
                return true;
            }
            else
                return false;
        }
        public static int AddNewAccount(string Type, string Status, int ClientID,
           string AccountNumber, decimal Balance, string password)
        {
            Data_access da = new Data_access();
            int accountid = -1;
            string query = @"INSERT INTO Accounts ([ClientID],[AccountNumber],[Type],[Status],[Balance],[Password])
                             VALUES (@ClientID,@accountNumber,@type, @status, @Balance,@password);
                             SELECT SCOPE_IDENTITY();";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@ClientID", ClientID),
                new SqlParameter("@accountNumber", AccountNumber),
                new SqlParameter("@type", Type),
                new SqlParameter("@status", Status),
                new SqlParameter("@Balance", Balance),
                new SqlParameter("@password", password)
            };
            object result = da.ExecuteScalar(query, param);
            if (result != null && int.TryParse(result.ToString(), out int insertid))
            {
                accountid = insertid;
            }
            return accountid;
        }

        //Update Account
        public static bool UpdateAccount(int id, string Type, string Status, int ClientID,
           string AccountNumber, decimal Balance, string password)
        {
            Data_access da = new Data_access();
            int rowaffacted = 0;
            string query = @"UPDATE Accounts 
                            SET    ClientID = @ClientID,
                                 AccountNumber = @accountNumber,
                                Type = @type,
                                status = @status,
                                Balance = @Balance,
                                password = @password
                            WHERE AccountID = @AccountID";

            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@AccountID", id),
                new SqlParameter("@ClientID", ClientID),
                new SqlParameter("@accountNumber", AccountNumber),
                new SqlParameter("@type", Type),
                new SqlParameter("@status", Status),
                new SqlParameter("@Balance", Balance),
                new SqlParameter("@password", password)
            };
            rowaffacted = da.ExecuteNonQuery(query, param);
            return rowaffacted > 0;
        }

        public static bool DeleteAccount(int AccountID)
        {
            Data_access da = new Data_access();
            int rowaffacted = 0;
            string query = "Delete from accounts where accountid=@accountid";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@accountid",AccountID)
            };
            rowaffacted= da.ExecuteNonQuery(query, param);

          return (rowaffacted > 0);
        }

        public static DataTable GetAllAccount()
        {        
            Data_access da=new Data_access();
            string query = "SELECT c.FirstName +' '+ c.LastName as client_Name,a.* FROM     Accounts a  JOIN  Clients c on a.ClientID = c.ClientID";
            return da.ExecuteReader(query, null);
        }
        public static DataTable GetClientAccount(int clientID)
        {
            Data_access da = new Data_access();
            
            string query = "select * from accounts where clientid=@clientid";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@clientid",clientID)
            };
             return da.ExecuteReader(query, param);
        }
        public static int GetAccountCount()
        {
            Data_access da = new Data_access();
            string query = "select count(accountid) from accounts";
            int accountcount=(int)da.ExecuteScalar(query, null);
            
            return accountcount;
        }
        public static DataTable SearchAccount(string search)
        {
            Data_access da = new Data_access();
            string query = "select * from accounts where clientID like @search or type like @search or" +
                " AccountNumber like @search or status like @search or Balance like @search or creationDate like @search";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@search","%"+search+"%") };

            return da.ExecuteReader(query, param);

        }


    }
}
