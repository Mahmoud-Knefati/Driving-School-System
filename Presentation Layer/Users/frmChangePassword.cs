using System;
using System.ComponentModel;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class frmChangePassword : Form
    {
        private int _UserID;
        private clsUser _User; 


        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;   
        }

        private void _ResetDefaultValues()
        {
            txtCurrentPassword.Clear();
            txtConfirmPassword.Clear();
            txtNewPassword.Clear();
            txtCurrentPassword.Focus();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            _User = clsUser.FindByID(_UserID); 

            if( _User == null )
            {
                MessageBox.Show("Could not Find User with id = " + _UserID,
                     "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
            }


            ctrlLoginInfo1.LoadUserInfo(_UserID);
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password cannot be blank");
                e.Cancel = true;
            }


            else if(clsGlobal.ComputeHash(txtCurrentPassword.Text.Trim()) != _User.Password)
            {
                errorProvider1.SetError(txtCurrentPassword , "Current password is wrong");
                e.Cancel = true;
            }

            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
                e.Cancel= false;
            }
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword, "New password cannot be blank");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNewPassword, "");
                e.Cancel = false;
            }
        }

       

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmPassword, "Password confirmation does not match new password");
                e.Cancel = true;
            }  

            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                e.Cancel = false;
            }
        }

        private void frmChangePassword_Activated(object sender, EventArgs e)
        {
            txtCurrentPassword.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (! this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid ! , put the mouse over the red icon(s) to see the error", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.Password = clsGlobal.ComputeHash(txtNewPassword.Text);

            if(_User.Save())
            {
                MessageBox.Show("Password changed successfully" , "Saved." , MessageBoxButtons.OK , MessageBoxIcon.Information);
                _ResetDefaultValues();
            }

            else
            {
                MessageBox.Show("An error occured" , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
