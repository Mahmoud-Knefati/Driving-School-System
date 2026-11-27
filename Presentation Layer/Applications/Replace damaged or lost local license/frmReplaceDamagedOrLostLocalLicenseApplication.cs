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
using PresentationLayer.Licenses.Local_licenses;

namespace PresentationLayer.Applications.Replace_damaged_or_lost_license
{
    public partial class frmReplaceDamagedOrLostLocalLicenseApplication : Form
    {
        private clsLicense.enIssueReasons _IssueReason;    // damaged or lost

        private int _NewLicenseID; 

        public frmReplaceDamagedOrLostLocalLicenseApplication()
        {
            InitializeComponent();
        }
       
        private void IssueReasonChanged(object sender, EventArgs e)
        {
            //This is a event .. it will be fired when user checks or uncheck the radio buttons

            if(rbLostLicense.Checked)
            {
                _IssueReason = clsLicense.enIssueReasons.ReplacementForLost;
                lblTitle.Text = "Replacement for lost lost license"; 
                lblAppicationFees.Text = clsApplicationType.Find(clsApplication.enApplicationType.ReplacementForLostDrivingLicense).Fees.ToString();
            }

            else if (rbDamagedLicense.Checked)
            {
                _IssueReason = clsLicense.enIssueReasons.ReplacementForDamaged;
                lblTitle.Text = "Replacement for lost damaged license";
                lblAppicationFees.Text = clsApplicationType.Find(clsApplication.enApplicationType.ReplacementForDamagedDrivingLicense).Fees.ToString();
            }
        }

        private void frmReplaceDamagedOrLostLicense_Load(object sender, EventArgs e)
        {
            rbDamagedLicense.Checked = true; 
            btnIssueReplacement.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowNewLicenseInfo.Enabled = false;
            lblApplicationDate.Text = DateTime.Today.ToShortDateString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int SelectedLicenseID)
        {
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = true;
            llShowNewLicenseInfo.Enabled = false;

            if (!ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                btnIssueReplacement.Enabled = false;
                MessageBox.Show("Your license is not active , select another one", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnIssueReplacement.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained())
            {
                MessageBox.Show("Your license has been detained , select another one", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            if (MessageBox.Show("Are you sure you want to issue a replacement for the license ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                 return;


            clsLicense NewLicense = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Replace(_IssueReason , clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Error occured while issuing license for replacement", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _NewLicenseID = NewLicense.ID;
            lblReplacedLicenseID.Text = _NewLicenseID.ToString();
            lblLicenseReplacementApplicationID.Text = NewLicense.BaseApplicationID.ToString();
            llShowNewLicenseInfo.Enabled = true;
            btnIssueReplacement.Enabled  = false;
            gbReplacementFor.Enabled     = false;
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
