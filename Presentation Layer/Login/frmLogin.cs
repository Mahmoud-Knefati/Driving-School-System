using System;
using System.Windows.Forms;
using BusinessLayer;
using System.IO;

namespace PresentationLayer
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (User == null)
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid user name / password.", "Wrong credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
               if (chkRememberMe.Checked)
               {
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim()); 
               }

               else
               { 
                    clsGlobal.RememberUsernameAndPassword("", ""); 
               }

               if (User.IsActive == false)
               {
                    txtUserName.Focus();
                    MessageBox.Show("The user is deactivated contact your admin", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
               }

               clsGlobal.CurrentUser = User;
               this.Hide();
               frmMain frm = new frmMain(this);
               frm.ShowDialog();
            }  
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string Username, Password;
            Username = Password = default;

            if (clsGlobal.GetStoredCredentials(ref Username, ref Password))
            {
                txtUserName.Text = Username;
                txtPassword.Text = Password;
            }
            else 
            { 
                chkRememberMe.Checked = false;
            }
        }     
    }
}
