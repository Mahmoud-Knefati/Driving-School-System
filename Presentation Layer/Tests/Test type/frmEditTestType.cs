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

namespace PresentationLayer.Tests.Test_type
{
    public partial class frmEditTestType : Form
    {
        private clsTestType.enTestTypes _TestTypeID;
        private clsTestType _TestType;

        public frmEditTestType(clsTestType.enTestTypes TestTypeID)
        {
            InitializeComponent();

            _TestTypeID = TestTypeID;
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid , put the mouse over the red icon(s) to see the error", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            //Fill the object with the new data 

            _TestType.Title = txtTestTitle.Text.Trim();
            _TestType.Description = txtTestDescription.Text.Trim() ;
            _TestType.Fees = decimal.Parse(txtTestFees.Text.Trim());

            if (_TestType.Save())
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

        private void txtTestTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTestTitle.Text))
            {
                errorProvider1.SetError(txtTestTitle, "Test title must not be empty or null");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTestTitle, null);
                e.Cancel = false;
            }
        }

        private void txtTestFees_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsNumber(txtTestFees.Text))
            {
                errorProvider1.SetError(txtTestFees, "Invalid number");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTestFees, null);
                e.Cancel = false;
            }
        }

        private void frmUpdateTestType_Load(object sender, EventArgs e)
        {
         
            _TestType = clsTestType.Find(_TestTypeID);

            if (_TestType != null)
            {
                lblTestID.Text = ((int)_TestTypeID).ToString();

                txtTestTitle.Text = _TestType.Title;
                txtTestDescription.Text = _TestType.Description;
                txtTestFees.Text = _TestType.Fees.ToString();
            }

            else
            {
                MessageBox.Show("The test type was not found", "not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void txtTestDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTestDescription.Text))
            {
                errorProvider1.SetError(txtTestDescription, "Test description must not be empty or null");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTestDescription, null);
                e.Cancel = false;
            }
        }

       
    }
}
