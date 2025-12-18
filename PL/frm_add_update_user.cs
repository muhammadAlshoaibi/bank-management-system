using Bank_Management_System.BLL;
using Microsoft.Win32;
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
    public partial class frm_add_update_user : Form
    {
        int id = -1;  
        public enum enmode
        {
            AddNew=0,Update=1
        }
        enmode mode;
        public frm_add_update_user(int id)
        {
            InitializeComponent();
            this.id = id;
            if (id==-1)
            {
                mode= enmode.AddNew;
            }else
                mode = enmode.Update;
        }
     
        private int _UserPermissions;
        private user user;
        public void ClearAllCheckBoxesInGB(GroupBox gbPermissionsList, CheckBox cbAllPermissions)
        {
            foreach (CheckBox chk in gbPermissionsList.Controls.OfType<CheckBox>())
            {
                if (chk != cbAllPermissions)
                    chk.Checked = false; 
            }

            if (cbAllPermissions.Checked)
            {
                _UserPermissions = -1;
            }
            else { _UserPermissions = 0;}
        }

        private void cbAllPermissions_CheckedChanged(object sender, EventArgs e)
        {
            ClearAllCheckBoxesInGB(gbPermissionsList, cbAllPermissions);
            lblpermissionNumber.Text = _UserPermissions.ToString();
        }
        public void PerformCheckBoxPermissions(CheckBox checkBox)
        {
            if (cbAllPermissions.Checked)
            {
                cbAllPermissions.Checked = false;
                _UserPermissions = 0;
            }

            if (_UserPermissions == -1)
                _UserPermissions = user.NumberOfAllPermissions;

            if (checkBox.Checked)
            {
                _UserPermissions -= Convert.ToInt32(checkBox.Tag);
            }
            else
            {
                if (_UserPermissions == -1)
                    _UserPermissions++;

                _UserPermissions += Convert.ToInt32(checkBox.Tag);
                cbAllPermissions.Checked = false;
            }

            if (_UserPermissions == user.NumberOfAllPermissions)
            {
                _UserPermissions = -1;
                lblpermissionNumber.Text = _UserPermissions.ToString();
                return;
            }

            lblpermissionNumber.Text = _UserPermissions.ToString();
        }

        public void CheckBoxesAccessPermissions(int UserPermission)
        {

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.All))
            {
                cbAllPermissions.Checked = true;
             
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.DashBord))
            {
                cbDashBord.Checked = true;
           
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.ManageUsers))
            {
                cbManageUsers.Checked = true;
            
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.ShowClient))
            {
                cbShowClient.Checked = true;
               
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.FindClient))
            {
                cbFindClient.Checked = true;
               
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.AddClient))
            {
                cbAddClient.Checked = true;
               
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.UpdateClient))
            {
                cbUpdateClient.Checked = true;
             
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.DeleteClient))
            {
                cbDeleteClient.Checked = true;
            
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.Transactions))
            {
                cbTransactions.Checked = true;
             
            }

            if (user.IsUserAccessible(UserPermission, (int)user.enPermissions.LoginRegister))
            {
                cbLoginRegister.Checked = true;
               
            }
        }
        private void _loadData()
        { 
            if (mode == enmode.AddNew)
            {
                user = new user();
                return;
            }
            user = user.FindUser(id);
            if (user == null)
            {
                MessageBox.Show("this Form will be closed because not Find the User" + id, "not find", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
                return;
            }
            btnAdd.Text = "Update";
            labtitle.Text = "Update User";
            
            
            tbPassword.Text = user.Password;
            tbUserName.Text = user.UserName;
            tbFullName.Text = user.Fullname;
                llblRemoveImage.Visible = (user.Image!= string.Empty);
            if (user.Image!=null)
            {
                pbImage.Load(user.Image);
            }
            CheckBoxesAccessPermissions(user.Permissions);
            lblpermissionNumber.Text = user.Permissions.ToString();
            _UserPermissions = user.Permissions;
        }

        private void _adduser()
        {
           user.UserName=tbUserName.Text;
            user.Password=tbPassword.Text;
            user.Fullname=tbFullName.Text;
            user.Permissions=_UserPermissions;
            if (pbImage.ImageLocation != "")
            {
                user.Image = pbImage.ImageLocation;
            }
            if (user.Save())
            {
                MessageBox.Show("Data Saved successfully");
            }
            else
                MessageBox.Show(" Data is Not Saved successfully");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _adduser();
        }

        private void cbDashBord_MouseDown(object sender, MouseEventArgs e)
        {
            PerformCheckBoxPermissions((CheckBox)sender);
        }

        private void llblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofd_userimage.Filter = "Images |*.jpg;*.png;*.jpeg;*.gif;*.bmp";
            if (ofd_userimage.ShowDialog() == DialogResult.OK)
            {

                pbImage.Load(ofd_userimage.FileName);
            }
        }

        private void frm_add_update_user_Load(object sender, EventArgs e)
        {
            _loadData();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
