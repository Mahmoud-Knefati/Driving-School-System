using System;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;

namespace PresentationLayer.Tests.Controls
{
    public partial class ctrlScheduleTest : UserControl
    {
        private enum _enMode { Add , Update};
        private _enMode _Mode; 

        private enum _enCreationMode { FirstTimeSchedule , RetakeTestSchedule}; 
        private _enCreationMode _CreationMode;

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        private int _LocalLicenseApplicationID;
        private clsLocalLicenseApplication _LocalLicenseApplication;
        private clsTestType.enTestTypes _TestTypeID;
        private int _AppointmentID;
        private clsTestAppointment _TestAppointment;

        public clsTestType.enTestTypes TestTypeID
        {
            get
            {
                return _TestTypeID;
            }

            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestTypes.VisionTest:
                        gbTestType.Text = "Vision test"; 
                        pbTestType.Image = Resources.Vision_512;
                        break;

                    case clsTestType.enTestTypes.WrittenTest:
                        gbTestType.Text = "Writing test";
                        pbTestType.Image = Resources.Written_Test_512;
                        break;

                    case clsTestType.enTestTypes.StreetTest:
                        gbTestType.Text = "Street test";
                        pbTestType.Image = Resources.driving_test_512;
                        break;
                }
            }
        }

        private bool _LoadTestAppointmentData()
        {
            if (_TestAppointment == null)
            {
                MessageBox.Show("No appointment with ID = " + _AppointmentID , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }

            if (DateTime.Compare(DateTime.Today, _TestAppointment.Date) < 0)
            {
                dtpTestDate.MinDate = DateTime.Today;
            }
            else
            {
                dtpTestDate.MinDate = _TestAppointment.Date;
            }

            dtpTestDate.Value = _TestAppointment.Date;

            lblFees.Text = _TestAppointment.PaidFees.ToString();

            if (_CreationMode == _enCreationMode.RetakeTestSchedule)
            {
                lblRetakeTestApplicationID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                lblRetakeTestApplicationFees.Text = _TestAppointment.RetakeTestApplication.PaidFees.ToString();
            }

            return true;
        }
       
        public void LoadInfo(int LocalLicenseApplicationID , int AppointmentID)
        {
            if(AppointmentID == -1)
            {
                _TestAppointment = new clsTestAppointment();
                _Mode = _enMode.Add;
            }
            else
            {
                _AppointmentID = AppointmentID;
                _TestAppointment = clsTestAppointment.Find(_AppointmentID);
                _Mode = _enMode.Update;
            }

            _LocalLicenseApplicationID = LocalLicenseApplicationID;
            _LocalLicenseApplication = clsLocalLicenseApplication.Find(LocalLicenseApplicationID);
          

            lblLocalLicenseApplicationID.Text =  LocalLicenseApplicationID.ToString() ;
            lblDrivingClass.Text              = _LocalLicenseApplication.LicenseClass.ClassName;
            lblName.Text                      = _LocalLicenseApplication.Person.FullName   ;
            lblTrial.Text                     = _LocalLicenseApplication.CountAttemptsForTest(TestTypeID).ToString();

            if (_Mode == _enMode.Update)
            {
                _CreationMode = _TestAppointment.RetakeTestApplicationID != -1 ?
                    _enCreationMode.RetakeTestSchedule : _enCreationMode.FirstTimeSchedule;
            }

            else
            {
                _CreationMode = _LocalLicenseApplication.DoesTriedTestAtLeastOnce(TestTypeID) ?
                   _enCreationMode.RetakeTestSchedule : _enCreationMode.FirstTimeSchedule;
            }

            if (_CreationMode == _enCreationMode.RetakeTestSchedule)
            {
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "schedule Retake test ";
                lblRetakeTestApplicationID.Text = "Not set yet";
            }

            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "schedule Test ";
                lblRetakeTestApplicationFees.Text = "0";
                lblRetakeTestApplicationID.Text = "N/A"; 
            }

            if (_Mode == _enMode.Add)
            {
                dtpTestDate.MinDate = DateTime.Today;

                lblFees.Text = clsTestType.Find(TestTypeID).Fees.ToString();

                if (_CreationMode == _enCreationMode.RetakeTestSchedule)
                {
                    lblRetakeTestApplicationFees.Text = clsApplicationType.Find(clsApplication.enApplicationType.RetakeTest).Fees.ToString();
                }
            }

            else
            {
                if (!_LoadTestAppointmentData())
                    return; 
            }


            lblTotalFees.Text = (Convert.ToDecimal(lblFees.Text) + Convert.ToDecimal(lblRetakeTestApplicationFees.Text)).ToString();

            if (!_HandleThereIsActiveAppointment())
                return; 

            if (!_HandleTestWasTaken())
                return;

            if (!_HandlePreviousTestWasPassed())
                return;
        }

        private bool _HandleThereIsActiveAppointment()
        {
            if(_Mode == _enMode.Add && _LocalLicenseApplication.HasScheduledTest(TestTypeID))
            {                       
                lblUserMessage.Text = "The user has already scheduled for an appointment for this test";
                btnSave.Enabled = false;
                lblUserMessage.Visible = true;
                dtpTestDate.Enabled = false;
                return false;
            }

            return true;
        }

        private bool _HandleTestWasTaken()
        {
            if(_TestAppointment.HasTheTestBeenCompleted())
            {
                lblUserMessage.Text = "Person already sat for the test, appointment locked.";
                btnSave.Enabled = false;
                lblUserMessage.Visible = true;
                dtpTestDate.Enabled = false;
                return false;
            }

            return true;
        }

        private bool _HandlePreviousTestWasPassed()
        {
            if (TestTypeID == clsTestType.enTestTypes.VisionTest)
            {
                return true;        
            }

            if(TestTypeID == clsTestType.enTestTypes.WrittenTest)
            {
                 if (! _LocalLicenseApplication.HasPassedTest(clsTestType.enTestTypes.VisionTest))
                 {
                    lblUserMessage.Text    = "You can not schedule a test before passing the vision test";
                    lblUserMessage.Visible = true;
                    btnSave.Enabled     = false;
                    dtpTestDate.Enabled = false;
                    return false;
                 }
            }

            if (TestTypeID == clsTestType.enTestTypes.StreetTest)
            {
                if (!_LocalLicenseApplication.HasPassedTest(clsTestType.enTestTypes.WrittenTest))
                {
                    lblUserMessage.Text = "You can not schedule a test before passing the writing test";
                    lblUserMessage.Visible = true;
                    dtpTestDate.Enabled = false;
                    return false;
                }
            }

            return true ;
        }

        private bool _HandleRetakeTestApplication()
        {
            if(_Mode == _enMode.Add && _CreationMode == _enCreationMode.RetakeTestSchedule)
            {
                clsApplication RetakeTestApplication = new clsApplication(clsApplication.enApplicationType.RetakeTest);

                RetakeTestApplication.ApplicantPersonID = _LocalLicenseApplication.ApplicantPersonID;
                RetakeTestApplication.CreatedByUserID   = clsGlobal.CurrentUser.UserID;
                RetakeTestApplication.Status = clsApplication.enApplicationStatus.Completed;

                if (RetakeTestApplication.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = RetakeTestApplication.ApplicationID;
                }

                else
                {
                    MessageBox.Show("Error occured while issuing a retake test application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true; 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (! _HandleRetakeTestApplication())
                return;

            _TestAppointment.UserID = clsGlobal.CurrentUser.UserID;
            _TestAppointment.LocalLicenseApplicationID = _LocalLicenseApplicationID;
            _TestAppointment.TestTypeID = TestTypeID;

            _TestAppointment.Date = dtpTestDate.Value;
            _TestAppointment.PaidFees = decimal.Parse(lblFees.Text);

          
         
            if (_TestAppointment.Save())
            {
                MessageBox.Show("Test appointment was successfully saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
              
                if (_Mode == _enMode.Add && _CreationMode == _enCreationMode.RetakeTestSchedule)
                {                                                        
                    lblRetakeTestApplicationID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                }

                _Mode = _enMode.Update;
            }
            else
            {
                MessageBox.Show("Something unusual occured while saving", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}