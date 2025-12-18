using Bank_Management_System.BLL;
using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System.DAL
{
    internal class clientDA
    {
        Data_access DAL=new Data_access();
        public clientDA() { }
        public static Boolean  GetClientInfoByID(int clientid,ref string fname,
           ref string lname,ref string country,ref string city,ref string phone,ref string email,ref DateTime dateOfBirth,ref string image,ref string gender)
        {
            bool b = false;
            Data_access DAL = new Data_access();
            string query = "select * from clients where clientID=@clientid";
            SqlParameter[] param = new SqlParameter[] { new SqlParameter("@clientid", clientid) };
            DataTable r=DAL.ExecuteReader(query, param);

            if (r.Rows.Count > 0)
            {
                b = true;
                foreach (DataRow dr in r.Rows)
                {
                    
                    //nationalNumber = (string)dr["NationalID"];
                    fname = (string)dr["firstname"];
                    lname = (string)dr["lastname"];
                    dateOfBirth = (DateTime)dr["dateofbirth"];
                    gender = (string)dr["gender"];
                    phone = (string)dr["phone"];
                    email = (string)dr["email"];
                    country = (string)dr["country"];
                    city = (string)dr["city"];
                    if (dr["image"]!=System.DBNull.Value)
                    {
                        image = (string)dr["image"];
                    }
                    
                    MessageBox.Show(dr["gender"].ToString());
                }
            }
            else
            {
                b = false;
            }
      

            return b;
        }
        public static Boolean GetClientInfoByName(int clientid, ref string fname,
    ref string lname, ref string country, ref string city, ref string phone, ref string email, ref DateTime dateOfBirth, ref string image, ref string gender)
        {
            bool b = false;
            Data_access DAL = new Data_access();
            string query = "select * from clients where clientID=@clientid";
            SqlParameter[] param = new SqlParameter[] { new SqlParameter("@clientid", clientid) };
            DataTable r = DAL.ExecuteReader(query, param);

            if (r.Rows.Count > 0)
            {
                b = true;
                foreach (DataRow dr in r.Rows)
                {

                    //nationalNumber = (string)dr["NationalID"];
                    fname = (string)dr["firstname"];
                    lname = (string)dr["lastname"];
                    dateOfBirth = (DateTime)dr["dateofbirth"];
                    gender = (string)dr["gender"];
                    phone = (string)dr["phone"];
                    email = (string)dr["email"];
                    country = (string)dr["country"];
                    city = (string)dr["city"];
                    if (dr["image"] != System.DBNull.Value)
                    {
                        image = (string)dr["image"];
                    }

                    MessageBox.Show(dr["gender"].ToString());
                }
            }
            else
            {
                b = false;
            }


            return b;
        }

        public static DataTable GetCustomClient()
        {
            DataTable dt = new DataTable();
            Data_access da=new Data_access();
            string query = "SELECT [ClientID] as clientid,[name]=[FirstName]+' '+[LastName],[Gender],[Email],[Phone],[City],[Country],[DateOfBirth],[CreateDate],[Image] FROM [Clients]";
            dt = da.ExecuteReader(query, null);
            return dt;
        }

        public static int AddNewClient( string fname, string lname, string country,string city,
            string phone, string email, DateTime dateOfBirth, string image, string gender)
        {
            object result = null;
            int id = -1;
            string query="INSERT INTO clients([FirstName],[LastName]," +
                "[Gender],[Email],[Phone],[city],[country],[DateOfBirth],[image])" +
                " VALUES(@FirstName,@LastName,@Gender,@Email,@Phone,@city,@country,@DateOfBirth,@image) select SCOPE_IDENTITY()";

            SqlParameter[] param = new SqlParameter[]
            {
              
                new SqlParameter("@FirstName",fname),
                 new SqlParameter("@LastName",lname),
               
                 new SqlParameter("@Gender",gender),
                new SqlParameter("@Email",email), 
                new SqlParameter("@Phone",phone),
                new SqlParameter("@city",city),
                new SqlParameter("@country",country),
               new SqlParameter("@DateOfBirth",dateOfBirth),
                new SqlParameter("@image",image)
                };
            Data_access DAL = new Data_access();

               result=DAL.ExecuteScalar(query,param);

            if (result!=null && int.TryParse(result.ToString(),out int insertid))
            {
                id = insertid;
            }

            return id;
        }

        public static bool UpdateClient(int id,string fname, string lname, string country, string city,
           string phone, string email, DateTime dateOfBirth, string image, string gender)
        {
            Data_access DAL = new Data_access();
            int rowAffacted = 0;
            string imagepath = "";
            string query = "UPDATE [Clients] SET [FirstName] =@FirstName,[LastName] =@LastName,[Gender] =@Gender,[Email] =@Email" +
                " ,[Phone]=@Phone,[City] =@city,[Country]=@country,[DateOfBirth] =@DateOfBirth,[Image] =@image  WHERE clientid=@clientid";
            
            if (image!="")
            {
             imagepath= image;   
            }else
                imagepath=null;

            SqlParameter[] param = new SqlParameter[]
             {
                new SqlParameter("@clientid",id),
                new SqlParameter("@FirstName",fname),
                 new SqlParameter("@LastName",lname),
                   new SqlParameter("@Gender",gender),
                new SqlParameter("@Email",email),
                new SqlParameter("@Phone",phone),
                new SqlParameter("@city",city),
                new SqlParameter("@country",country),
               new SqlParameter("@DateOfBirth",dateOfBirth),
                new SqlParameter("@image",imagepath)
                 };
            rowAffacted=DAL.ExecuteNonQuery(query,param);
          
            return rowAffacted>0;
        }

        public static bool DeleteClient(int id)
        {
            string query = "Delete from clients where clientid=@clientid";
            Data_access dal = new Data_access();
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@clientid", id) };
                int result= dal.ExecuteNonQuery(query, param);
            return result>0;
        }


        public static DataTable GetAllClient()
        {
            DataTable dt = new DataTable(); 
            Data_access DAL=new Data_access();
            String query = "select * from clients";

            dt = DAL.ExecuteReader(query,null);

            if (dt != null)
            {
                
                return dt;
            }
            else
            {
                MessageBox.Show("error we can not execute the query");
                return null;
            }

        }
        public static int GetTotalClients()
        {
            Data_access DAL = new Data_access();
            int totalClients = 0;
            string query = "select count(clientid) from clients";
            totalClients=(int)DAL.ExecuteScalar(query,null);

            return totalClients;
        }
        public static DataTable SearchClient(string search)
        {
            Data_access da = new Data_access();
            string query = "select * from clients where clientID like @search or FirstName like @search or" +
                " lastname like @search or gender like @search or email like @search " +
                "or phone like @search or city like @search or country like @search or dateofbirth like @search";
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@search","%"+search+"%") };

            return da.ExecuteReader(query, param);

        }

    }

}