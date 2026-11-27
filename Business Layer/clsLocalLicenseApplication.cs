using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsLocalLicenseApplication : clsApplication
    {
        public int LocalLicenseApplicationID { set; get; }
        public int LicenseClassID {  set; get; }
        public clsLicenseClass LicenseClass { set; get; }

        public int BaseApplicationID
        {
            get
            {
                return ApplicationID;
            }
        }

        public clsLocalLicenseApplication() : base(enApplicationType.NewLocalLicense) 
        {
            LocalLicenseApplicationID = -1;
        }

        private clsLocalLicenseApplication(int LocalLicenseApplicationID , int LicenseClassID , int ApplicationID , int PersonID , DateTime Date  , byte Status , DateTime LastStatusDate , decimal Fees , int UserID) : base(ApplicationID , PersonID , enApplicationType.NewLocalLicense ,Date ,(enApplicationStatus) Status , LastStatusDate , Fees , UserID )
        {
           this.LocalLicenseApplicationID = LocalLicenseApplicationID;
           this.LicenseClassID = LicenseClassID;
           LicenseClass                   = clsLicenseClass.Find(LicenseClassID);
        }

        public static DataTable GetAllLocalLicenseApplications()
        {
            return clsLocalLicenseApplicationData.GetAllLocalLicenseApplications();
        }

        public static clsLocalLicenseApplication Find(int LocalLicenseApplicationID)
        {
            int LicenseClassID = default, ApplicationID = default;

            if (clsLocalLicenseApplicationData.GetLocalLicenseApplicationByID(LocalLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
            {
                clsApplication BaseApplication = FindBaseApplicationByID(ApplicationID);


               if(BaseApplication != null)
               {
                    return new 
                    clsLocalLicenseApplication(LocalLicenseApplicationID, LicenseClassID , BaseApplication.ApplicationID,
                    BaseApplication.ApplicantPersonID, BaseApplication.Date, (byte) BaseApplication.Status, BaseApplication.LastStatusDate,
                    BaseApplication.PaidFees, BaseApplication.CreatedByUserID);
               }
            }

            return null;
        }

        public static clsLocalLicenseApplication Find(int PersonID , int LicenseClassID)
        {
            int LocalLicenseApplicationID = default, ApplicationID = default, UserID = default;

            DateTime Date = default, LastStatusDate = default;

            byte Status   = default;

            decimal PaidFees = default;

            if(clsLocalLicenseApplicationData.FindByPersonIDAndLicenseClassID(PersonID, LicenseClassID , ref LocalLicenseApplicationID , ref ApplicationID , ref UserID , ref Date , ref LastStatusDate , ref Status , ref PaidFees))
            {
                return new 
                clsLocalLicenseApplication(LocalLicenseApplicationID, LicenseClassID, ApplicationID, PersonID, Date, Status, LastStatusDate, PaidFees, UserID);
            }

            return null;
        }

        public static new bool Delete(int LocalLicenseApplicationID)
        {     
            //While deleting the local license application we will get the base application ID to delete the base application .. so we were connected to the database one time


            if(clsLocalLicenseApplicationData.DeleteLocalLicenseApplication(LocalLicenseApplicationID , out int BaseApplicationID))
            {
                if(BaseApplicationID != -1)
                {
                    return clsApplication.Delete(BaseApplicationID);
                }
            }

            return false;
        }

        public int GetPassedTestsCount()
        {
            return clsTest.CountPassedTestsForALocalLicenseApplication(LocalLicenseApplicationID);
        }

        public bool HasPassedTest(clsTestType.enTestTypes TestType)
        {
            switch (TestType)
            {
                case clsTestType.enTestTypes.VisionTest:
                    return GetPassedTestsCount() > 0;

                case clsTestType.enTestTypes.WrittenTest:
                    return GetPassedTestsCount() > 1;

                case clsTestType.enTestTypes.StreetTest:
                    return GetPassedTestsCount() > 2;

            }

            return false;
        }

        public bool DoesPassedAllTests()
        {
            return GetPassedTestsCount() == 3;
        }

        public int CountAttemptsForTest(clsTestType.enTestTypes TestType)
        {
            return clsTest.CountTestAttemptsForALocalLicenseApplication(TestType, LocalLicenseApplicationID);
        }

        public bool DoesTriedTestAtLeastOnce(clsTestType.enTestTypes TestType)
        {
            return CountAttemptsForTest(TestType) > 0; 
        }

        public bool HasScheduledTest(clsTestType.enTestTypes TestType)
        {
           return clsTestAppointment.HasLocalLicenseApplicationScheduledTest(LocalLicenseApplicationID , TestType); 
        }

        private bool _AddNew()
        {
            LocalLicenseApplicationID = 
            clsLocalLicenseApplicationData.AddNewLocalLicenseApplication(ApplicationID, LicenseClass.LicenseClassID);
                                                
            return LocalLicenseApplicationID != -1;
        }

        private bool _Update()
        {
            return
            clsLocalLicenseApplicationData.UpdateLocalLicenseApplication(LicenseClass.LicenseClassID, LocalLicenseApplicationID);
        }

        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(ApplicantPersonID , LicenseClassID);
        }

        public bool HasTheApplicantIssuedLicense()
        {
            return GetActiveLicenseID() != -1;
        }

        public int IssueLicenseForFirstTime(string Notes , int CreatedUserID)
        {
            clsDriver Driver = clsDriver.FindByPersonID(ApplicantPersonID);

            if (Driver == null)
            {
                Driver = new clsDriver();
                Driver.PersonID = ApplicantPersonID;
                Driver.CreationDate = DateTime.Today;
                Driver.CreatedByUserID = CreatedUserID;

                if (! Driver.Save())
                {
                    return -1;
                }
            }

            clsLicense License = new clsLicense();

            License.BaseApplicationID = BaseApplicationID;
            License.DriverID = Driver.ID;
            License.LicenseClassID = LicenseClassID;
            License.LicenseClass = LicenseClass;
            License.IssueDate = DateTime.Today;
            License.ExpirationDate = License.IssueDate.AddYears(LicenseClass.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = LicenseClass.ClassFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReasons.FirstTime;
            License.CreatedUserID = CreatedUserID;

            if (!License.Save())
                return -1;

            SetComplete();

            return License.ID;
        }

        public override bool Save()
        {
            switch (Mode)
            { 
                case enApplicationMode.Add:
                   return base.Save() &&  _AddNew();
                   

                case enApplicationMode.Update:       
                    return _Update();

                                    
                default:
                   return false;
            }
        }
    }
}
