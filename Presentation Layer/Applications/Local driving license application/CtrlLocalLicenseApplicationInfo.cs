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

namespace PresentationLayer.Applications.Local_driving_license_application
{
    public partial class CtrlLocalLicenseApplicationInfo : UserControl
    {
        private clsLocalLicenseApplication _LocalLicenseApplication;

        public CtrlLocalLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public clsLocalLicenseApplication LocalLicenseApplication
        {
            get
            {
                return _LocalLicenseApplication;
            }
        }


        public bool LoadLocalLicenseApplicationInfo(int LocalLicenseApplicationID)
        {
            _LocalLicenseApplication = clsLocalLicenseApplication.Find(LocalLicenseApplicationID);

            if (_LocalLicenseApplication == null)
            {
                MessageBox.Show("Can not load your application data" , "Your application has not found" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return false; 
            }

            ctrlBaseApplicationInfo1.LoadBaseApplication(_LocalLicenseApplication);

            lblLocalLicenseApplicationID.Text = _LocalLicenseApplication.LocalLicenseApplicationID.ToString();

            lblLicenseClass.Text              = _LocalLicenseApplication.LicenseClass.ClassName;

            int PassedTestsCount = _LocalLicenseApplication.GetPassedTestsCount();

            lblNumberOfPassedTests.Text = PassedTestsCount.ToString();

            llShowLicenseInfo.Enabled = PassedTestsCount == 3 && _LocalLicenseApplication.Status == clsApplication.enApplicationStatus.Completed;

            return true;
        }
    }
}
