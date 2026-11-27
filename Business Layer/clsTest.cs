using System.Runtime.InteropServices;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsTest
    {
        private enum _enMode { Add , Update};
        private      _enMode _Mode;
                                         
        public enum enTestResult : byte { Failed, Passed };

        public int    ID                {get; set;}
        public int    TestAppointmentID {get; set;}
        public enTestResult TestResult  {get; set;}
        public string Notes             {get; set;}
        public int    UserID            {get; set;}

        public static int CountPassedTestsForALocalLicenseApplication(int LocalLicenseApplicationID)
        {
            return clsTestsData.GetPassedTestCountForALocalLicenseApplication(LocalLicenseApplicationID); 
        }

        public static int CountTestAttemptsForALocalLicenseApplication(clsTestType.enTestTypes TestType , int LocalLicenseApplicationID)
        {
            return clsTestsData.GetTestAttemptsCountForALocalLicenseApplication((int)TestType , LocalLicenseApplicationID);
        }

        public clsTest()
        {
            ID = -1;
            TestAppointmentID = -1;
            Notes = null;
            UserID = -1;
        }

        private clsTest (int ID, int TestAppointmentID,  enTestResult TestResult, string Notes, int UserID)
        {
            this.ID = ID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.UserID = UserID;
            _Mode = _enMode.Update;
        }

        public static clsTest FindTestByID(int  TestID)
        {
            int TestAppointmentID = default, UserID = default;

            byte TestResult = default;

            string Notes = default;

            if(clsTestsData.GetTestInfoByID(TestID , ref TestAppointmentID , ref TestResult , ref Notes , ref UserID))
            {
                return new clsTest(TestID , TestAppointmentID , (enTestResult) TestResult , Notes , UserID);
            }

            return null;
        }

        public static clsTest FindByTestAppointmentID(int TestAppointmentID)
        {
            int TestID = default, UserID = default;

            byte TestResult = default;

            string Notes = default;

            if (clsTestsData.GetByTestAppointmentID(TestAppointmentID , ref TestID, ref TestResult, ref Notes, ref UserID))
            {
                return new clsTest(TestAppointmentID, TestID, (enTestResult) TestResult, Notes, UserID);
            }

            return null;
        }

        private bool _AddNew()
        {
            ID = clsTestsData.AddNew(TestAppointmentID, (byte) TestResult, Notes, UserID);

            return ID != -1; 
        }

        private bool _Update()
        {
            return clsTestsData.Update(ID, Notes);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case _enMode.Add:

                    if (_AddNew())
                    {
                        _Mode = _enMode.Update;
                        return true;
                    }

                    return false;

                case _enMode.Update:
                    return _Update();

                default:
                    return false;
            }
        }
    }
}
