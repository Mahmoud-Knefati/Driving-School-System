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

namespace PresentationLayer.Applications.Controls
{
    public partial class ctrlBaseApplicationInfo : UserControl
    {
        private clsApplication _Application { set; get; }

        public ctrlBaseApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadBaseApplication(clsApplication Application)
        {
            _Application = Application;

            lblApplicationID.Text = Application.ApplicationID.ToString();

            lblApplicationStatus.Text = Enum.Format(typeof(clsApplication.enApplicationStatus), Application.Status, "G");

            lblFees.Text = ((int)Application.PaidFees).ToString();

            lblType.Text = clsApplicationType.Find(Application.Type).Title;

            lblApplicant.Text = Application.Person.FullName;

            lblDate.Text = Application.Date.ToShortDateString();

            lblStatusDate.Text = Application.LastStatusDate.ToShortDateString();

            lblCreatedBy.Text = clsUser.FindByID(Application.CreatedByUserID).UserName;
        }

      

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDetails frm = new frmShowDetails(_Application.Person.PersonID);
            frm.ShowDialog();
        }
    }
}
