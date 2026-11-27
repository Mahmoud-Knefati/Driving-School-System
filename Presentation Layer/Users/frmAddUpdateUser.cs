using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class frmAddUpdateUser : Form
    {
        private enum enMode { AddNew = 0 , Update = 1 };
        private enMode _Mode;
        private int _UserID = -1;
        private clsUser _User; 

        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
            _Mode = enMode.Update;
        }

        private void _LoadUserData()
        {
           ctrlPersonInfoWithFilter1.LoadPersonInfo(_User.PersonID);

        
            
            lblUserID.Text = _UserID.ToString();    
            txtUserName.Text = _User.UserName;
            txtPassword.Text = txtConfirmPassword.Text = _User.Password;
            chkIsActive.Checked = _User.IsActive;
        }

        private void frmAddNewUser_Activated(object sender, System.EventArgs e)
        {
            if(ctrlPersonInfoWithFilter1.FilterEnabled) 
            ctrlPersonInfoWithFilter1.FilterFocus();
        }

        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int PersonID)
        {
            tpLoginInfo.Enabled = btnSave.Enabled = ! (_Mode == enMode.AddNew && clsUser.IsUserExistForPersonID(PersonID));

         

            txtUserName.Focus();
        }

        private void frmAddNewUser_Load(object sender, System.EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                _User = new clsUser();
                ctrlPersonInfoWithFilter1.FilterFocus();
                tpLoginInfo.Enabled = false;
            }

            else
            {
                lblTitle.Text = "Update user";
                this.Text = "Update user";
                ctrlPersonInfoWithFilter1.FilterEnabled = false;
                _User = clsUser.FindByID(_UserID);

                _LoadUserData();
            }
        }

        private void btnNext_Click(object sender, System.EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcUserInfo.SelectTab("tpLoginInfo");
            }


           else if (ctrlPersonInfoWithFilter1.PersonID == -1)
           {
                  MessageBox.Show("Please select a person", "Select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                  ctrlPersonInfoWithFilter1.FilterFocus();
           }

           else if (clsUser.IsUserExistForPersonID(ctrlPersonInfoWithFilter1.PersonID))
           {
                MessageBox.Show("Selected person already has a user , choose another one", "Select another person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonInfoWithFilter1.FilterFocus();
           }

            else 
            tcUserInfo.SelectTab("tpLoginInfo");
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                errorProvider1.SetError(txtUserName, "User name is required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
                e.Cancel = false;
            }

            if(_Mode == enMode.AddNew)
            {
                if (clsUser.IsUserExist(txtUserName.Text))
                {
                    errorProvider1.SetError(txtUserName, "The user name was registered");
                    e.Cancel = true;
                }

                else
                {
                    errorProvider1.SetError(txtUserName, "");
                    e.Cancel = false;
                }

            }
            else
            {
                if(txtUserName.Text.Trim() != _User.UserName.Trim())
                {
                    if (clsUser.IsUserExist(txtUserName.Text))
                    {
                        errorProvider1.SetError(txtUserName, "The user name was registered");
                        e.Cancel = true;
                    }

                    else
                    {
                        errorProvider1.SetError(txtUserName, "");
                        e.Cancel = false;
                    }
                }
            }
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                errorProvider1.SetError(txtPassword, "Password is required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                e.Cancel = false;
            }
        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmPassword, "Please write the same password");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                e.Cancel = false;
            }
        }

        private void _TransferDataFromControlToUserObject()
        {
            _User.UserName = txtUserName.Text.Trim();
            _User.Password = clsGlobal.ComputeHash(txtPassword.Text.Trim());
            _User.PersonID = ctrlPersonInfoWithFilter1.PersonID;
            _User.IsActive = chkIsActive.Checked;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {      
            if (! this.ValidateChildren())
            {
                MessageBox.Show("Check the red icons there are errors", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        
            if(_Mode == enMode.AddNew && clsUser.IsUserExistForPersonID(ctrlPersonInfoWithFilter1.PersonID))
            {
                MessageBox.Show("Selected person already has a user , choose another one.", "Select another person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TransferDataFromControlToUserObject();

            if (_User.Save())
            {
                if(_Mode == enMode.AddNew)
                {
                    MessageBox.Show("The user has been successfully added", "User has been added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    MessageBox.Show("The user has been successfully updated", "User has been updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _Mode = enMode.Update;

                lblTitle.Text = "Update user";
                this.Text = "Update user";

                _UserID = _User.UserID;

                lblUserID.Text = _UserID.ToString();

            }

            else
            {
                MessageBox.Show("Error occured while adding an user", "Error while adding the user" , MessageBoxButtons.OK , MessageBoxIcon.Error);
            }
        }

    
    }
}
