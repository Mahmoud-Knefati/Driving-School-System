using System;
using System.Data;
using System.Runtime.InteropServices;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsTestAppointment
    {
        private enum _enMode { Add, Update };
        private _enMode _Mode;

        public int AppointmentID { get; set; }

        public int LocalLicenseApplicationID { get; set; }

        public clsTestType.enTestTypes TestTypeID { get; set; }

        public DateTime Date { get; set; }

        public decimal PaidFees { get; set; }

        public int UserID { get; set; }

        public bool IsLocked { get; set; }

        public int RetakeTestApplicationID { get; set; }

        public clsApplication RetakeTestApplication { get; set; }

        public int TestID { get { return _GetTestID();  } }


        private int _GetTestID()
        {
            return clsTestsData.GetTestID(AppointmentID);
        }


        public clsTestAppointment()
        {
            AppointmentID = -1;
            LocalLicenseApplicationID = -1;
            TestTypeID = clsTestType.enTestTypes.VisionTest;
            Date = DateTime.Now;
            PaidFees = -1;
            UserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = -1;
            RetakeTestApplication = null;
           _Mode = _enMode.Add;
        }

    

        private clsTestAppointment(int TestAppointmentID, clsTestType.enTestTypes TestTypeID, 
            int LocalLicenseApplicationID, DateTime Date, decimal PaidFees, int UserID, bool IsLocked, int RetakeTestApplicationID)
        {
            AppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalLicenseApplicationID = LocalLicenseApplicationID;
            this.Date = Date;
            this.PaidFees = PaidFees;
            this.UserID = UserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            _Mode = _enMode.Update;

            if (RetakeTestApplicationID == -1) // it means this is the first test appointment so we do not continue to find if there is a Retake Test Application
                return;

            RetakeTestApplication = clsApplication.FindBaseApplicationByID(RetakeTestApplicationID);// clsRetakeTestApplication.Find(RetakeTestApplicationID);
        }

        public static clsTestAppointment Find(int AppointmentID)
        {
            int TestTypeID = default, LocalLicenseApplicationID = default, UserID = default, RetakeTestApplicationID = -1;

            DateTime AppointmentDate = default;

            decimal PaidFees = default;

            bool IsLocked = default;

            if (clsTestAppointmentsData.GetTestAppointmenInfotByID(AppointmentID, ref TestTypeID, ref LocalLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref UserID, ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(AppointmentID, (clsTestType.enTestTypes) TestTypeID, LocalLicenseApplicationID, AppointmentDate, PaidFees, UserID, IsLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static DataTable GetApplicationsTestAppointmentsPerTestType(int LocalLicenseApplicationID, clsTestType.enTestTypes TestType)
        {
            return clsTestAppointmentsData.GetApplicationTestAppointmentsPerTestType(LocalLicenseApplicationID, (int)TestType);
        }

        public static bool HasLocalLicenseApplicationScheduledTest(int LocalLicenseApplicationID, clsTestType.enTestTypes TestType)
        {
            return clsTestAppointmentsData.GetIfLocalLicenseApplicationHasScheduledTest(LocalLicenseApplicationID, (int)TestType);
        }

        private bool _AddNewTestAppointment()
        {
            Date = DateTime.Now;
            AppointmentID = clsTestAppointmentsData.AddNewTestAppointment((int)TestTypeID, LocalLicenseApplicationID, Date, PaidFees, UserID, IsLocked, RetakeTestApplicationID);


            return AppointmentID != -1;
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentsData.UpdateTestAppointment(AppointmentID, Date);
        }

        public bool HasTheTestBeenCompleted()
        {
            return IsLocked;
        }

        public clsTest FindTestIfExisit()
        {
            if (IsLocked == false)
                return null; 

            return clsTest.FindByTestAppointmentID(AppointmentID);
        }

        public bool Save()
        {
             switch (_Mode)
             {
                case _enMode.Add:

                   if (_AddNewTestAppointment())
                   {
                        _Mode = _enMode.Update;
                        return true;
                   }

                    return false;
                    

                case _enMode.Update:
                        return _UpdateTestAppointment();

               default:
                        return false;
            }
        }
    }
}
