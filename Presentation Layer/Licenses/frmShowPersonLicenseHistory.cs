using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Licenses
{
    public partial class frmShowPersonLicenseHistory : Form
    {
        private int _PersonID;

        public frmShowPersonLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmShowPersonLicenseHistory_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
            ctrlPersonInfoWithFilter1.LoadPersonInfo(_PersonID);
        }

        private void frmShowPersonLicenseHistory_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
        }
    }
}
