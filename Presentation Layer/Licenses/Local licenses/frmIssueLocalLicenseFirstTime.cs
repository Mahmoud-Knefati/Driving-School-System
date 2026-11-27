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

namespace PresentationLayer.Licenses.Local_licenses
{
    public partial class frmIssueLocalLicenseFirstTime : Form
    {
        private int _LocalLicenseApplicationID;
        private int _LicenseID;

        public frmIssueLocalLicenseFirstTime(int LocalLicenseApplicationID)
        {
            InitializeComponent();
            _LocalLicenseApplicationID = LocalLicenseApplicationID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmIssueLocalLicenseFirstTime_Load(object sender, EventArgs e)
        {
            if (! ctrlLocalLicenseApplicationInfo1.LoadLocalLicenseApplicationInfo(_LocalLicenseApplicationID))
                Close();


            if(! ctrlLocalLicenseApplicationInfo1.LocalLicenseApplication.DoesPassedAllTests())
            {
               MessageBox.Show("The applicant has not passed all tests " , "Can not issue a license" , MessageBoxButtons.OK , MessageBoxIcon.Error);

               Close();
            }

           int LicenseID = ctrlLocalLicenseApplicationInfo1.LocalLicenseApplication.GetActiveLicenseID();
           if (LicenseID != -1)
           {
                MessageBox.Show("You already has a license with ID = " + LicenseID, "Can not issue a license twice", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Close();

           }
        }


        private void btnIssue_Click(object sender, EventArgs e)
        {
            _LicenseID = ctrlLocalLicenseApplicationInfo1.LocalLicenseApplication.IssueLicenseForFirstTime(txtNotes.Text, clsGlobal.CurrentUser.UserID);
           
            if (_LicenseID != -1)
            {
                MessageBox.Show("New license was issued with ID " + _LicenseID, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }

            else
            {
                MessageBox.Show("Error occured while saving", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
