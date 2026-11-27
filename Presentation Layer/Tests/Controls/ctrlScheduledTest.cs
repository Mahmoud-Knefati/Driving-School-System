using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Properties;

namespace PresentationLayer.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        public ctrlScheduledTest()
        {
            InitializeComponent();
        }
     

        private clsTestAppointment _TestAppointment;


        private int _AppointmentID;

        public int AppointmentID
        {
            get 
            {
                return _AppointmentID;
            } 
        }

        private int _LocalLicenseApplicationID;
        private clsLocalLicenseApplication _LocalLicenseApplication;


        public enum enTestStatus { Completted, NotCompletted };

        private    enTestStatus _TestStatus = enTestStatus.NotCompletted;  

        public enTestStatus TestStatus
        {
            set
            {
                if (value == enTestStatus.NotCompletted && _TestStatus == enTestStatus.Completted)
                {
                    MessageBox.Show("You cannot un complete a test after you took it" , "Error" , 
                        MessageBoxButtons.OK ,MessageBoxIcon.Error);

                    return;
                }


                _TestStatus = value;

                if(_TestStatus == enTestStatus.Completted)
                {
                    _TestAppointment.IsLocked = true; 
                    lblTestID.Text = _TestAppointment.TestID.ToString();
                }
            }

            get
            {
                return _TestStatus;
            }
        }


        public int TestID
        {
            get
            {
                if (_TestStatus == enTestStatus.Completted)
                {
                     return _TestAppointment.TestID;
                }

                return -1;
            }
        }


        private clsTestType.enTestTypes _TestTypeID;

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


        private void _LoadData()
        {
            lblLocalLicenseApplicationID.Text = _LocalLicenseApplicationID.ToString();
            lblTrial.Text                     = _LocalLicenseApplication.CountAttemptsForTest(TestTypeID).ToString();

            lblDrivingClass.Text              = _LocalLicenseApplication.LicenseClass.ClassName;
            lblName.Text                      = _LocalLicenseApplication.Person.FullName;
            lblDate.Text                      = _LocalLicenseApplication.Date.ToShortDateString();
            lblFees.Text                      = _TestAppointment.PaidFees.ToString();

            if (_TestStatus == enTestStatus.Completted)
            {
                lblTestID.Text = TestID.ToString();
            }
            else
            {
                lblTestID.Text = "Not taken yet"; 
            }
        }

    

        public void LoadInfo(int AppointmentID)
        {
            _TestAppointment = clsTestAppointment.Find(AppointmentID);

            if(_TestAppointment == null )
            {
                _AppointmentID = -1;
                 return;
            }

            _AppointmentID = AppointmentID;

            if (_TestAppointment.HasTheTestBeenCompleted())
            {
                _TestStatus = enTestStatus.Completted;
            }

            else
            {
                _TestStatus = enTestStatus.NotCompletted;
            }

            _LocalLicenseApplicationID = _TestAppointment.LocalLicenseApplicationID;

            _LocalLicenseApplication = clsLocalLicenseApplication.Find(_LocalLicenseApplicationID);

            _LoadData();          
        }
    }
}
