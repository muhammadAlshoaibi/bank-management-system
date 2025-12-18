using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_Management_System.DAL;
using Bank_Management_System.BLL;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Bank_Management_System.DAL
{
    public class userDA
    {
      
        public userDA() { }
        public static Boolean GetUserByID(int ID,ref string username,ref string password,ref int permissions,ref string fullname,ref string image)
        {
            Data_access DAL = new Data_access();
            DataTable dt = new DataTable();
            string query = "select * from users where userID=@ID";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@ID",ID)
            }; 
            dt =DAL.ExecuteReader(query, param);
            if (dt.Rows.Count>0)
            {
                foreach (DataRow record in dt.Rows)
                {
                   
                    username = (string)record["username"];
                    password = (string)record["password"];
                    fullname = (string)record["FullName"];
                    permissions = (int)record["permissions"];
                    if (record["Image"] != DBNull.Value)
                    {
                        image = (string)record["Image"];
                    }
                    else
                        image = null;
                   
                }
                return true;
            }
            else
                return false;
        }    
        public static Boolean GetUserByusername(string username,ref int ID, ref string password, ref int permissions, ref string fullname, ref string image)
        {
            Data_access DAL = new Data_access();
           
            DataTable dt = new DataTable();
             string query = "select * from users where username=@username";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@username",username)
            };
            dt = DAL.ExecuteReader(query, param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow record in dt.Rows)
                {

                    ID =(int)record["ID"];
                    password = (string)record["password"];
                    fullname = (string)record["fullname"];
                    permissions = (int)record["permisions"];
                    image = (string)record["image"];
                }
                return true;
            }
            else
                return false;

         
        }

        public static DataTable GetAllUsers()
        {
            Data_access DAL = new Data_access();    
            string query = "Select * from users";
            return DAL.ExecuteReader(query,null);
        }

        public static int AddNewUser(string username, string password, int permissions, string fullname, string image)
        {
            Data_access da=new Data_access();
            object result;
            int id = -1;
            string query = @"INSERT INTO Users (UserName, Password, FullName,Permissions, Image)
                            VALUES (@UserName, @Password, @FullName,@Permissions, @Image);
                            SELECT SCOPE_IDENTITY();";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@UserName", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullname),
                new SqlParameter("@Permissions", permissions),
                new SqlParameter("@Image", image)
            };
            result=da.ExecuteScalar(query, param);
            
            if (result!=null && int.TryParse(result.ToString(),out int insertid))
            {
                id = insertid;
            }

            return id;
        }

        public static bool UpdateUser(int id, string username, string password, int permissions, string fullname, string image)
        {
            Data_access da = new Data_access();
            string query = @"UPDATE Users 
                            SET UserName = @UserName,
                                Password = @Password,
                                FullName = @FullName,                            
                                Permissions = @Permissions,
                                Image = @Image
                            WHERE UserID = @UserID";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@UserID",id),
                new SqlParameter("@UserName", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullname),
                new SqlParameter("@Permissions", permissions),
                new SqlParameter("@Image", image)
            };

            return da.ExecuteNonQuery(query,param)>0;

        }

        public static bool DeleteUser(int id)
        {
            Data_access da = new Data_access();
            string query = "Delete from users where userid=@userid";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@userid", id)
            };

            return da.ExecuteNonQuery(query, param)>0;
        }

        public static int GetTotalUsers()
        {
            Data_access da=new Data_access();
            string query = "select count(userid) from users";
            int result=(int)da.ExecuteScalar(query, null);
            return result;
        }
        public static DataTable login(string username, string password)
        {
            Data_access dal = new Data_access();
            user user = new user();
            DataTable dt = new DataTable();
            string q = "select * from users where username=@username and password=@password";
            SqlParameter[] param = new SqlParameter[]{
            new SqlParameter("@username", username),
            new SqlParameter("@password",password)
             };

           dt= dal.ExecuteReader(q, param);

            return dt;

              }
        }

    
}
