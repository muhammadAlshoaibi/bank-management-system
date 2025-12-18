using Bank_Management_System.BLL;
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
    public partial class frm_user : Form
    {
        public frm_user()
        {
            InitializeComponent();
        }
        user user =new user();
        private void _refresh()
        {
            dgv_user.DataSource = user.GetAlluser();
            labtotaluser.Text=user.GetTotalUsers().ToString();
        }
        private void _Delete()
        {
            if (user.DeleteUser())
            {
                _refresh();
                MessageBox.Show("User Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Failed to delete User!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frm_user_Load(object sender, EventArgs e)
        {
            _refresh();
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            _refresh();
        }

        private void btn_add_user_Click(object sender, EventArgs e)
        {
            frm_add_update_user frm = new frm_add_update_user(-1);
            frm.Show();
        }

        private void btn_update_user_Click(object sender, EventArgs e)
        {
            int id = -1;
            id =(int) dgv_user.CurrentRow.Cells[0].Value;
            frm_add_update_user frm=new frm_add_update_user(id);
            frm.Show();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_user.CurrentRow.Cells[0].Value;
            frm_add_update_user frm = new frm_add_update_user(id);
            frm.Show();
        }

        private void btn_delete_user_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_user.CurrentRow.Cells[0].Value;
          
            if (id != -1)
            {
                if (MessageBox.Show("Are you sure you want to delete this User ", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    user.ID = id;
                    _Delete();

                    return;
                }
            }
            else
                MessageBox.Show("Please Select the User to delete", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            id = (int)dgv_user.CurrentRow.Cells[0].Value;

            if (id != -1)
            {
                if (MessageBox.Show("Are you sure you want to delete this User ", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    user.ID = id;
                    _Delete();
                    
                    return;
                }
            }
            else
                MessageBox.Show("Please Select the User to delete", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
