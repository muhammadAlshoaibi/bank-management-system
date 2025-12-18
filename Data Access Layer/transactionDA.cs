using Bank_Management_System.BLL;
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
    internal class transactionDA
    {
        public transactionDA() { }

        public static bool GetTrasactionByID(int id, ref int accountid, ref int userid, ref string type,
            ref decimal amount, ref string transferfrom, ref string transferto)
        {
            Data_access da = new Data_access();
            DataTable dt = new DataTable();
            string query = "select * from transactions where transactionid=@transactionid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@transactionid", id)
            };
            dt = da.ExecuteReader(query, param);
            if (dt.Rows.Count > 0)
            {


                foreach (DataRow dr in dt.Rows)
                {
                    accountid = (int)dr["accountid"];
                    userid = (int)dr["userid"];
                    type = (string)dr["transactionType"];
                    amount = (decimal)dr["amount"];
                    transferfrom = (string)dr["transferFrom"];
                    transferto = (string)dr["transferTo"];
                }
                return true;
            }
            else
                return false;
        }

        public static int AddNewTransaction(int accountID, string type, decimal amount, string transferFrom, string transferTo, int userID)
        {
            Data_access da = new Data_access();
            int id = -1;
            string query = @"INSERT INTO [Transactions] ([ClientID],[Amount],[TransactionType],[TransferFrom],[TransferTo],[CreatedBy])" +
                "Values(@accountid,@amount,@transactiontype,@transferfrom,@transferto,@userid)";

            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@accountid",accountID),
                new SqlParameter("@amount",amount),
                new SqlParameter("@transactiontype",type),
                new SqlParameter("@transferfrom",transferFrom),
                new SqlParameter("@transferto",transferTo),
                new SqlParameter("@userid",userID)};
                object result=da.ExecuteNonQuery(query, param);
            if (result != null && int.TryParse(result.ToString(), out int insertid))
            {
                id = insertid;
            }
            return id;
        }

        public static bool UpdateTransaction(int id,int accountID, string type, decimal amount, string transferFrom, string transferTo, int userID)
        {
            Data_access da = new Data_access();
            string query = @"UPDATE [dbo].[Transactions] SET [AccountID] = @accountid
                   ,[Amount] = @amount
                    ,[TransactionType] =@transactiontype
                    ,[TransferFrom] = @transferfrom
                     ,[TransferTo] =@transferto
                        ,[UserID] = @userid
                        WHERE transactionid=@transactionid";

            SqlParameter[] param = new SqlParameter[] {
                 new SqlParameter("@transactionid",id),
                new SqlParameter("@accountid",accountID),
                new SqlParameter("@amount",amount),
                new SqlParameter("@transactiontype",type),
                new SqlParameter("@transferfrom",transferFrom),
                new SqlParameter("@transferto",transferTo),
                new SqlParameter("@userid",userID)};

            int rowaffacted=da.ExecuteNonQuery(query, param);

            return rowaffacted > 0;
        }

        public static bool DeleteTransaction(int id)
        {
            Data_access da = new Data_access();
            string query = "Delete from transactions where transactionid=@transactionid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@transactionid", id)
            };


            return da.ExecuteNonQuery(query, param) > 0;
        }

        public static DataTable GetAllTransaction()
        {
            Data_access da = new Data_access();
            string query = "select * from transactions";

            return da.ExecuteReader(query, null);
        }

        public static DataTable GetTransactionByAccountid(int accountid)
        {
            Data_access da=new Data_access();
            string query = "select * from transactions where accountID=@accountid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter ("@accountid",accountid) };
            return da.ExecuteReader(query, param);

        }

        public static bool UpdateAccountBalance(string AccountID, decimal Amount)
        {
            Data_access da = new Data_access();
            string query = "update accounts set Balance=Balance+@balance where accountNumber=@accountid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@accountid", AccountID),
                new SqlParameter("@balance", Amount)
            };

            return da.ExecuteNonQuery(query, param) > 0;
        }

        public static bool Deposit(string AccountID,int clientid,decimal Amount,int userid)
        {
            Data_access da = new Data_access();
            string query = @"INSERT INTO [Transactions] ([ClientID],[Amount],[TransactionType],[TransferFrom],[TransferTo],[CreatedBy])" +
                "Values(@accountid,@amount,@transactiontype,@transferfrom,@transferto,@userid)";

            SqlParameter[] param = new SqlParameter[] {
                 
                new SqlParameter("@accountid",clientid),
                new SqlParameter("@amount",Amount),
                new SqlParameter("@transactiontype","deposit"),
                new SqlParameter("@transferfrom",AccountID),
                new SqlParameter("@transferto",AccountID),
                new SqlParameter("@userid",userid)};

            int rowaffacted = da.ExecuteNonQuery(query, param);
            if (rowaffacted>0)
            {
                if (UpdateAccountBalance(AccountID, Amount))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }else
                return false;

        }
        public static bool UpdateBalanceMines(string fromaccountid, decimal amount)
        {
            Data_access da = new Data_access();
            string query = "update Accounts set Balance=Balance-@amount where AccountNumber=@accountid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@amount",amount),
                new SqlParameter("@accountid",fromaccountid) };
            return da.ExecuteNonQuery(query, param) > 0;
        }
        public static bool WithDraw(string AccountID, int clientid, decimal Amount, int userid)
        {
            Data_access da = new Data_access();
            string query = @"INSERT INTO [Transactions] ([ClientID],[Amount],[TransactionType],[TransferFrom],[TransferTo],[CreatedBy])" +
                "Values(@accountid,@amount,@transactiontype,@transferfrom,@transferto,@userid)";

            SqlParameter[] param = new SqlParameter[] {

                new SqlParameter("@accountid",clientid),
                new SqlParameter("@amount",Amount),
                new SqlParameter("@transactiontype","withdraw"),
                new SqlParameter("@transferfrom",AccountID),
                new SqlParameter("@transferto",AccountID),
                new SqlParameter("@userid",userid)};

            int rowaffacted = da.ExecuteNonQuery(query, param);
            if (rowaffacted > 0)
            {
                if (UpdateBalanceMines(AccountID, Amount))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
                return false;

        }



    }
}
