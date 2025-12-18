using Bank_Management_System.BLL;
using Bank_Management_System.DAL;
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
    public partial class frm_client : Form
    {
        public frm_client()
        {
            InitializeComponent();
        }
        private void refresh()
        {
            
            dgv_customer.DataSource = client.GetAllclient();
            labtotalclie.Text=client.GetTotalClients().ToString();

        }
        private void dgv_customer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
         
        }

        private void frm_customer_Load(object sender, EventArgs e)
        {
                refresh();
        }

        private void btn_update_customer_Click(object sender, EventArgs e)
        {
           frm_addclient frm=new frm_addclient((int)dgv_customer.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

        }

        private void btn_delete_customer_Click(object sender, EventArgs e)
        {
            client c = new client();
            int clientid =(int) dgv_customer.CurrentRow.Cells[0].Value;
            MessageBox.Show(clientid.ToString());
            c.ID=clientid;
            if (c.DeleteClient())
            {
                MessageBox.Show("Deleted Succeffully", "");
            }
        }

        private void btn_add_customer_Click(object sender, EventArgs e)
        {
            frm_addclient frm = new frm_addclient(-1);
            frm.ShowDialog();
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            refresh();          
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_addclient frm = new frm_addclient((int)dgv_customer.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void txt_search_Click(object sender, EventArgs e)
        {
            txt_search.Clear();
        }

        private void txt_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (char.IsLetterOrDigit(e.KeyChar))
            //{
            //    txt_search.Clear();
            //    txt_search.ReadOnly = false;
            //}
        }

        private void p_view_customer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            
          dgv_customer.DataSource= client.SearchClient(txt_search.Text);
        }
    }
}
