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

namespace Bank_Management_System.Data_Access_Layer
{
    public partial class frm_transactionList : Form
    {
        public frm_transactionList()
        {
            InitializeComponent();
        }

        private void frm_transactionList_Load(object sender, EventArgs e)
        {
            dgvTransactionList.DataSource=transaction.GetAllTransactions();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
