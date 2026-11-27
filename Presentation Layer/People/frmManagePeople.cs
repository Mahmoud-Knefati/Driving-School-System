using System;
using System.Data;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class frmManagePeople : Form
    {
        private static DataTable _dtAllPeople = clsPerson.GetAllPeople();

        private DataTable _dtPeople           = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                                                 "FirstName", "SecondName", "ThirdName", "LastName",
                                                                                 "Gender", "DateOfBirth", "Nationality",
                                                                                 "Phone", "Email");

        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void _RefreshPeopleList()
        {
            _dtAllPeople = clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable( false     , "PersonID"   , "NationalNo",
                                                         "FirstName", "SecondName" , "ThirdName", "LastName" ,
                                                         "Gender"   , "DateOfBirth", "Nationality",
                                                         "Phone"    , "Email");


            dgvPeople.DataSource = _dtPeople;
            lblNumberOfRecords.Text = dgvPeople.Rows.Count.ToString();
        }

        private string _GetValueInFiltrationOptions()
        {
            switch (cbFiltrationOptions.Text)
            {
                case "ApplicantPerson ID":
                    return "PersonID";

                case "National No":
                    return "NationalNo";

                case "First name":
                    return "FirstName";

                case "Second name":
                    return "SecondName";

                case "Third name":
                    return "ThirdName";

                case "Last name":
                    return "LastName";
            }

            return cbFiltrationOptions.Text;
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            dgvPeople.DataSource= _dtPeople;
            lblNumberOfRecords.Text = dgvPeople.Rows.Count.ToString();
            cbFiltrationOptions.SelectedIndex = 0; 

            if(dgvPeople.Rows.Count > 0)
            {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width = 110;

                dgvPeople.Columns[1].HeaderText = "National No.";
                dgvPeople.Columns[1].Width = 120;


                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 120;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 140;


                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 120;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 120;

                dgvPeople.Columns[6].HeaderText = "Gender";
                dgvPeople.Columns[6].Width = 120;

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 140;

                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 120;


                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 150;


                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 200;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        { 
            this.Close();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
             frmAddEditPersonInfo _frmAddEditPersonInfo = new frmAddEditPersonInfo();
            _frmAddEditPersonInfo.ShowDialog();
            _RefreshPeopleList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
             frmAddEditPersonInfo frmAddEditPersonInfo = new frmAddEditPersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);
            frmAddEditPersonInfo.ShowDialog();
            _RefreshPeopleList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
           int PersonID = (int) dgvPeople.CurrentRow.Cells[0].Value;

           if(MessageBox.Show("Are you sure you want to delete person [" + PersonID + "]", "Confirm delete", 
           MessageBoxButtons.OKCancel, MessageBoxIcon.Information)  == DialogResult.OK)
           {
                if (clsPerson.DeletePersonByID(PersonID))
                {
                    if (MessageBox.Show("ApplicantPerson deleted successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    _RefreshPeopleList();
                }
                else
                {
                    MessageBox.Show("ApplicantPerson was not deleted because it has data linked to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
           }           
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet!", "Not ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet!", "Not ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowDetails frmShowDetails = new frmShowDetails((int)dgvPeople.CurrentRow.Cells[0].Value);
            frmShowDetails.ShowDialog();
        }

        private void cbFiltrationOptions_TextChanged(object sender, EventArgs e)
        {
           
            txtFilterValue.Visible = cbFiltrationOptions.Text != "None";

            if (txtFilterValue.Visible)
            {
                   txtFilterValue.Clear();
            }
              
            else
            {
                _dtPeople.DefaultView.RowFilter = "";
            }
        }

      

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {     

            if (txtFilterValue.Text.Trim() == string.Empty)
            {   
                _dtPeople.DefaultView.RowFilter = "";
                return; 
            }

            string Field = _GetValueInFiltrationOptions();


            if (Field == "PersonID")
                //in this case we deal with integer not string.

                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", Field, txtFilterValue.Text.Trim());
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", Field, txtFilterValue.Text.Trim());

            lblNumberOfRecords.Text = dgvPeople.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (cbFiltrationOptions.Text == "ApplicantPerson ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
