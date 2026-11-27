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
using PresentationLayer.Licenses;
using PresentationLayer.Licenses.International_licenses;
using PresentationLayer.Licenses.Local_licenses;

namespace PresentationLayer.Applications.International_license_applications
{
    public partial class frmListInternationalLicenseApplications : Form
    {
        private DataTable _dtInternationalLicenseApplicatoins;

        private enum _enFiltrationOption { ApplicantPersonID = 1 , ApplicationID , CreatedByUserID};

        public frmListInternationalLicenseApplications()
        {
            
            InitializeComponent();
        }

        private void btnAddNewInternationalApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();

            frmListInternationalLicenseApplications_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmListInternationalLicenseApplications_Load(object sender, EventArgs e)
        {
            _dtInternationalLicenseApplicatoins = clsInternationalLicenseApplication.GetAllApplicationsData();

            dgvInternationalApplications.DataSource = _dtInternationalLicenseApplicatoins;

            lblNumberOfInternationalLicenseApplications.Text = dgvInternationalApplications.Rows.Count.ToString();

            if(dgvInternationalApplications.Rows.Count > 0)
            {
                dgvInternationalApplications.Columns[0].HeaderText = "Application ID";
                dgvInternationalApplications.Columns[0].Width = 140;

                dgvInternationalApplications.Columns[1].HeaderText = "Person ID";
                dgvInternationalApplications.Columns[1].Width = 125;

                dgvInternationalApplications.Columns[2].HeaderText = "Application date";
                dgvInternationalApplications.Columns[2].Width = 200;

                dgvInternationalApplications.Columns[3].HeaderText = "Application status";
                dgvInternationalApplications.Columns[3].Width = 175;

                dgvInternationalApplications.Columns[4].HeaderText = "Last status date";
                dgvInternationalApplications.Columns[4].Width = 200;

                dgvInternationalApplications.Columns[5].HeaderText = "Fees";
                dgvInternationalApplications.Columns[5].Width = 125;

                dgvInternationalApplications.Columns[6].HeaderText = "Created by User ID";
                dgvInternationalApplications.Columns[6].Width = 175;
            }
        }

        private void _Filter()
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                _dtInternationalLicenseApplicatoins.DefaultView.RowFilter = "";
                return; 
            }

            string FilterBy = Enum.Format(typeof(_enFiltrationOption), (_enFiltrationOption)cbFiltrationOptions.SelectedIndex, "G");

            _dtInternationalLicenseApplicatoins.DefaultView.RowFilter = FilterBy + "=" + txtFilterValue.Text.Trim();
        }

        private void cbFiltrationOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFiltrationOptions.SelectedItem.ToString() != "None";
            txtFilterValue.Clear();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
             _Filter();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = ! char.IsDigit(e.KeyChar) && ! char.IsControl(e.KeyChar);
        }

        private void showPersonDetialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int) dgvInternationalApplications.CurrentRow.Cells[1].Value;
            frmShowDetails frm = new frmShowDetails(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvInternationalApplications.CurrentRow.Cells[1].Value;

            int LicenseID = clsLicense.GetActiveLicenseIDByPersonID(PersonID, 3);

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);  
            frm.ShowDialog();
        }

        private void showPersonLicenseHistroyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvInternationalApplications.CurrentRow.Cells[1].Value;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void showInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvInternationalApplications.CurrentRow.Cells[1].Value;

            int InternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByPersonID(PersonID);

            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }

        private void showUserDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvInternationalApplications.CurrentRow.Cells[6].Value;

            frmUserInfo frm = new frmUserInfo(UserID);
            frm.ShowDialog();
        }
    }
}
