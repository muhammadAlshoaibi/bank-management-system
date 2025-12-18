using Bank_Management_System.Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System.PL
{
    public partial class frm_transaction : Form
    {
        public frm_transaction()
        {
            InitializeComponent();
        }
        public void CloseAllForms()
        {
            foreach (Form frm in pnMTManuPanel.Controls)
            {
                frm.Close();
            }
        }
        public void UnvisibleAllpnDown()
        {
            pnDownD.Visible = false;
            pnDownW.Visible = false;
            pnDownT.Visible = false;
            pnDownR.Visible = false;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            CloseAllForms();
            UnvisibleAllpnDown();
            frm_deposit frm=new frm_deposit();
            frm.Owner = this;
            frm.TopLevel = false;
            pnMTManuPanel.Controls.Add(frm);
            frm.Show();

            pnDownD.Visible = true;
        }


        private void btnWithDraw_Click(object sender, EventArgs e)
        {
            CloseAllForms();
            UnvisibleAllpnDown();
            frm_withdraw frm = new frm_withdraw();
            frm.Owner = this;
            frm.TopLevel = false;
            pnMTManuPanel.Controls.Add(frm);
            frm.Show();
            pnDownW.Visible = true;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            CloseAllForms();
            UnvisibleAllpnDown();
            frm_transfer frm = new frm_transfer();
            frm.Owner = this;
            frm.TopLevel = false;
            pnMTManuPanel.Controls.Add(frm);
            frm.Show();
            pnDownT.Visible = true;
        }

        private void btnTransferList_Click(object sender, EventArgs e)
        {
            CloseAllForms();
            UnvisibleAllpnDown();
            frm_transactionList frm = new frm_transactionList();
            frm.Owner = this;
            frm.TopLevel = false;
            pnMTManuPanel.Controls.Add(frm);
            frm.Show();
            pnDownR.Visible = true;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
