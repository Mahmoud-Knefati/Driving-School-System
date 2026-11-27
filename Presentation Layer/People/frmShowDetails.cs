using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class frmShowDetails : Form
    {
        public frmShowDetails(int PersonID)
        {
            InitializeComponent();
            ctrlPersonInfo1.LoadPersonData(PersonID);
        }

        public frmShowDetails(string NationalNo)
        {
            InitializeComponent();
            ctrlPersonInfo1.LoadPersonData(NationalNo);
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}
