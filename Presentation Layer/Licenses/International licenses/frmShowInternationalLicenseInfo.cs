using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Licenses.International_licenses
{
    public partial class frmShowInternationalLicenseInfo : Form
    {
        private int _InternationalLicenseInfo;

        public frmShowInternationalLicenseInfo(int InternationalLicenseInfo)
        {
            InitializeComponent();

            _InternationalLicenseInfo = InternationalLicenseInfo;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            if (!ctrlInternationalLicenseInfo1.LoadInfo(_InternationalLicenseInfo))
            {
                Close();
            }
        }
    }
}
