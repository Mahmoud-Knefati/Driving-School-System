using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsInternationalLicense
    {
        public int ID                                                {get; set;}    
        public int ApplicationID                                     {get; set;}
        public clsInternationalLicenseApplication LicenseApplication {get; set;}
        public int DriverID                                          {get; set;}
        public clsDriver Driver                                      {get; set;}
        public int IssuedUsingLocalLicenseID                         {get; set;}
        public DateTime IssueDate                                    {get; set;}
        public DateTime ExpirationDate                               {get; set;}
        public bool IsActive                                         {get; set;}
        public int CreatedByUserID                                   {get; set;}

        public static DataTable GetDriverInternatioinalLicenseByDriverID(int DriverID)
        {
            return clsInternationalLicensesData.GetDriverInternationalLicense(DriverID);
        }

        public static DataTable GetDriverInternatioinalLicenseByPersonID(int PersonID)
        {
            return clsInternationalLicensesData.GetDriverInternationalLicensesByPersonID(PersonID);
        }

        private bool _AddNewInternationalLicense()
        {
            ID = clsInternationalLicensesData.AddNewInternationalLicense(ApplicationID , DriverID , IssuedUsingLocalLicenseID , 
                                                                        IssueDate , ExpirationDate , IsActive , CreatedByUserID);

            return ID != -1;
        }

        public clsInternationalLicense()
        {
            LicenseApplication = new clsInternationalLicenseApplication();
        }

        private clsInternationalLicense(int IntLicenseID , int ApplicationID , int DriverID , int LocalLicenseID , DateTime IssuedDate , DateTime ExpirationDate , 
                                         bool IsActive , int CreatedByUserID)
        {
            ID = IntLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            Driver = clsDriver.FindByDriverID(DriverID);
            IssuedUsingLocalLicenseID = LocalLicenseID;
            this.IssueDate = IssuedDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = default, DriverID = default, LocalLicenseID = default, CreatedByUserID = default;

            bool IsActive = default;

            DateTime IssueDate = default, ExpirationDate = default;

            if(clsInternationalLicensesData.GetInternationalLicenseInfoByID(InternationalLicenseID , ref ApplicationID ,ref  DriverID ,ref  LocalLicenseID ,
                ref IssueDate , ref ExpirationDate , ref IsActive ,ref CreatedByUserID))
            {
                return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, LocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);

            }

            return null;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicensesData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByPersonID(int PersonID)
        {
            return GetActiveInternationalLicenseIDByDriverID(clsDriver.GetDriverIDByPersonID(PersonID));
        }

        public bool Save()
        {
            if (! LicenseApplication.Save())
            {
                return false;
            }

            ApplicationID = LicenseApplication.ApplicationID;

            if (! _AddNewInternationalLicense())
            {
                clsInternationalLicenseApplication.Delete(ApplicationID);
                return false;
            }

            return true;
        }
    }
}
