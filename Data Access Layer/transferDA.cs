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
    internal class transferDA
    {

        public transferDA() { }
        public static bool GetTransferByID(int id, ref int fromaccountid, ref int toaccountid, ref decimal amount,ref int userid)
        {
            Data_access da = new Data_access();
            DataTable dt=new DataTable();
            string query = "select * from transfers where transferID=@transferid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@transferid", id)
            };
            dt=da.ExecuteReader(query, param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    fromaccountid = (int)dr["FromAccountID"];
                    toaccountid = (int)dr["ToAccountID"];
                    amount = (decimal)dr["Amount"];
                    userid = (int)dr["CreatedBy"];

                }
                return true;
            }else
                return false;
        }

        public static bool AddNewTransfer(int fromAccountID, int toAccountID, decimal amount, int userID)
        {
            Data_access da = new Data_access();
            string query = "Insert into transfers(FromAccountID,ToAccountID,Amount,CreatedBy) " +
                "values(@fromaccountid,@toaccountid,@amount,@userid)";

            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@fromaccountid", fromAccountID),
                new SqlParameter("@toaccountid", toAccountID),
                new SqlParameter("@amount", amount),
                new SqlParameter("@userid", userID)
            };
            return da.ExecuteNonQuery(query, param) > 0;
        }

        public static bool UpdateTransfer(int id, int fromAccountID, int toAccountID, decimal amount, int userID)
        {
            Data_access da=new Data_access();
            string query = "Update transfers set FromAccountID=@fromaccountid,ToAccountID=@toaccountid," +
                "Amount=@amount,CreatedBy=@userid where TransferID=@transferid";
            SqlParameter[] param = new SqlParameter[] {
                 new SqlParameter("@transferid", id),
                new SqlParameter("@fromaccountid", fromAccountID),
                new SqlParameter("@toaccountid", toAccountID),
                new SqlParameter("@amount", amount),
                new SqlParameter("@userid", userID)
            };
            return da.ExecuteNonQuery(query, param) > 0;
        }

        public static bool DeleteTransfer(int id)
        {
            Data_access da = new Data_access();
            string query = "Delete from transfers where TransferID=@transferid";
            SqlParameter []param = new SqlParameter[] {
                new SqlParameter("@transferid",id) };
            return da.ExecuteNonQuery(query, param) > 0;
        }

        public static DataTable GetALlTransfers()
        {
            Data_access da = new Data_access();
            string query = "select * from transfers";
            return da.ExecuteReader(query, null);
        }

        public static int GetALlTransfersCount() {
            Data_access da = new Data_access();
            string query="select count(transferid) from transfers";
            int result=(int)da.ExecuteScalar(query, null);
               return result;
                }

        public static bool UpdateBalanceMines(int fromaccountid,decimal amount)
        {
            Data_access da = new Data_access();
            string query = "update Accounts set Balance=Balance-@amount where AccountNumber=@accountid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@amount",amount),
                new SqlParameter("@accountid",fromaccountid) };
            return da.ExecuteNonQuery (query, param) > 0;
        }

    }
}
