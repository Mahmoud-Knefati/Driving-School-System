using System;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class frmUserInfo : Form
    {
        private int _UserID; 

        public frmUserInfo(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
               this.Close();
        }

        private void ctrlUserCard1_Load(object sender, EventArgs e)
        {

        }

        private void ctrlUserCard1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
