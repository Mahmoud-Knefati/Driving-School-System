
using System.Data;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Applications;

namespace PresentationLayer.Tests.Test_type
{
    public partial class frmListTestTypes : Form
    {
        private static DataTable _dtAllTestTypes;


        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void frmManageTestTypes_Load(object sender, System.EventArgs e)
        {
            _dtAllTestTypes = clsTestType.GetAllTestsTypes();
             dgvAllTestTypes.DataSource = _dtAllTestTypes.DefaultView;

            lblNumOfTestTypes.Text = dgvAllTestTypes.Rows.Count.ToString();

            if (dgvAllTestTypes.Rows.Count > 0)
            {
                dgvAllTestTypes.Columns[0].HeaderText = "ID";
                dgvAllTestTypes.Columns[0].Width = 50;

                dgvAllTestTypes.Columns[1].HeaderText = "Title";
                dgvAllTestTypes.Columns[1].Width = 175;

                dgvAllTestTypes.Columns[2].HeaderText = "Description";
                dgvAllTestTypes.Columns[2].Width = 350;

                dgvAllTestTypes.Columns[3].HeaderText = "Fees";
                dgvAllTestTypes.Columns[3].Width = 75;
            }
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestTypes)dgvAllTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            frmManageTestTypes_Load(null, null);
        }
    }
}
