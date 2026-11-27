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
using PresentationLayer.Licenses.Local_licenses;
using PresentationLayer.Tests;

namespace PresentationLayer.Applications.Local_driving_license_application
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private static DataTable _dtAllLocalLicenseApplications;

        private        DataTable _dtLocalLicenseApplications;

        private enum _enFilterationOptions { LocalDrivingLicenseApplicationID = 1 , NationalNo , FullName , Status};


        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _RefreshApplicationsList()
        {
            _dtAllLocalLicenseApplications = clsLocalLicenseApplication.GetAllLocalLicenseApplications();

            _dtLocalLicenseApplications = _dtAllLocalLicenseApplications.DefaultView.ToTable(false, "LocalDrivingLicenseApplicationID", "ClassName", "NationalNo",
                                                                                             "FullName", "ApplicationDate", "PassedTestCount", "Status");


            dgvAllLocalDrivingLicenseApplications.DataSource = _dtLocalLicenseApplications.DefaultView;
            lblNumOfLocalDrivingLicenseApplications.Text     = dgvAllLocalDrivingLicenseApplications.Rows.Count.ToString();

            cbFilterationOption.SelectedIndex = 0;
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
        
            _RefreshApplicationsList();

            dgvAllLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
            dgvAllLocalDrivingLicenseApplications.Columns[0].Width = 115;

            dgvAllLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving class";
            dgvAllLocalDrivingLicenseApplications.Columns[1].Width = 275;

            dgvAllLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
            dgvAllLocalDrivingLicenseApplications.Columns[2].Width = 125;

            dgvAllLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full name";
            dgvAllLocalDrivingLicenseApplications.Columns[3].Width = 300;

            dgvAllLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application date";
            dgvAllLocalDrivingLicenseApplications.Columns[4].Width = 200;

            dgvAllLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed tests";
            dgvAllLocalDrivingLicenseApplications.Columns[5].Width = 125;

            dgvAllLocalDrivingLicenseApplications.Columns[6].HeaderText = "Status";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();

            _RefreshApplicationsList();
        }

        private void editApplicationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();     

            _RefreshApplicationsList();
        }

        private void _Filter()
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text))
            {
                _dtLocalLicenseApplications.DefaultView.RowFilter = "";
                return;
            }

            string FilterBy = Enum.Format(typeof(_enFilterationOptions), (_enFilterationOptions) cbFilterationOption.SelectedIndex, "G");


            if(FilterBy == "LocalDrivingLicenseApplicationID")
            {
                _dtLocalLicenseApplications.DefaultView.RowFilter = FilterBy + " = " + txtFilterValue.Text.Trim(); 
            }
            
            else
            {
                _dtLocalLicenseApplications.DefaultView.RowFilter = FilterBy + " LIKE " + "'" + txtFilterValue.Text.Trim() + "%" + "'";
            }

            lblNumOfLocalDrivingLicenseApplications.Text = dgvAllLocalDrivingLicenseApplications.Rows.Count.ToString();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _Filter();
        }

        private void cbFilterationOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterationOption.SelectedItem.ToString() != "None";
            txtFilterValue.Clear();   
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterationOption.SelectedItem.ToString() == "L.D.L.AppID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void frmListLocalDrivingLicenseApplications_Activated(object sender, EventArgs e)
        {
            txtFilterValue.Focus();
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalLicenseApplicationInfo frm = new frmLocalLicenseApplicationInfo((int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalLicenseApplication LocalLicenseApplication  = clsLocalLicenseApplication.Find(LocalLicenseApplicationID);

            bool LicenseExist = LocalLicenseApplication.HasTheApplicantIssuedLicense();

            showLicenseToolStripMenuItem.Enabled = LicenseExist;

            int PassedTestsCount = LocalLicenseApplication.GetPassedTestsCount();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = !LicenseExist && PassedTestsCount == 3 && 
                LocalLicenseApplication.Status != clsApplication.enApplicationStatus.Cancelled;

            scheduleTestToolStripMenuItem.Enabled = !LicenseExist && LocalLicenseApplication.Status == clsApplication.enApplicationStatus.New;

            editApplicationToolStripMenuItem.Enabled = !LicenseExist && LocalLicenseApplication.Status == clsApplication.enApplicationStatus.New;

            deleteApplicationToolStripMenuItem.Enabled = !LicenseExist && LocalLicenseApplication.Status == clsApplication.enApplicationStatus.New;

            cancelApplicationToolStripMenuItem.Enabled = LocalLicenseApplication.Status == clsApplication.enApplicationStatus.New;

            if (scheduleTestToolStripMenuItem.Enabled)
            {
                bool PassedVisionTest  = PassedTestsCount > 0; 
                bool PassedWritingTest = PassedTestsCount > 1;
                bool PassedStreetTest  = PassedTestsCount > 2;

                scheduleVisionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && ! PassedWritingTest;
                scheduleStreetTestToolStripMenuItem.Enabled  = PassedVisionTest && PassedWritingTest && ! PassedStreetTest;
            }
        }


        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            if (clsLocalLicenseApplication.Delete(LocalLicenseApplicationID))
            {
                MessageBox.Show("Application deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshApplicationsList();
            }

            else
            {     
                MessageBox.Show("Error occured while deleting", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do you want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
    
                clsLocalLicenseApplication LocalLicenseApplication = clsLocalLicenseApplication.Find(LocalLicenseApplicationID);

                if (LocalLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application cancelled successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshApplicationsList();
                }
                else
                {
                    MessageBox.Show("Application has not been cancelled successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }             
            }
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments frm = new frmListTestAppointments(LocalLicenseApplicationID, clsTestType.enTestTypes.VisionTest);
        


            frm.ShowDialog();
            _RefreshApplicationsList();
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments frm = new frmListTestAppointments(LocalLicenseApplicationID, clsTestType.enTestTypes.WrittenTest);

            frm.ShowDialog();
            _RefreshApplicationsList();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments frm = new frmListTestAppointments(LocalLicenseApplicationID, clsTestType.enTestTypes.StreetTest);

            frm.ShowDialog();
            _RefreshApplicationsList();
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmIssueLocalLicenseFirstTime frm = new frmIssueLocalLicenseFirstTime(LocalLicenseApplicationID);
            frm.ShowDialog() ;
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvAllLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalLicenseApplication LocalLicenseApplication = clsLocalLicenseApplication.Find(LocalLicenseApplicationID);

            int LicenseID = LocalLicenseApplication.GetActiveLicenseID();

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog() ;
        }
    }
}
