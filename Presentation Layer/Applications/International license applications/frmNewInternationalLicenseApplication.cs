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
using PresentationLayer.Licenses;
using PresentationLayer.Licenses.International_licenses;
using PresentationLayer.Licenses.Local_licenses;
using PresentationLayer.Licenses.Local_licenses.Controls;

namespace PresentationLayer.Applications.International_license_applications
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _InternationalLicenseID; 

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            lblLocalLicenseID.Text                  = LicenseID.ToString();
            lblShowLicensesHistory.Enabled          = true;
            lblShowInternationalLicenseInfo.Enabled = false;
            btnIssueInternationalLicense.Enabled    = false;

            if (ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassID != 3)  // Ordinary driving license
            {
                MessageBox.Show("The license class is not 3 , select another one", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int InternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID);

            if (InternationalLicenseID != -1)
            {
                _InternationalLicenseID = InternationalLicenseID;
                lblShowInternationalLicenseInfo.Enabled = true;
                MessageBox.Show("The applicant has already international license class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (! ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Your license is not active , select another one" , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained())
            {
                MessageBox.Show("Your license has been deactivated , select another one", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnIssueInternationalLicense.Enabled = true;
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = lblIssueDate.Text = DateTime.Today.ToShortDateString();
            lblFees.Text            = clsApplicationType.Find(clsApplication.enApplicationType.NewInternationalDrivingLicense).Fees.ToString(); 
            lblExpirationDate.Text  = DateTime.Today.AddYears(1).ToShortDateString();
            lblCreatedBy.Text       = clsGlobal.CurrentUser.UserName;
        }

        private void btnIssueInternationalLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsInternationalLicense InternationalLicense = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IssueInternationalLicense(clsGlobal.CurrentUser.UserID);

            if (InternationalLicense != null)
            {
                MessageBox.Show("The international license was succesfully issued" , "Issued" , MessageBoxButtons.OK , MessageBoxIcon.Information);   
                lblInternationalLicenseApplicationID.Text = InternationalLicense.ApplicationID.ToString();
                lblInternationalLicenseID.Text            = InternationalLicense.ID.ToString();
                btnIssueInternationalLicense.Enabled = false;
                lblShowInternationalLicenseInfo.Enabled = true;
            }

            else
            {
                MessageBox.Show("An error occured while issuing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }

        private void lblShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Driver.PersonID);
            frm.ShowDialog();
        }

        private void frmNewInternationalLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlLicenseInfoWithFilter1.txtLicenseIDFocus();
        }
    }
}
