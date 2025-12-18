using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Bank_Management_System.BLL
{
    internal class client
    {
        public  enum enmode
        {
            AddNew,
            Update
        }
        enmode mode;
       
        clientDA custo = new clientDA();
        public int ID { get; set; }
        public string Image { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public string Gender { get; set; }

        public client() {
            ID = -1;
           
            this.City = "";
            this.Fname = "";
            this.Lname = "";
            this.Country = "";
            this.Phone = "";
            this.Email = "";
            this.DateOfBirth = DateTime.Now;
            this.Gender = "";
            this.Image = "";
            mode = enmode.AddNew;
        }
        private client(int id, string fname, string lname, string country, string city, string phone, string email, DateTime dateOfBirth,string image , string gender)
        {
            this.ID = id;
            City = city;
            Fname = fname;
            Lname = lname;
            Country = country;
            Phone = phone;
            Email = email;
            DateOfBirth = dateOfBirth;
            //IsActive = isActive;
            Image= image;
            Gender = gender;
            mode = enmode.Update;
        }

        public static client Find(int id)
        {
            string image = "";
            string 
            fname = "",
            lname = "",
            country = "",
            city = "",
            phone = "",
            email = "", gender = "";
            DateTime dateOfBirth = DateTime.Now;


            if (clientDA.GetClientInfoByID(id, ref fname, ref lname, ref country,ref city, ref phone, ref email, ref dateOfBirth, ref image, ref gender))
            {
                return new client(id, fname, lname, country,city, phone, email, dateOfBirth,image , gender);
            
            } else
                return null;
        }
        public static DataTable GetAllclient()
        {
            return clientDA.GetAllClient();
        }
        public static DataTable Getcustomclient()
        {
            return clientDA.GetCustomClient();
        }

        private bool AddnewClient()
        {

            this.ID = clientDA.AddNewClient(this.Fname, this.Lname, this.Country,this.City, this.Phone, this.Email, this.DateOfBirth, this.Image, this.Gender);
            MessageBox.Show(ID.ToString());
            return (this.ID != -1);
        }
        private bool updateclient()
        {

            return clientDA.UpdateClient(this.ID, this.Fname, this.Lname, this.Country, this.City, this.Phone, this.Email, this.DateOfBirth, this.Image, this.Gender);
        }
       public bool DeleteClient()
        {
            return clientDA.DeleteClient(this.ID);
        }
        public bool save()
        {
            switch (mode)
            {
                case enmode.AddNew:
                    if (AddnewClient())
                    {
                        mode = enmode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enmode.Update:
                    return updateclient();

                default: return false;
            }

        } 
        public static int GetTotalClients()
        {
            int totalClients =clientDA.GetTotalClients();
            return totalClients;
        }
        public static DataTable SearchClient(string search)
        {
            return clientDA.SearchClient(search);       
        }
    }
}
