using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsLicense
    {
        public enum enIssueReasons : byte
        {
             FirstTime = 1 , Renew , ReplacementForLost , ReplacementForDamaged
        }

        public int ID                       {set; get;}   
        public int BaseApplicationID        {set; get;}
        public int DriverID                 {set; get;}
        public clsDriver Driver             {set; get;}
        public int LicenseClassID           {set; get;}
        public clsLicenseClass LicenseClass {set; get;}
        public DateTime IssueDate           {set; get;}
        public DateTime ExpirationDate      {set; get;}
        public string Notes                 {set; get;}
        public decimal PaidFees             {set; get;}
        public bool IsActive                {set; get;}
        public enIssueReasons IssueReason   {set; get;}
        public int CreatedUserID            {set; get;}

        public clsLicense()
        {
            ID = -1;
            BaseApplicationID = -1; 
            DriverID = -1;
            LicenseClassID = -1;
            LicenseClass = null;
            IssueDate = ExpirationDate = default;
            Notes = "";
            PaidFees = 0; 
            IsActive = false;
            IssueReason = default;
            CreatedUserID = -1;
        }

        private bool _AddNewLicense()
        {
            ID = clsLicensesData.AddNewLicense(BaseApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate,
                                               Notes, PaidFees, IsActive, (int) IssueReason , CreatedUserID);

            return ID != -1;
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            return clsLicensesData.GetDriverLicenses(DriverID); 
        }

        private clsLicense(int ID, int BaseApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate,
                                        DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive,
                                        enIssueReasons IssueReason, int CreatedUserID)
        {
            this.ID = ID;
            this.BaseApplicationID = BaseApplicationID;
            this.DriverID = DriverID;
            Driver = clsDriver.FindByDriverID(DriverID);
            this.LicenseClassID = LicenseClassID;
            LicenseClass = clsLicenseClass.Find(LicenseClassID);
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedUserID = CreatedUserID;
        }

        public static clsLicense FindByBaseApplicationID(int BaseApplicationID)
        {
            int LicenseID = default, DriverID = default, LicenseClassID = -1, CreatedUserID = default;
            byte IssueReason = default;
            DateTime IssueDate = default, ExpirationDate = default;
            string Notes = "";
            decimal PaidFees = default;
            bool IsActive = default;

            if (clsLicensesData.GetLicenseInfoByBaseApplicationID(BaseApplicationID, ref LicenseID, ref DriverID, ref LicenseClassID,
                ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees ,  ref IsActive, ref IssueReason, ref CreatedUserID))
            {
                return new clsLicense(LicenseID, BaseApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate, Notes, PaidFees,
                                       IsActive, (enIssueReasons) IssueReason, CreatedUserID);
            }

            return null;
        }

        public static clsLicense FindByLicenseID(int LicenseID)
        {
            int BaseApplicationID = default, DriverID = default, LicenseClassID = -1, CreatedUserID = default;
            byte IssueReason = default;
            DateTime IssueDate = default, ExpirationDate = default;
            string Notes = "";
            decimal PaidFees = default;
            bool IsActive = default;

            if (clsLicensesData.GetLicenseInfoByID(LicenseID,ref BaseApplicationID , ref DriverID, ref LicenseClassID,
                ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedUserID))
            {
                return new clsLicense(LicenseID, BaseApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate, Notes, PaidFees,
                                       IsActive, (enIssueReasons)IssueReason, CreatedUserID);
            }

            return null;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
             return clsLicensesData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        private bool _Deactivate()
        {
            IsActive = false;

            return clsLicensesData.DeactivateLicense(ID);
        }

        public bool Save()
        {
            return _AddNewLicense();
        }

        public bool IsExpired()
        {
            return ExpirationDate < DateTime.Today;
        }   

        public int Detain(decimal Fine, int CreatedByUserID)
        {
            if (IsDetained())
            {
                return -1;
            }

            if(!IsActive)
            {
                return -1;
            }

            clsDetainedLicense DetainedLicense = new clsDetainedLicense();

            DetainedLicense.LicenseID = ID;
            DetainedLicense.FineFees = Fine;
            DetainedLicense.CreatedUserID = CreatedByUserID;

            if (!DetainedLicense.Save())
            {
                return -1;
            }

            return DetainedLicense.DetainID;  
        }

        public int Release(int CreatedByUserID)
        {
            clsDetainedLicense DetainedLicense = clsDetainedLicense.Find(GetDetainmentID());

            if (DetainedLicense == null)
            {
                return -1;
            }

            clsApplication ReleaseApplication = new clsApplication(clsApplication.enApplicationType.ReleaseDetainedDrivingLicense);

            ReleaseApplication.Status = clsApplication.enApplicationStatus.Completed;
            ReleaseApplication.ApplicantPersonID = Driver.PersonID;
            ReleaseApplication.CreatedByUserID = CreatedByUserID;

            if(! ReleaseApplication.Save())
            {
                return -1;
            }

            DetainedLicense.IsReleased = true;
            DetainedLicense.ReleaseDate = DateTime.Today;
            DetainedLicense.ReleasedByUserID = CreatedByUserID;
            DetainedLicense.ReleaseApplicationID = ReleaseApplication.ApplicationID;

            if (! DetainedLicense.Save())    // Save releasing info
            {
                clsApplication.Delete(ReleaseApplication.ApplicationID);
                return -1;
            }

            return DetainedLicense.ReleaseApplicationID;
        }

        public int GetDetainmentID()
        {
            return clsDetainedLicense.GetDetainmentID(ID);
        }

        public bool IsDetained()
        {
            return GetDetainmentID() != -1;
        }

        public clsLicense Renew(string Notes, int CreatedByUserID)
        {
            if (IsDetained())
            {
                return null;
            }

            if (! IsActive)
            {
                return null; 
            }

            if (!IsExpired())
            {
                return null;
            }

            clsApplication ReplacementApplication = new clsApplication(clsApplication.enApplicationType.RenewDrivingLicense);

            ReplacementApplication.ApplicantPersonID = Driver.Person.PersonID;
            ReplacementApplication.CreatedByUserID = CreatedByUserID;
            ReplacementApplication.Status = clsApplication.enApplicationStatus.Completed;

            if (!ReplacementApplication.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.BaseApplicationID = ReplacementApplication.ApplicationID;
            NewLicense.DriverID = DriverID;
            NewLicense.Driver = Driver;
            NewLicense.LicenseClassID = LicenseClassID;
            NewLicense.LicenseClass = LicenseClass;
            NewLicense.IssueDate = DateTime.Today;
            NewLicense.ExpirationDate = NewLicense.IssueDate.AddYears(NewLicense.LicenseClass.DefaultValidityLength) ;
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = NewLicense.LicenseClass.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = enIssueReasons.Renew;
            NewLicense.CreatedUserID = CreatedByUserID;

            if (!NewLicense.Save())
            {
                clsApplication.Delete(ReplacementApplication.ApplicationID);
                return null;
            }

            if (!_Deactivate())   // it will deactivate the current license
                return null;

            return NewLicense;
        }

        public clsLicense Replace(enIssueReasons IssueReason , int CreatedByUserID)
        {
            if(IssueReason == enIssueReasons.FirstTime || IssueReason == enIssueReasons.Renew)
                return null;

            if(!IsActive) 
                return null;
           
            if(IsDetained()) 
                return null;

            clsApplication ReplacementApplication = IssueReason == enIssueReasons.ReplacementForLost ?
            new clsApplication(clsApplication.enApplicationType.ReplacementForLostDrivingLicense) :
            new clsApplication(clsApplication.enApplicationType.ReplacementForDamagedDrivingLicense);


            ReplacementApplication.ApplicantPersonID = Driver.Person.PersonID;
            ReplacementApplication.CreatedByUserID = CreatedByUserID;
            ReplacementApplication.Status = clsApplication.enApplicationStatus.Completed;

            if (!ReplacementApplication.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.BaseApplicationID = ReplacementApplication.ApplicationID;
            NewLicense.DriverID = DriverID;
            NewLicense.Driver = Driver;
            NewLicense.LicenseClassID = LicenseClassID;
            NewLicense.LicenseClass = LicenseClass;
            NewLicense.IssueDate = DateTime.Today;
            NewLicense.ExpirationDate = ExpirationDate;
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = 0;
            NewLicense.IsActive = true; 
            NewLicense.IssueReason = IssueReason;
            NewLicense.CreatedUserID = CreatedByUserID;

            if(! NewLicense.Save())
            {
                clsApplication.Delete(ReplacementApplication.ApplicationID);
                return null;
            }

            if (!_Deactivate())   // it will deactivate the current license
                return null;

            return NewLicense;
        }

        public clsInternationalLicense IssueInternationalLicense(int CreatedByUserID)
        {
            if (LicenseClassID != 3)
            {
                // You can only get an international license when you have already issued ordinary driving license
                return null;
            }

            if(clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(DriverID) != -1)
            {
                // The applicant has already an active international license
                return null;
            }

            if (!IsActive)
            {
                // The ordinary driving license must be active to issue international license
                return null;
            }

            if (IsDetained())
            {
                //The ordinary driving license must be not detained to issue international license 
                return null;
            }

            //Issuing the license ... 

            clsInternationalLicense InternationalLicense = new clsInternationalLicense();

            InternationalLicense.LicenseApplication.ApplicantPersonID = Driver.PersonID;

            InternationalLicense.LicenseApplication.CreatedByUserID   = CreatedByUserID;

            InternationalLicense.DriverID = Driver.ID;

            InternationalLicense.IssuedUsingLocalLicenseID = ID;

            InternationalLicense.IssueDate = DateTime.Today;

            InternationalLicense.ExpirationDate = InternationalLicense.IssueDate.AddYears(1);

            InternationalLicense.IsActive = true;

            InternationalLicense.CreatedByUserID = CreatedByUserID;

            //Saving ... 

            if (! InternationalLicense.Save())
            {
                return null;
            }

            return InternationalLicense;
        }
    }
}
