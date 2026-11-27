using System;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer
{
    public partial class CtrlPersonInfoWithFilter : UserControl
    {
        public CtrlPersonInfoWithFilter()
        {
            InitializeComponent();
        }

        // Define a custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }

        private bool _ShowAddPerson = true; 

        public bool ShowAddPerson
        {
            get
            {
               return _ShowAddPerson;
            }

            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }

            set
            {
                _FilterEnabled = value;
                 gbFilters.Enabled  = _FilterEnabled;
            }
        }

        public int PersonID
        {
            get { return ctrlPersonInfo1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get
            {
                return ctrlPersonInfo1.SelectedPersonInfo;
            }         
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void _FindNow()
        {
            switch (cbFiltrationOptions.Text)
            {
                case "ApplicantPerson ID":
                    ctrlPersonInfo1.LoadPersonData(int.Parse(txtFilterValue.Text));
                    break;


                case "National No.":
                   ctrlPersonInfo1.LoadPersonData(txtFilterValue.Text);
                   break;
            }

         

            if (FilterEnabled && OnPersonSelected != null)
             PersonSelected(ctrlPersonInfo1.PersonID);
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFiltrationOptions.SelectedIndex = 1;      
            txtFilterValue.Text = PersonID.ToString();
            _FindNow();
        }

        private void btnFind_Click(object sender, EventArgs e)
        { 
           if (! this.ValidateChildren())
           {
                MessageBox.Show("Some fields are not valid , put the mouse over the red icon(s) to see the error", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
           }
           _FindNow();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if(e.KeyChar == (char)Keys.Enter)
            {
                btnFind.PerformClick();
            }

            if (cbFiltrationOptions.Text == "ApplicantPerson ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPersonInfo frm = new frmAddEditPersonInfo();

            frm.DataBack += _DataBackEvent;
            frm.ShowDialog();
        }

        private void _DataBackEvent(int PersonID)
        {
            cbFiltrationOptions.SelectedIndex = 1; 
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonInfo1.LoadPersonData(PersonID);

            if (OnPersonSelected != null)
                PersonSelected(PersonID);
        }

        private void CtrlPersonInfoWithFilter_Load(object sender, EventArgs e)
        {
            cbFiltrationOptions.SelectedIndex = 0;
        }

        private void txtFilterValue_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
             if(string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
             {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required");
             }

             else
             {
                e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, "");
             }
        }

       
    }
}
