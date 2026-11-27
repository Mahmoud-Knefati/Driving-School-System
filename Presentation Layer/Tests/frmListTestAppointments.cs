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
using PresentationLayer.Properties;
namespace PresentationLayer.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private  int _LocalLicenseApplicationID;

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
                        lblTestType.Text = "Vision test appointments";
                        pbTestType.Image = Resources.Vision_512;
                        break;

                    case clsTestType.enTestTypes.WrittenTest:
                        lblTestType.Text = "Writing test appointments";
                        pbTestType.Image = Resources.Written_Test_512;
                        break;

                    case clsTestType.enTestTypes.StreetTest:
                        lblTestType.Text = "Street test appointments";
                        pbTestType.Image = Resources.driving_test_512;
                        break;
                }
            }
        }

        private DataTable _dtTestAppointmentsWithAllAttributes;

        private DataTable _dtLicenseTestAppointments ;                                               

        public frmListTestAppointments(int LocalLicenseApplicationID , clsTestType.enTestTypes TestTypeID)
        {
            InitializeComponent();

            _LocalLicenseApplicationID = LocalLicenseApplicationID;

            this.TestTypeID = TestTypeID;

            _dtTestAppointmentsWithAllAttributes = clsTestAppointment.GetApplicationsTestAppointmentsPerTestType(_LocalLicenseApplicationID , _TestTypeID);

            _dtLicenseTestAppointments = _dtTestAppointmentsWithAllAttributes.DefaultView.ToTable
                                                (false, "TestAppointmentID", "AppointmentDate", "PaidFees", "IsLocked");
        }

        private void _RefreshTestAppointmentsList()
        {
            _dtTestAppointmentsWithAllAttributes = clsTestAppointment.GetApplicationsTestAppointmentsPerTestType(_LocalLicenseApplicationID, _TestTypeID);

            _dtLicenseTestAppointments = _dtTestAppointmentsWithAllAttributes.DefaultView.ToTable
                                                (false, "TestAppointmentID", "AppointmentDate", "PaidFees", "IsLocked");

            dgvTestAppointments.DataSource = _dtLicenseTestAppointments.DefaultView;
            lblNumberOfTestAppointments.Text = dgvTestAppointments.Rows.Count.ToString();
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            if (!ctrlLocalLicenseApplicationInfo1.LoadLocalLicenseApplicationInfo(_LocalLicenseApplicationID))
                Close();

            dgvTestAppointments.DataSource = _dtLicenseTestAppointments.DefaultView;
            lblNumberOfTestAppointments.Text = dgvTestAppointments.Rows.Count.ToString();

            dgvTestAppointments.Columns[0].HeaderText = "Appointment ID";
            dgvTestAppointments.Columns[0].Width = 130;
               
            dgvTestAppointments.Columns[1].HeaderText = "Appointment date";
            dgvTestAppointments.Columns[1].Width = 150;

            dgvTestAppointments.Columns[2].HeaderText = "Paid fees";
            dgvTestAppointments.Columns[3].HeaderText = "Is locked";
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            if(ctrlLocalLicenseApplicationInfo1.LocalLicenseApplication.HasScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person already has an active appointment for this test , You cannot add new appointment" , "Not allowed" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }

            if(ctrlLocalLicenseApplicationInfo1.LocalLicenseApplication.HasPassedTest(_TestTypeID))
            {
                MessageBox.Show("This person has already passed this test before , you can only retake failed test", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm = new frmScheduleTest(_LocalLicenseApplicationID , _TestTypeID);
            frm.ShowDialog();

            _RefreshTestAppointmentsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;

            frmScheduleTest frm = new frmScheduleTest(_LocalLicenseApplicationID , _TestTypeID , AppointmentID);   
            frm.ShowDialog();

            _RefreshTestAppointmentsList();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;
            frmTakeTest frm = new frmTakeTest(AppointmentID , _TestTypeID);
            frm.ShowDialog();

            _RefreshTestAppointmentsList();
        }
    }
}
