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

namespace PresentationLayer.Drivers
{
    public partial class frmListDrivers : Form
    {
        private DataTable _DriversData; 
        
        public frmListDrivers()
        {
            InitializeComponent();
        }

        private enum _enFiltrationOptions {None , DriverID , PersonID , NationalNo , FullName}

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            cbFiltrationOptions.SelectedIndex = 0;
            _DriversData = clsDriver.GetAllDriversInfo();

            dgvDriversData.DataSource = _DriversData;

            lblNumOfRecords.Text = _DriversData.Rows.Count.ToString();

            if(dgvDriversData.Rows.Count > 0 )
            {
                dgvDriversData.Columns[0].HeaderText = "Driver ID";
                
                dgvDriversData.Columns[1].HeaderText = "Person ID";

                dgvDriversData.Columns[2].HeaderText = "National No.";
                dgvDriversData.Columns[2].Width = 150;

                dgvDriversData.Columns[3].HeaderText = "Full name";
                dgvDriversData.Columns[3].Width = 300;

                dgvDriversData.Columns[4].HeaderText = "Date";
                dgvDriversData.Columns[4].Width = 160;


                dgvDriversData.Columns[5].HeaderText = "Active licenses";

            }

        }

        private void cbFiltrationOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Clear();
            txtFilterValue.Visible = cbFiltrationOptions.SelectedItem.ToString() != "None"; 
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                _DriversData.DefaultView.RowFilter = "";
                return;
            }

            string FilterBy = Enum.Format(typeof(_enFiltrationOptions),(_enFiltrationOptions) cbFiltrationOptions.SelectedIndex , "G");

            if (FilterBy == "PersonID" || FilterBy == "DriverID")
            {
                _DriversData.DefaultView.RowFilter = FilterBy + "=" + txtFilterValue.Text.Trim();
            }

            else if(FilterBy == "NationalNo")
            {
                _DriversData.DefaultView.RowFilter = FilterBy + " LIKE '" + txtFilterValue.Text.Trim() + "%'"; 
            }
             
            else  //FullName
            {
                _DriversData.DefaultView.RowFilter = FilterBy + " LIKE '%" + txtFilterValue.Text.Trim() + "%'";
            }
            
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiltrationOptions.SelectedItem.ToString() == "Person ID" || cbFiltrationOptions.SelectedItem.ToString() == "Driver ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void personInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int) dgvDriversData.CurrentRow.Cells[1].Value;
            frmShowDetails frm = new frmShowDetails(PersonID);
            frm.ShowDialog();
        }
    }
}
