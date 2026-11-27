using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class CtrlUserCard : UserControl
    {
        private clsUser _User;


        public CtrlUserCard()
        {
            InitializeComponent();
        }

        private void _ResetUserInfo()
        {
            ctrlPersonInfo1.ResetPersonInfo();
            lblUserID.Text   = "[???]";
            lblUsername.Text = "[???]";
            lblIsActive.Text = "[???]";
        }

        private void _FillUserInfo()
        {
            ctrlPersonInfo1.LoadPersonData(_User.PersonID);
            lblUserID.Text = _User.UserID.ToString();
            lblUsername.Text = _User.UserName;
            lblIsActive.Text = _User.IsActive ? "Yes" : "No";
        }

        public void LoadUserInfo(int UserID)
        {
            _User = clsUser.FindByID(UserID);
            

            if( _User != null )
            {
                _FillUserInfo();
            }

            else
            {
                _ResetUserInfo();
                MessageBox.Show("The user with ID " + UserID + "not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
    }
}
