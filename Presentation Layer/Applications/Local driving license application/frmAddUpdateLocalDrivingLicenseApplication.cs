using System;
using System.Data;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Applications.Local_driving_license_application
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        private int _LocalLicenseApplicationID = -1;

        private clsLocalLicenseApplication _LocalLicenseApplication; 

        private enum _enMode { Add, Update };
        private      _enMode _Mode;

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenceClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClasses.Items.Add(row["ClassName"]);
            }

        }

        private void _LoadInitialValues()
        {
            lblApplicationFees.Text = ((int)_LocalLicenseApplication.PaidFees).ToString();
            _FillLicenseClassesInComboBox();

            if (_Mode == _enMode.Add)
            {
                lblApplicationDate.Text = DateTime.Today.ToShortDateString();
                cbLicenseClasses.SelectedIndex = 2;
                lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            }

            else
            {
                lblApplicationDate.Text                  = _LocalLicenseApplication.Date.ToShortDateString();
                cbLicenseClasses.SelectedIndex           = _LocalLicenseApplication.LicenseClass.LicenseClassID - 1;
                lblCreatedByUser.Text                    = clsUser.FindByID(_LocalLicenseApplication.CreatedByUserID).UserName;

                lblLocalDrivingLicenseApplicationID.Text = _LocalLicenseApplicationID.ToString();
            }
        }

        private bool _FindNewOrCompletedLocalLicenseApplicationWithSamePersonAndLicenseClass()
        {
            clsLocalLicenseApplication NewOrComplettedLocalLicenseApplication = clsLocalLicenseApplication.Find(_LocalLicenseApplication.Person.PersonID, _LocalLicenseApplication.LicenseClass.LicenseClassID);

            if (NewOrComplettedLocalLicenseApplication == null)
                return false;

            if (NewOrComplettedLocalLicenseApplication.Status == clsApplication.enApplicationStatus.New)
            {
                MessageBox.Show
                ("Choose another license class , the selected person already has an active application for the selected application with ID = " + NewOrComplettedLocalLicenseApplication.ApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (NewOrComplettedLocalLicenseApplication.Status == clsApplication.enApplicationStatus.Completed)
            {
                MessageBox.Show
                ("Person already has a license with the same applied driving class , choose different license class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            return true;
        }


        private void _FillTheApplicationObject()
        {
            if (_Mode == _enMode.Add)
            {
                _LocalLicenseApplication.Person = ctrlPersonInfoWithFilter1.SelectedPersonInfo;
                _LocalLicenseApplication.Status = clsApplication.enApplicationStatus.New;
            }

            _LocalLicenseApplication.LicenseClass = clsLicenseClass.Find(cbLicenseClasses.SelectedIndex + 1);
        }


        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = _enMode.Add;

            _LocalLicenseApplication        = new clsLocalLicenseApplication();
            tbApplicationInfo.Enabled       = false;

            lblTitle.Text = this.Text       = "New local driving license application";
        }


        public frmAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();

            _LocalLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _Mode = _enMode.Update;

            _LocalLicenseApplication = clsLocalLicenseApplication.Find(_LocalLicenseApplicationID);
            lblTitle.Text = this.Text       = "Update local driving license application";

            btnSave.Enabled = true;
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
            ctrlPersonInfoWithFilter1.LoadPersonInfo(_LocalLicenseApplication.Person.PersonID);
        }


        private void btnClose_Click(object sender, System.EventArgs e)
        {        
            this.Close();
        }


        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, System.EventArgs e)
        {
            _LoadInitialValues();
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if(ctrlPersonInfoWithFilter1.SelectedPersonInfo == null)
            {
                MessageBox.Show("Please select a person" , "Select a person" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }

            btnSave.Enabled = tbApplicationInfo.Enabled = true;
            tabControl1.SelectedTab = tbApplicationInfo;
        }


        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int SelectedPersonID)
        {
            if (SelectedPersonID == -1)
            {
                btnSave.Enabled = tbApplicationInfo.Enabled = false;
            }   
            else if(tbApplicationInfo.Enabled == true)
            {
                btnSave.Enabled = true;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            _FillTheApplicationObject();

            if (_FindNewOrCompletedLocalLicenseApplicationWithSamePersonAndLicenseClass())
                return;


            if (_LocalLicenseApplication.Save())
            {
                lblLocalDrivingLicenseApplicationID.Text = _LocalLicenseApplication.LocalLicenseApplicationID.ToString();

                MessageBox.Show("Data saved successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error : Data is not saved successfully" , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
            }

        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterFocus();
        }

        private void ctrlPersonInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
