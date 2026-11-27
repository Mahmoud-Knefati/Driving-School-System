using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;
using System.IO;

namespace PresentationLayer.Licenses.Local_licenses.Controls
{
    public partial class ctrlLicenseInfo : UserControl
    {
        public ctrlLicenseInfo()
        {
            InitializeComponent();
        }

        private clsLicense _License;
        private int        _LicenseID;

        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }

        public clsLicense License
        {
            get
            {
                return _License;
            }
        }

        public bool LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;

             _License = clsLicense.FindByLicenseID(_LicenseID);

            if (_License == null)
            {
               MessageBox.Show("We could not find license with ID " + _LicenseID , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
               return false;
            }

            lblClass.Text = _License.LicenseClass.ClassName;
            lblName.Text  = _License.Driver.FullName;
            lblLicenseID.Text  = _LicenseID.ToString();
            lblNationalNo.Text = _License.Driver.NationalNo;

            switch (_License.Driver.Gender)
            {
                case "Male":
                    pbGender.Image = Resources.Man_32;
                    pbPersonImage.Image = Resources.Male_512;
                    break;

                case "Female":
                    pbGender.Image = Resources.Woman_32;
                    pbPersonImage.Image = Resources.Female_512;
                    break;
            }

            lblGender.Text = _License.Driver.Gender;

            if (!string.IsNullOrEmpty(_License.Driver.ImagePath))
            {
                if(File.Exists(_License.Driver.ImagePath))
                using (Image TempImg = Image.FromFile(_License.Driver.ImagePath))
                {
                    pbPersonImage.Image = new Bitmap(TempImg);
                }
            }

            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = Enum.Format(typeof(clsLicense.enIssueReasons), _License.IssueReason, "G");

            if (_License.Notes == string.Empty)
            {
                lblNotes.Text = "No Notes"; 
            }
            else
            {
                lblNotes.Text = _License.Notes;
            }
           
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.Driver.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsDetained.Text = _License.IsDetained() ? "Yes" : "No";

            return true;
        }
    }
}
