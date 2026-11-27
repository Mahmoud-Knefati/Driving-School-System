using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using BusinessLayer;

namespace PresentationLayer.Applications
{
    public partial class frmEditApplicationType : Form
    {

        private int _ApplicationTypeID = -1 ; 
        private clsApplicationType _ApplicationType; 

        public frmEditApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();

            _ApplicationTypeID = ApplicationTypeID;

           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(! this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid , put the mouse over the red icon(s) to see the error" , "Validation error" , MessageBoxButtons.OK , MessageBoxIcon.Error );    
                return;
            }

            //Fill the object with the new data 

            _ApplicationType.Title = txtApplicationTitle.Text.Trim();
            _ApplicationType.Fees =  decimal.Parse(txtApplicationFees.Text.Trim());

            if (_ApplicationType.Save())
            {
                MessageBox.Show("Data saved successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                MessageBox.Show("Error: data has not been saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtApplicationTitle_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtApplicationTitle.Text))
            {
                errorProvider1.SetError(txtApplicationTitle, "Application title must not be empty or null");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtApplicationTitle, null);
                e.Cancel = false;
            }
        }

        private void txtApplicationFees_Validating(object sender, CancelEventArgs e)
        {
            if(! clsValidation.IsNumber(txtApplicationFees.Text))
            {
                errorProvider1.SetError(txtApplicationFees, "Invalid number");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtApplicationFees, null);
                e.Cancel = false;
            }
        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            lblID.Text = _ApplicationTypeID.ToString();
            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

            if (_ApplicationType != null)
            {
             
                txtApplicationTitle.Text = _ApplicationType.Title;
                txtApplicationFees.Text = _ApplicationType.Fees.ToString();
            }

            else
            {
                MessageBox.Show("The application type was not found", "not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
