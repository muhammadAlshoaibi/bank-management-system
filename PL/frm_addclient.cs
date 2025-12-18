using Bank_Management_System.BLL;
using Bank_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Bank_Management_System.PL
{
    public partial class frm_addclient : Form
    {
       Data_access dal=new Data_access(); 
       private client client;
        private int id = 0;
        public enum enmode
        {
            AddNew=0,Update=1
        }
        enmode mode;
        //public frm_addcustomer()
        //{
        //    InitializeComponent();
        //}
        public frm_addclient(int id)
        {
            InitializeComponent();
            this.id = id;
            if (id==-1)
            {
                mode = enmode.AddNew;
            }else
                mode = enmode.Update;
        }

        private void loadData()
        {
            if (mode==enmode.AddNew)
            {
                client = new client();
                return;
            }
            client = client.Find(id);
            if (client==null)
            {
                MessageBox.Show("this Form will be closed because not Find the client");
                this.Close();
                return;
            }  
            btnAdd.Text = "Update";
            labtitle.Text = "Update Client";
            //MessageBox.Show(id.ToString());
            tbclientid.Text = id.ToString();
            tbFirstName.Text = client.Fname;
            tbLastName.Text = client.Lname;
            dtpDate.Value = client.DateOfBirth;
            tbEmail.Text = client.Email;
            tbPhone.Text = client.Phone;
            if (rbM.Text == client.Gender)
            {
                rbM.Checked = true;
            }
            else if(rbF.Text==client.Gender)
            {
                rbF.Checked = true;
            }

            tbcountry.Text = client.Country;
            tbcity.Text = client.City;
            if (client.Image != "")
            {
                pbImage.Load(client.Image);
            }
                


        }


        private void frm_addcustomer_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           // client client = new client();


            string gender = "";

            if (rbM.Checked)
            {
                gender = rbM.Text;
            }
            else if (rbF.Checked)
            {
                gender = rbF.Text;
            }

            client.Fname = tbFirstName.Text;
            client.Lname = tbLastName.Text;
            client.DateOfBirth = dtpDate.Value;
            client.Email = tbEmail.Text;
            client.Phone = tbPhone.Text;
            client.Gender = gender;
            client.Country = tbcountry.Text;
            client.City = tbcity.Text;
            if (pbImage.ImageLocation != "")
            {
                client.Image = pbImage.ImageLocation;
            }


            if (client.save())
            {
                MessageBox.Show("Data Saved successfully");
            }
            else          
                MessageBox.Show(" Data is Not Saved successfully");

            mode = enmode.Update;
            tbclientid.Text = client.ID.ToString();
            btnAdd.Text = "Update";
            labtitle.Text = "Update Client";

        }

        private void llblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofd_clientimage.Filter = "Images |*.jpg;*.png;*.jpeg;*.gif;*.bmp";
            if (ofd_clientimage.ShowDialog()==DialogResult.OK)
            {
                
                pbImage.Load(ofd_clientimage.FileName);
            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
