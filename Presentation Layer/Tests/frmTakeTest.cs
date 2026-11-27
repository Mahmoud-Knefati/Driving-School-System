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
using PresentationLayer.Tests.Controls;

namespace PresentationLayer.Tests
{
    public partial class frmTakeTest : Form
    {
        private int _AppointmentID;

        private clsTestType.enTestTypes _TestTypeID; 

        private clsTest _Test;

   
        public frmTakeTest(int AppointmentID , clsTestType.enTestTypes TestTypeID)
        {
            InitializeComponent();
           
            _AppointmentID = AppointmentID;
            _TestTypeID    = TestTypeID;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.TestTypeID = _TestTypeID;

            ctrlScheduledTest1.LoadInfo(_AppointmentID);

            btnSave.Enabled = ctrlScheduledTest1.AppointmentID != -1;

            if (ctrlScheduledTest1.TestStatus == ctrlScheduledTest.enTestStatus.Completted)
            {
               // _Test = clsTest.FindByTestAppointmentID(_AppointmentID);
              
                _Test = clsTest.FindTestByID(ctrlScheduledTest1.TestID);



                rbFail.Enabled = rbPass.Enabled = false;
                lblUserMessage.Text = "You have completed the test"; 
                lblUserMessage.Visible = true;

                if (_Test.TestResult == clsTest.enTestResult.Passed)
                {
                    rbPass.Checked = true;
                }

                else
                {
                    rbFail.Checked = true ;
                }

                txtNotes.Text = _Test.Notes;
            }

            else
            {
                _Test = new clsTest();
            }
        }

        private void _LoadDataToTestObject()
        {
            if(ctrlScheduledTest1.TestStatus == ctrlScheduledTest.enTestStatus.NotCompletted)
            {
                _Test.TestAppointmentID = _AppointmentID;
                _Test.TestResult = rbPass.Checked ? clsTest.enTestResult.Passed : clsTest.enTestResult.Failed;
            }
          
            _Test.Notes  = txtNotes.Text.Trim();
            _Test.UserID = clsGlobal.CurrentUser.UserID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _LoadDataToTestObject();

            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the pass/fail result.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                if (_Test.Save())
                {
                    MessageBox.Show("Data saved successfully." , "Saved" , MessageBoxButtons.OK , MessageBoxIcon.Information);
                    ctrlScheduledTest1.TestStatus = ctrlScheduledTest.enTestStatus.Completted;
                    rbFail.Enabled = rbPass.Enabled = false;
                    lblUserMessage.Text = "You have completed the test";
                    lblUserMessage.Visible = true;
                }
                else
                {
                    MessageBox.Show("An error occured while saving the result", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
