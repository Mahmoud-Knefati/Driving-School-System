using System;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Applications.Release_detained_license
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        private int _SelectedLicenseID = -1 ; 
        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = LicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            btnRelease.Enabled = false;
            _SelectedLicenseID = LicenseID;

            if (! ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained())
            {
                MessageBox.Show("The license is not detained", "not detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int DetainID = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.GetDetainmentID();

            if (DetainID == -1)
            {
                MessageBox.Show("Could not find detaining info", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsDetainedLicense DetainedLicense = clsDetainedLicense.Find(DetainID);

            lblDetainID.Text        = DetainedLicense.DetainID.ToString();
            lblDetainDate.Text      = DetainedLicense.DetainDate.ToShortDateString();
            lblApplicationFees.Text = clsApplicationType.Find(clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).Fees.ToString();
            lblLicenseID.Text       = LicenseID.ToString();
            lblCreatedBy.Text       = clsUser.FindByID(DetainedLicense.CreatedUserID).UserName;
            lblFineFees.Text        = DetainedLicense.FineFees.ToString();

            lblTotalFees.Text       = Convert.ToDecimal(lblApplicationFees.Text.Trim()) + Convert.ToDecimal(lblFineFees.Text.Trim()) + "";

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            int ReleaseApplicationID = ctrlLicenseInfoWithFilter1.SelectedLicenseInfo.Release(clsGlobal.CurrentUser.UserID);

            if (ReleaseApplicationID == -1)
            {
                MessageBox.Show("Releasment failed" , "Fail" , MessageBoxButtons.OK , MessageBoxIcon.Error);

            }

            else
            {
                MessageBox.Show("Releasment successed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRelease.Enabled = false;
                lblApplicationID.Text = ReleaseApplicationID.ToString();
            }
        }

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            if(_SelectedLicenseID == -1)
            {
                btnRelease.Enabled = false;
            }

            else
            {
                ctrlLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
                ctrlLicenseInfoWithFilter1.FilterEnabeld = false;
                btnRelease.Enabled = true;
            }
        }
    }
}
