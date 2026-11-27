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
using PresentationLayer.Licenses.Local_licenses;
using PresentationLayer.Licenses;

namespace PresentationLayer.Applications.Renew_local_license
{
    public partial class frmRenewLocalLicenseApplication : Form
    {
        private int _NewLicenseID = -1 ;

        public frmRenewLocalLicenseApplication()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmRenewLocalLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlLicenseInfoWithFilter1.txtLicenseIDFocus();
            llShowLicensesHistory.Enabled = llShowNewLicenseInfo.Enabled = btnRenew.Enabled = false;
           lblApplicationDate.Text = lblIssueDate.Text = DateTime.Now.ToShortDateString();
           lblApplicationFees.Text = clsApplicationType.Find(clsApplication.enApplicationType.RenewDrivingLicense).Fees.ToString();
           lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int SelectedLicenseID)
        {
           _NewLicenseID = -1;

           lblOldLicenseID.Text = SelectedLicenseID.ToString();

            lblExpirationDate.Text = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.ExpirationDate.ToShortDateString();

           lblLicenseFees.Text  = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.PaidFees.ToString();

           lblTotalFees.Text = (decimal.Parse(lblLicenseFees.Text) + decimal.Parse(lblApplicationFees.Text)).ToString();

            txtNotes.Text = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Notes;

            btnRenew.Enabled =  llShowNewLicenseInfo.Enabled = false;
            llShowLicensesHistory.Enabled = true;

            if (! ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected license is not active", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained())
            {
                MessageBox.Show("Selected license is detained", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (! ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsExpired())
            {
                MessageBox.Show("Selected license is not yet expired , it will expire on  " +
                    ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.ExpirationDate.ToShortDateString(), "Not allowed" , MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            btnRenew.Enabled = llShowLicensesHistory.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Renew(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if (NewLicense != null)
            {
                lblRenewedLicenseID.Text = NewLicense.ID.ToString();
                lblRenewedLicenseApplicationID.Text = NewLicense.BaseApplicationID.ToString();
                lblExpirationDate.Text = NewLicense.ExpirationDate.ToShortDateString();
                llShowNewLicenseInfo.Enabled = true;
                btnRenew.Enabled = false;
                _NewLicenseID = NewLicense.ID;
                MessageBox.Show("Your license has been renewed", "Suucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("An error occured while renewing", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Driver.Person.PersonID);
            frm.ShowDialog();
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
             frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }
    }
}