using System;
using System.ComponentModel;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;
using System.IO;
using System.Data;
using System.Drawing;


namespace PresentationLayer
{
    public partial class frmAddEditPersonInfo : Form
    {
        private enum enMode { AddNew, Update };
        private enMode _Mode;

        public delegate void DataBackEventHandler(int PersonID);

        public event DataBackEventHandler DataBack;


        private int _PersonID = default;
        private clsPerson _Person = null;

        private void _LoadData()
        {
            _InitializedtpBirthday();

            _InitializeComboBoxWithCountries();

            cbCountries.SelectedItem = "Syria";

            if(_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                return; 
            }
            
            lblTitle.Text = "Update person";

            _Person = clsPerson.Find(_PersonID);

             lblPersonID.Text = _PersonID.ToString();

             txtFirstName.Text  = _Person.FirstName;

             txtSecondName.Text = _Person.SecondName;

             txtThirdName.Text  = _Person.ThirdName;

             txtLastName.Text   = _Person.LastName;

             txtNationalNo.Text = _Person.NationalNo;

             txtEmail.Text      = _Person.Email;

             txtPhone.Text       = _Person.Phone;

             txtAddress.Text     = _Person.Address;

             dtpBirthday.Value = _Person.DateOfBirth;

             if (_Person.Gender == 1)
             {
                rbFemale.Checked = true;
             }

             else
             {
                rbMale.Checked   = true; 
             }

            cbCountries.SelectedItem = _Person.CountryInfo.CountryName;

            if (!string.IsNullOrEmpty(_Person.ImagePath))
            {         
                using (Image TempImg = Image.FromFile(_Person.ImagePath))
                {
                    pbPersonImage.Image = new Bitmap(TempImg);
                    llRemoveImage.Visible = true;
                }
            }
            else pbPersonImage.Image = rbMale.Checked ? Resources.Male_512 : Resources.Female_512;
        }

        public frmAddEditPersonInfo()
        {
             InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddEditPersonInfo(int PersonID)
        {
             InitializeComponent();

            _Mode = enMode.Update;
            _PersonID = PersonID;
        }

        private bool _DeleteOldImgFromFile()
        {
            if(!string.IsNullOrEmpty(_Person.ImagePath))
            {
                try
                {
                    File.Delete(_Person.ImagePath);
                    return true;
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message , "Error deleting image" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }


        private bool _CpyNewImgToFile()
        {
            if(pbPersonImage.ImageLocation == string.Empty)      // The image has not changed or set
                    return true; 

            string Source = pbPersonImage.ImageLocation;


            if(clsUtil.CopyImageToProjectImageFile(ref Source))
            {
                pbPersonImage.ImageLocation = Source;
                return true;
            }

            else
            {
                return false;
            }
        }

        private bool _HandleImage()
        {
           return _CpyNewImgToFile() && _DeleteOldImgFromFile();
        }


        private int _GetSelectedCountryIndex()
        {
            return cbCountries.SelectedIndex + 1;
        }


        private void _InitializedtpBirthday()
        {
            dtpBirthday.MaxDate = DateTime.Today.AddYears(-18);
            dtpBirthday.Value = dtpBirthday.MaxDate;
            dtpBirthday.MinDate = DateTime.Today.AddYears(-100);
        }


        private void _InitializeComboBoxWithCountries()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountries.Items.Add(row["CountryName"]);
            }
        }


        private byte _GetGender()
        {
            return (byte) (rbMale.Checked ? 0 : 1);
        }


        private void frmAddEditPersonInfo_Load(object sender, EventArgs e)
        {
            _LoadData();          
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void rbButton_CheckedChanged(object sender, EventArgs e)
        {
            //Radio button Male , Radio button Female , Link label Remove
            //will call this event

           pbPersonImage.Image = rbMale.Checked ? Resources.Male_512 : Resources.Female_512;
           pbPersonImage.ImageLocation = string.Empty;
           llRemoveImage.Visible = false;
        }


        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            //text box first , text box second , text box third , text box last
            //will call this event

            TextBox Name = (TextBox)sender;

            if (Name.Tag.ToString() == "Third name" && Name.Text == string.Empty)
                return; 

            if(!clsValidation.IsName(Name.Text.Trim()))
            {
                e.Cancel = true;

                if(Name.Text == string.Empty) 
                errorProvider.SetError(Name, Name.Tag.ToString() + " is required");

                else
                errorProvider.SetError(Name, Name.Tag.ToString() + " must start with capital letter and can be followed by small letters");
            }

            else
            {
                e.Cancel = false;
                errorProvider.SetError(Name, "");
            }
        }


        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider.SetError(txtNationalNo,  "National number is required");
            }                               

            else if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
            {               
                e.Cancel = true;
                errorProvider.SetError(txtNationalNo, "National number is used for another person");
            } 
            else
            {
                e.Cancel = false;
                errorProvider.SetError(txtNationalNo, "");
            }
        }


        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (clsValidation.ValidateInteger(txtPhone.Text.Trim()))
            {
                e.Cancel = false;
                errorProvider.SetError(txtPhone, "");
            }

            else
            {
                e.Cancel = true;
                errorProvider.SetError(txtPhone, "Invalid phone number");
            }
        }


        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == string.Empty)
                return;

            if(clsValidation.ValidateEmail(txtEmail.Text.Trim()))
            {
                e.Cancel = false;
                errorProvider.SetError(txtEmail, "");
            }

            else
            {
                e.Cancel = true;
                errorProvider.SetError(txtEmail, "Invalid email");
            }
        }


        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog.InitialDirectory = @"C:\Users\SrajAldeen-Co\Downloads";

            openFileDialog.Title = "Open";

           // openFileDialog.FileName = "";

           // openFileDialog.DefaultExt = ".png";

            openFileDialog.Filter = "jpg files (*.jpg)|*.jpg|png files (*.png)|*.png|heic files(*.heic)|*.heic";

            openFileDialog.FilterIndex = 2;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (Image TempImg = Image.FromFile(openFileDialog.FileName))
                {
                    //pbPersonImage.Image = new Bitmap(TempImg);
                    //pbPersonImage.ImageLocation = openFileDialog.FileName;

                    pbPersonImage.Load(openFileDialog.FileName);    
                    llRemoveImage.Visible = true;
                   
                }           
            }
        }


        private void _LoadDataToPersonObject()
        {
            _Person.PersonID = _PersonID;
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.NationalNo = txtNationalNo.Text;
            _Person.Email = txtEmail.Text;
            _Person.Phone = txtPhone.Text;
            _Person.Address = txtAddress.Text;
            _Person.DateOfBirth = dtpBirthday.Value;
            _Person.CountryID = _GetSelectedCountryIndex();
            _Person.Gender = _GetGender();

          
            _Person.ImagePath = pbPersonImage.ImageLocation;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid , put the mouse over the red icon(s) to see the error", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandleImage())
                return; 

            _LoadDataToPersonObject();

            if(_Person.Save())
            {
                MessageBox.Show("Saving was successful", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblPersonID.Text = _Person.PersonID.ToString();
                lblTitle.Text = "Update person";
                DataBack?.Invoke( _Person.PersonID);
            }

            else
            {
                MessageBox.Show("You probably missed required data", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if(txtAddress.Text.Trim() == string.Empty)
            {
                e.Cancel = true;
                errorProvider.SetError(txtAddress, "Address is required");
            }

            else
            {
                e.Cancel= false;
                errorProvider.SetError(txtAddress, "");
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
