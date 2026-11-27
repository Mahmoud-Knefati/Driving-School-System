using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PresentationLayer.Licenses.Local_licenses;

namespace PresentationLayer.Licenses.Detain_license
{
    public partial class frmDetainLicense : Form
    {
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = ! char.IsDigit(e.KeyChar) && ! char.IsControl(e.KeyChar);
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                errorProvider1.SetError(txtFineFees, "Fees can't be empty");
                e.Cancel = true ;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, "");
                e.Cancel= false;
            }
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Today.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            btnDetain.Enabled = llShowLicenseInfo.Enabled = llShowLicensesHistory.Enabled = false;
        }

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            lblLicenseID.Text = LicenseID.ToString();
            if (ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained())
            {
                MessageBox.Show("The license has already detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The license is not active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFineFees.Focus();
            btnDetain.Enabled = llShowLicensesHistory.Enabled = llShowLicenseInfo.Enabled = true;
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Check the red icons you missed filling data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int DetainID = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToInt32(txtFineFees.Text.Trim()), clsGlobal.CurrentUser.UserID);

            if (DetainID == -1)
            {
                MessageBox.Show("Error occured while detaining the license", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                MessageBox.Show("Successfully detained", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblDetainID.Text = DetainID.ToString();
                btnDetain.Enabled = false;
            }
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Driver.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.ID);
            frm.ShowDialog();
        }
    }
}
