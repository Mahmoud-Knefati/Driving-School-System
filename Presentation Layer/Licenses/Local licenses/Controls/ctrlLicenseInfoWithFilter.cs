using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Licenses.Local_licenses.Controls
{
    public partial class ctrlLicenseInfoWithFilter : UserControl
    {
        public ctrlLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        public clsLicense SelectedLicenseInfo
        {
            get
            {
                return ctrlLicenseInfo1.License;
            }
        }

        private bool _FilterEnabeld = true; 

        public bool FilterEnabeld
        {
            set
            {
                _FilterEnabeld = value;
                gbFilter.Enabled = value;
            }

            get
            {
                return _FilterEnabeld;
            }
        }

        public event Action<int> OnLicenseSelected;

        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }

        public bool txtLicenseIDFocus()
        {
             return txtLicenseID.Focus();
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = ! char.IsDigit(e.KeyChar) && ! char.IsControl(e.KeyChar);

            if(e.KeyChar == (char) 13)
            {
                btnFindLicense.PerformClick();
            }
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();

            if (ctrlLicenseInfo1.LoadLicenseInfo(LicenseID))
            {
                if (OnLicenseSelected != null && _FilterEnabeld)
                LicenseSelected(ctrlLicenseInfo1.License.ID);
            }
        }

        private void btnFindLicense_Click(object sender, EventArgs e)
        {
            if (! ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid put the mouse over the red icons" , "" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseID.Focus();
                return;
            }

            LoadLicenseInfo(int.Parse(txtLicenseID.Text.Trim()));
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLicenseID.Text.Trim()))
            {
                errorProvider1.SetError(txtLicenseID, "Enter a license ID");
                e.Cancel = true;
            }

            else
            {
                errorProvider1.SetError(txtLicenseID, "");
                e.Cancel = false;
            }
        }
    }
}
