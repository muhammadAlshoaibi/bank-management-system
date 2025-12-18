using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System.DAL
{
    public class Data_access
    {
        public SqlConnection conn;
        private string sqlstring= "server=DESKTOP-K3E7S4V\\SQLEXPRESS01;database=BankSystemManagement;Integrated security=true";
        public Data_access() { 

            conn = new SqlConnection(sqlstring);
        }
     
        public void openconn()
        {
           
            if (conn.State==ConnectionState.Closed)
            {
                conn.Open();
            }   
        }

        // إغلاق الاتصال
        public void closeconn()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // استعلام يعيد بيانات
        public DataTable ExecuteReader(string query,SqlParameter[] param)
        {
            DataTable data=new DataTable() ;
            SqlCommand cmd = new SqlCommand();
        
            try
            {
                openconn();
                cmd.Connection=conn;
                cmd.CommandType=CommandType.Text;
                cmd.CommandText=query;
               
                    cmd.Parameters.Clear();
                if (param != null)
                {
                    cmd.Parameters.AddRange(param);
                }

                data.Load(cmd.ExecuteReader());

                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                return null;
            }
            finally { 
                cmd.Dispose();
                closeconn();
            } 

        }

        // استعلام تنفيذي (إدخال، تعديل، حذف)
        public int  ExecuteNonQuery(string query, SqlParameter[] param)
        {
            SqlCommand cmd = new SqlCommand();
            int rowaffacted = 0;
            try
            {
                openconn();
                cmd.Connection=conn;
                cmd.CommandType=CommandType.Text;
                cmd.CommandText = query;
                if (cmd.Parameters.Count > 0)
                    cmd.Parameters.Clear();
                if (param != null)
                {
                    cmd.Parameters.AddRange(param);
                }

               rowaffacted=cmd.ExecuteNonQuery();

                return rowaffacted;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return rowaffacted;
            }
            finally
            {
                cmd.Dispose();
                closeconn();
            }
      
        }    
        // استعلام مع باراميترات
        public  object ExecuteScalar(string query,SqlParameter[] param)
        {
            object result=null;
            SqlCommand cmd = new SqlCommand(query, conn);
            try
            {
                openconn();
                if (cmd.Parameters.Count > 0)
                    cmd.Parameters.Clear();
                if (param != null)
                {
                    cmd.Parameters.AddRange(param);
                }
                
                result=cmd.ExecuteScalar();
        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
               
            }finally { 
                cmd.Dispose();
                closeconn();
            }
                return result;
        }

   


        // الحصول على أعلى رقم


        // تسجيل الدخول
        //public Boolean Login(string username, string password)
        //{
        //    string sql = "SELECT * FROM Users WHERE Username = '" + username + "' AND Password = '" + password + "'";
        //    DataTable dt = new DataTable();
        //    dt = ExecuteQuery(sql);
        //    return dt.Rows.Count > 0;
        //}
    }
}
