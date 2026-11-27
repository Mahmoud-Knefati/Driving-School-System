using System;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Tests
{
    public partial class frmScheduleTest : Form
    {
        private int _AppointmentID;

        private int _LocalLicenseApplicationID;

        private clsTestType.enTestTypes _TestType;

        public frmScheduleTest(int LocalLicenseApplicationID ,   clsTestType.enTestTypes TestType , int AppointmentID = -1)
        {
            InitializeComponent();
     
            _LocalLicenseApplicationID = LocalLicenseApplicationID;
            _TestType = TestType;
            _AppointmentID = AppointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.TestTypeID = _TestType;
            ctrlScheduleTest1.LoadInfo(_LocalLicenseApplicationID, _AppointmentID);
        }
    }
}
