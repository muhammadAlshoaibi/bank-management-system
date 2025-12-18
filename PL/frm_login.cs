using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Bank_Management_System.BLL;

namespace Bank_Management_System.PL
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }
        string role = "";
        SqlConnection con;
        enum enEyeMode { Hide, NotHide }
        enEyeMode EyeMode;

        private void btn_hide_Click(object sender, EventArgs e)
        {
            if (EyeMode==enEyeMode.Hide)
            {
                btn_hide.Image = Image.FromFile("C:\\Users\\LENOVO\\Documents\\Visual Studio 2022\\Bank Management System\\Resources\\icons8-millenium-eye-24.png");
                txt_password.PasswordChar = '\0';
                EyeMode=enEyeMode.NotHide;

            }
            else
            {
                btn_hide.Image =Image.FromFile("C:\\Users\\LENOVO\\Documents\\Visual Studio 2022\\Bank Management System\\Resources\\icons8-closed-eye-24.png") ;
                txt_password.PasswordChar = '*';
                EyeMode=enEyeMode.Hide;
            }

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_close_MouseHover(object sender, EventArgs e)
        {
            //btn_close.ForeColor = Color.Red;
        }

        private void btn_login_Click(object sender, EventArgs e) { 
           
          
            
            user user1 = new user();
            if (user1.LoginUser(txt_uname.Text, txt_password.Text))
            {
                MessageBox.Show("welcome " + txt_uname.Text);
                frm_main frm_Dashboard = new frm_main();
                frm_Dashboard.Show();
                this.Hide();
            }
            else
                MessageBox.Show("incorrect user name or password ");
         
            
            //userDA.GetUserByusername("muhammad", userinfo);

            //MessageBox.Show(userinfo.fullname.ToString());

        }

        private void btn_login_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}
