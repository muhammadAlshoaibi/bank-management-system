using Bank_Management_System.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System.PL
{
    public partial class frm_main : Form
    {
        public frm_main()
        {
            InitializeComponent();
        }
        public void MakeTheImageCircular(PictureBox pictureBox)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pictureBox.Width, pictureBox.Height);
            pictureBox.Region = new Region(path);
        }

        public void UnvisibleAllpnDown()
        {
            pnDownD.Visible = false;
            pnDownU.Visible = false;
            pnDownC.Visible = false;
            pnDownA.Visible = false;
            pnDownT.Visible = false;
            pnDownR.Visible = false;
            pnDownS.Visible = false;
            pnDownL.Visible = false;
        }

        public void CloseAllForms(bool CloseForm)
        {

            if (CloseForm)
            {
             
              foreach (Control control in pn_main.Controls)
                {
                    if (control is Form)
                    {
                        ((Form)control).Close();
                    }
                }
            }
        }
        private void btnManageClients_Click(object sender, EventArgs e)
        {
            CloseAllForms(true);
            UnvisibleAllpnDown();
            frm_client frm_Cust = new frm_client();
            frm_Cust.Owner = this;
            frm_Cust.TopLevel = false;
            pn_main.Controls.Add(frm_Cust);
            frm_Cust.Show();

            pnDownC.Visible = true;
        }

        private void frm_main_Load(object sender, EventArgs e)
        {
           // user user = new user();
            MakeTheImageCircular(pbProfileImage);
            lblCurrentUser.Text+=": "+user.currentname;
            if (user.currntimage != "")
            {
                pbProfileImage.Load(user.currntimage);
            }

            lblDate.Text =DateTime.Now.ToString();

        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            CloseAllForms(true);
            UnvisibleAllpnDown();
            frm_user frm=new frm_user();
            frm.Owner=this;
            frm.TopLevel=false;
            pn_main.Controls.Add(frm);
            frm.Show();

            pnDownU.Visible = true;
        }

        private void btn_manageaccounts_Click(object sender, EventArgs e)
        {
            CloseAllForms(true);
            UnvisibleAllpnDown();
            frm_account frm = new frm_account();
            frm.Owner = this;
            frm.TopLevel = false;
            pn_main.Controls.Add(frm);
            frm.Show();
            pnDownA.Visible = true;
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            CloseAllForms(true);
            UnvisibleAllpnDown();
            frm_transaction frm = new frm_transaction();
            frm.Owner = this;
            frm.TopLevel = false;
            pn_main.Controls.Add(frm);
            frm.Show();
            pnDownT.Visible = true;
        }

        private void btnLoginRegister_Click(object sender, EventArgs e)
        {
            //frm_login frm = new frm_login();
           // frm.Show();
            //this.Close();
        }

        private void pnDownC_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frm_login frm=new frm_login();
            CloseAllForms(true);
            this.Close();
            frm.Show();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
