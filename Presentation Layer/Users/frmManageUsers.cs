using System;
using System.Data;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class frmManageUsers : Form
    {
        private enum _enFiltrationOptions { None  , UserID , UserName , PersonID , FullName , IsActive };


        private _enFiltrationOptions _SelectedFiltrationOptionAsEnum;


        private static DataTable _dtAllUsers = clsUser.GetAllUsers();


        private DataTable _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "PersonID", "FullName" , "UserName", "IsActive");


        public frmManageUsers()
        {
            InitializeComponent();
        }


        private void _RefreshUsersList()
        {
            _dtAllUsers = clsUser.GetAllUsers();
            _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "PersonID", "FullName", "UserName", "IsActive");

            dgvUsers.DataSource = _dtUsers;
            lblNumberOfRecords.Text = _dtUsers.Rows.Count.ToString();
        }


        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            dgvUsers.DataSource = _dtUsers;
            lblNumberOfRecords.Text = _dtUsers.Rows.Count.ToString();
            cbFiltrationOptions.SelectedIndex = 0;
            cbIsActiveOptions.SelectedIndex = 0;
            txtFilterValue.Visible = false;

            dgvUsers.Columns[0].HeaderText = "User ID";

            dgvUsers.Columns[1].HeaderText = "ApplicantPerson ID";
            dgvUsers.Columns[1].Width = 120;


            dgvUsers.Columns[2].HeaderText = "Full name";
            dgvUsers.Columns[2].Width = 325;

         


            dgvUsers.Columns[3].HeaderText = "User name";
            dgvUsers.Columns[3].Width = 120;

            dgvUsers.Columns[4].HeaderText = "Is active";
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();

            _RefreshUsersList();
        }


        private _enFiltrationOptions _GetFiltrationOptionAsEnum()
        {
            switch (cbFiltrationOptions.SelectedItem.ToString())
            {
                case "User ID":
                    return _enFiltrationOptions.UserID;
                   

                case "User name":
                    return _enFiltrationOptions.UserName;
                   

                case "ApplicantPerson ID":
                    return _enFiltrationOptions.PersonID;
                   

                case "Full name":
                    return _enFiltrationOptions.FullName;
                   

                case "Is active":
                    return _enFiltrationOptions.IsActive;


                default:
                    return _enFiltrationOptions.None;
            }          
        }


        private string _GetFiltrationOptionAsString()
        {
            switch (_SelectedFiltrationOptionAsEnum)
            {
                case _enFiltrationOptions.UserID:
                    return "UserID";


                case _enFiltrationOptions.UserName:
                    return "UserName";


                case _enFiltrationOptions.PersonID:
                    return "PersonID";


                case _enFiltrationOptions.FullName:
                    return "FullName";

                case _enFiltrationOptions.IsActive:
                    return "IsActive";

                default:
                    return "None"; 
            }
        }


        private void _Filter()
        {
            if (_SelectedFiltrationOptionAsEnum != _enFiltrationOptions.IsActive)
            {
                if (string.IsNullOrEmpty(txtFilterValue.Text))
                {
                    _dtUsers.DefaultView.RowFilter = "";
                    lblNumberOfRecords.Text = dgvUsers.Rows.Count.ToString();
                    return;
                }

                string SelectedFiltrationOptionAsString = _GetFiltrationOptionAsString();

                if (_SelectedFiltrationOptionAsEnum == _enFiltrationOptions.PersonID || _SelectedFiltrationOptionAsEnum == _enFiltrationOptions.UserID)
                { 
                    _dtUsers.DefaultView.RowFilter = SelectedFiltrationOptionAsString + " = " + txtFilterValue.Text;
                }

                else
                {
                    _dtUsers.DefaultView.RowFilter = SelectedFiltrationOptionAsString + " LIKE '" + txtFilterValue.Text.Trim() + "%'";
                }
            }
            else 
            {
                switch (cbIsActiveOptions.SelectedItem.ToString())
                {
                    case "All":
                       _dtUsers.DefaultView.RowFilter = "";
                       break;

                    case "Yes":
                        _dtUsers.DefaultView.RowFilter = "IsActive = true";
                        break;

                    case "No":
                        _dtUsers.DefaultView.RowFilter = "IsActive = false";
                        break;
                }
            }

            lblNumberOfRecords.Text = dgvUsers.Rows.Count.ToString();
        }


        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Visible)  
            _Filter();
        }


        private void cbFiltrationOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
           _SelectedFiltrationOptionAsEnum = _GetFiltrationOptionAsEnum();

           txtFilterValue.Visible = ! (_SelectedFiltrationOptionAsEnum == _enFiltrationOptions.None || _SelectedFiltrationOptionAsEnum == _enFiltrationOptions.IsActive);

           cbIsActiveOptions.Visible = _SelectedFiltrationOptionAsEnum == _enFiltrationOptions.IsActive;

            txtFilterValue.Focus();
            txtFilterValue.Clear();


           _dtUsers.DefaultView.RowFilter = "";
        }


        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_SelectedFiltrationOptionAsEnum == _enFiltrationOptions.UserID || _SelectedFiltrationOptionAsEnum == _enFiltrationOptions.PersonID)
            {
                e.Handled = char.IsLetter(e.KeyChar) || char.IsSeparator(e.KeyChar);
            }
        }


        private void cbIsActiveOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIsActiveOptions.Visible)
            _Filter();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;

            if(clsUser.Delete(UserID))
            { 
                MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                _RefreshUsersList();
            }

            else 
            { 
                MessageBox.Show("User is not deleted due to data connected to it", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshUsersList();
        }
    }
}
