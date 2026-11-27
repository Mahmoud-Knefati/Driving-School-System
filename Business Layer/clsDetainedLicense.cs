using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsDetainedLicense
    {
        public int            DetainID             {set; get;}
        public int            LicenseID            {set; get;}
        public DateTime       DetainDate           {set; get;}
        public decimal        FineFees             {set; get;}
        public int            CreatedUserID        {set; get;}
        public bool           IsReleased           {set; get;}
        public DateTime       ReleaseDate          {set; get;}
        public int            ReleasedByUserID     {set; get;}
        public int            ReleaseApplicationID {set; get;}

        public clsDetainedLicense()
        {
            IsReleased = false;
        }

        private clsDetainedLicense(int DetainID , int LicenseID , DateTime DetainDate , decimal FineFees , int CreatedByUserID , 
                                   bool IsReleased , DateTime ReleaseDate , int ReleasedByUserID , int ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicensesData.GetAllDetainedLicenses();
        }

        private bool _AddNewDetainedLicense()
        {
            DetainID = clsDetainedLicensesData.AddNewDetainedLicense(LicenseID, FineFees, CreatedUserID);

            return DetainID != -1; 
        }

        private bool _ReleaseTheLicense()
        {
             return clsDetainedLicensesData.ReleaseLicense(DetainID , ReleaseApplicationID , ReleasedByUserID);
        }

        public bool Save()
        {
            if(! IsReleased) 
            return _AddNewDetainedLicense();

            //The license has been released 
            return _ReleaseTheLicense();
        }

        public static clsDetainedLicense Find(int DetainID)
        {
            int LicenseID = default , CreatedByUserID = default;

            DateTime DetainDate = default ;

            decimal FineFees = default; 

            if (clsDetainedLicensesData.GetDetainedLicenseInfoByDetainID(DetainID, ref LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID))
            {
                return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, false, default, -1, -1); 
            }

            return null;
        }

        public static int GetDetainmentID(int LicenseID)
        {
           return  clsDetainedLicensesData.GetDetainmentID(LicenseID);
        }

        public static bool IsDetainmentReleased(int DetainID)
        {
            return clsDetainedLicensesData.IsDetainmentReleased(DetainID);
        }
    }
}
