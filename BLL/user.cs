using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;




namespace Bank_Management_System.BLL
{
    
  
   
    public class user
    {
        public enum enmode
        {
            AddNew,
            Update
        }
        public enum enPermissions
        {
            All = -1, DashBord = 1, ManageUsers = 2, ShowClient = 4, FindClient = 8, AddClient = 16,
            UpdateClient = 32, DeleteClient = 64, Transactions = 128, LoginRegister = 256
        }
        enmode mode;
        public static int id {  get; set; }
        public static string currentname { get; set; }
        public static string currntimage { get; set; }
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }       
        public  int Permissions { get; set; }
        public  string Fullname {  get; set; }
        public  string Image { get; set; }
        
        public user()
        {
            //this.ID = 0;
            //this.UserName=string.Empty;
            //this.Password = string.Empty;
            //this.Permissions = 0;
            //this.Fullname = string.Empty;
            //this.Image = string.Empty;
            mode=enmode.AddNew;
           
        }
        private user(int id,string username,string password,int permissions,string fullname,string image)
        {
            this.ID=id;
            this.UserName=username;
            this.Password=password;
            this.Fullname=fullname;
            this.Permissions=permissions;
            this.Image=image;
            mode=enmode.Update;
        }

        public static DataTable GetAlluser()
        {

            return userDA.GetAllUsers();
        }

        public static user FindUser(int ID)
        {       
            string username = "",
                fullname = "",
                image = "",
                password = "";
            int permissions = 0;
          
            if (userDA.GetUserByID(ID, ref username, ref password, ref permissions, ref fullname, ref image))
            {
                return new user(ID, username, password, permissions, fullname, image);
            }
            else
                return null;

        }

        private bool _AddNewUser()
        {
   
            this.ID=userDA.AddNewUser(this.UserName,this.Password,this.Permissions,this.Fullname,this.Image);
            return this.ID > 0;
        }

        private bool _UpdateUser()
        {
            return userDA.UpdateUser(this.ID,this.UserName,this.Password,this.Permissions,this.Fullname,this.Image);
        }

        public bool Save()
        {
            switch (mode){
                case enmode.AddNew:
                    if (_AddNewUser())
                    {
                        mode = enmode.Update;
                        return true;
                    }else
                        return false;
                    case enmode.Update:
                    return _UpdateUser();
                default:return false;
            }
            

        }

        public bool DeleteUser()
        {
            return userDA.DeleteUser(this.ID);
        }

        public static int GetTotalUsers()
        {
            return userDA.GetTotalUsers();
        }

        public static int NumberOfAllPermissions { get { return 511; } }

        public static bool IsUserAccessible(int UserPermission, int PermissionNumber)
        {
            if (UserPermission == -1)
                return true;

            return ((UserPermission & PermissionNumber) == PermissionNumber);
        }
        public bool LoginUser(string UserName, string Password)
        {
            
            DataTable dt = new DataTable();
            bool r = false;
            dt = userDA.login(UserName, Password);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    if (((string)dr["username"] == UserName) && (string)dr["password"] == Password)
                    {

                        id = (int)dr["userID"];
                        currentname = (string)dr["username"];
                       this.Permissions= (int)dr["permissions"];
                        if (dr["Image"] != DBNull.Value)
                        {
                            currntimage = (string)dr["Image"];
                        }
                        else
                            currntimage = "";

                        r= true;
                    }
                    else
                        r= false;
                }
            }

            return r;
        }


    }
    
}
