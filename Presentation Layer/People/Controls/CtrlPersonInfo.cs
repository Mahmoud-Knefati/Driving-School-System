using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;

namespace PresentationLayer
{
    public partial class CtrlPersonInfo : UserControl
    {
        private clsPerson _Person;

        private int _PersonID = -1;

        public int PersonID 
        { 
            get 
            { 
                return _PersonID; 
            } 
        }

        public clsPerson SelectedPersonInfo
        {
            get 
            { 
                return _Person; 
            }
        }

        public CtrlPersonInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {

            if (!string.IsNullOrEmpty(_Person.ImagePath))
            {
                if (File.Exists(_Person.ImagePath)) 
                using (Image TempImg = Image.FromFile(_Person.ImagePath))
                {
                    pbPersonImage.Image = new Bitmap(TempImg);
                }
                else
                MessageBox.Show("Could not find this image: = " + _Person.ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else pbPersonImage.Image = lblGender.Text == "Male" ? Resources.Male_512 : Resources.Female_512;
        }

        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblFullName.Text = _Person.FullName;
            lblNationalNo.Text = _Person.NationalNo;
            lblGender.Text = _Person.Gender == 0 ? "Male" : "Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            lblCountry.Text = _Person.CountryInfo.CountryName;

            _LoadPersonImage();       
        }

        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lblPersonID.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblFullName.Text = "[????]";
            pbGender.Image = Resources.Man_32;
            lblGender.Text = "[????]";
            lblEmail.Text = "[????]";
            lblPhone.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblCountry.Text = "[????]";
            lblAddress.Text = "[????]";
            pbPersonImage.Image = Resources.Male_512;
        }

        public void LoadPersonData(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);

            if ( _Person == null )
            {
                MessageBox.Show("No person with ID " + PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetPersonInfo();
                return;
            }

            _PersonID = PersonID;
            _FillPersonInfo();   
            
        }


        public void LoadPersonData(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);

            if( _Person == null )
            {
                MessageBox.Show("No person with National No " + NationalNo , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetPersonInfo();
                return;
            }

            _PersonID = _Person.PersonID;
            _FillPersonInfo(); 
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPersonInfo _frmAddEditPersonInfo = new frmAddEditPersonInfo(_Person.PersonID);
            _frmAddEditPersonInfo.ShowDialog();

            LoadPersonData(_Person.PersonID);
        }

        private void gbPersonInformation_Enter(object sender, System.EventArgs e)
        {

        }
    }
}
