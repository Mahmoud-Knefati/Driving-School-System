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
using PresentationLayer.Licenses.International_licenses;
using PresentationLayer.Licenses.Local_licenses;

namespace PresentationLayer.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private static DataTable _LocalLicensesData;  
        private static DataTable _InternationalLicensesData;
        private int _DriverID;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
           
        }

        private bool _LoadLocalLicenses()
        {
            try
            {
                 _LocalLicensesData            = clsDriver.GetLicenses(_DriverID);

                 dgvLocalLicenses.DataSource   = _LocalLicensesData.DefaultView;
                
                 lblNumberOfLocalLicenses.Text = _LocalLicensesData.Rows.Count.ToString();
            }
            catch
            { 
                return false;
            }
           
            if (dgvLocalLicenses.Rows.Count > 0)
            {
                dgvLocalLicenses.Columns[0].HeaderText = "Lic ID";
                dgvLocalLicenses.Columns[0].Width = 100;

                dgvLocalLicenses.Columns[1].HeaderText = "App ID";
                dgvLocalLicenses.Columns[1].Width = 100;

                dgvLocalLicenses.Columns[2].HeaderText = "Class name";
                dgvLocalLicenses.Columns[2].Width = 225;

                dgvLocalLicenses.Columns[3].HeaderText = "Issue date";
                dgvLocalLicenses.Columns[3].Width = 150;

                dgvLocalLicenses.Columns[4].HeaderText = "Expiration date";
                dgvLocalLicenses.Columns[4].Width = 150;

                dgvLocalLicenses.Columns[5].HeaderText = "Is active";
                dgvLocalLicenses.Columns[5].Width = 100;
            }

            return true;
        }

        private bool _LoadInternationalLicenses()
        {
            try
            {
                _InternationalLicensesData    = clsDriver.GetInternationalLicenses(_DriverID);

                dgvInternationalLicenses.DataSource   = _InternationalLicensesData.DefaultView;

                lblNumberOfLocalLicenses.Text = dgvInternationalLicenses.Rows.Count.ToString();
            }

            catch
            {
                return false;
            }

            if (dgvInternationalLicenses.Rows.Count > 0)
            { 
                dgvInternationalLicenses.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenses.Columns[0].Width = 125;

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns[1].Width = 125;

                dgvInternationalLicenses.Columns[2].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns[2].Width = 125;

                dgvInternationalLicenses.Columns[3].HeaderText = "Issue date";
                dgvInternationalLicenses.Columns[3].Width = 150;

                dgvInternationalLicenses.Columns[4].HeaderText = "Expiration date";
                dgvInternationalLicenses.Columns[4].Width = 150;

                dgvInternationalLicenses.Columns[5].HeaderText = "Is active";
                dgvInternationalLicenses.Columns[5].Width = 100;
            }

            return true;
        }

        public bool LoadInfo(int DriverID)
        {
            _DriverID = DriverID;

            return _LoadLocalLicenses() && _LoadInternationalLicenses();
        }

        public bool LoadInfoByPersonID(int PersonID)
        {
            try
            {
                _DriverID = clsDriver.FindByPersonID(PersonID).ID;
            }

            catch
            {
                MessageBox.Show("An error occured while loading the person's licenses", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return _LoadLocalLicenses() && _LoadInternationalLicenses();
        }

        private void showLocalLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int) dgvLocalLicenses.CurrentRow.Cells[0].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        private void showInternationalLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternationalLicenses.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }
    }
}
