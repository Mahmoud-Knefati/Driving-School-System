using System.Data;
using System.Windows.Forms;
using BusinessLayer;
using PresentationLayer.Applications;

namespace PresentationLayer
{
    public partial class frmListApplicationTypes : Form
    {
        private static DataTable _dtAllApplicationTypes ;


        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmManageApplicationTypes_Load(object sender, System.EventArgs e)
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationsTypes();
            dgvAllApplicationTypes.DataSource = _dtAllApplicationTypes.DefaultView;

            lblNumOfApplicatinTypes.Text = dgvAllApplicationTypes.Rows.Count.ToString();

            if (dgvAllApplicationTypes.Rows.Count > 0)
            {
                dgvAllApplicationTypes.Columns[0].HeaderText = "ID";
                dgvAllApplicationTypes.Columns[0].Width = 50;

                dgvAllApplicationTypes.Columns[1].HeaderText = "Title";
                dgvAllApplicationTypes.Columns[1].Width = 350;

                dgvAllApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvAllApplicationTypes.Columns[2].Width = 75;
            }
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dgvAllApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            frmManageApplicationTypes_Load(null, null);
        }
    }
}
