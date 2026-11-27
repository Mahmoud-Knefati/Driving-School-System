using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;

namespace PresentationLayer.Licenses.International_licenses.Controls
{
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        private clsInternationalLicense _InternationalLicense;

        private int _InternationalLicenseID;

        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (!string.IsNullOrEmpty(_InternationalLicense.Driver.ImagePath))
            {
                if (File.Exists(_InternationalLicense.Driver.ImagePath))
                {
                    pbPersonImage.Image = Image.FromFile(_InternationalLicense.Driver.ImagePath);
                }
                   
                else
                    MessageBox.Show("Could not find this image: = " + _InternationalLicense.Driver.ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else pbPersonImage.Image = lblGender.Text == "Male" ? Resources.Male_512 : Resources.Female_512;
        }

        private bool _LoadInternationalLicenseInfo()
        {
            try
            {
                lblName.Text = _InternationalLicense.Driver.FullName;

                lblLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();

                lblNationalNo.Text = _InternationalLicense.Driver.NationalNo;

                lblGender.Text = _InternationalLicense.Driver.Gender;

                pbGender.Image = _InternationalLicense.Driver.Gender == "Male" ? Resources.Man_32 : Resources.Woman_32;

                _LoadPersonImage();

                lblIssueDate.Text = _InternationalLicense.IssueDate.ToShortDateString();

                lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();

                lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";

                lblDateOfBirth.Text = _InternationalLicense.Driver.DateOfBirth.ToShortDateString();

                lblDriverID.Text = _InternationalLicense.DriverID.ToString();

                lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToShortDateString();
            }

            catch
            {
                MessageBox.Show("An error occured while loading the data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public bool LoadInfo(int InternationalLicenseID)
        {
            lblInternationalLicenseID.Text = InternationalLicenseID.ToString();

            clsInternationalLicense InternationalLicense = clsInternationalLicense.Find(InternationalLicenseID);

            if (InternationalLicense == null)
            {
                MessageBox.Show("Could not find International license with ID " + InternationalLicenseID , "Not found" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return false;
            }

            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = InternationalLicense;

            return _LoadInternationalLicenseInfo();
        }
    }
}
