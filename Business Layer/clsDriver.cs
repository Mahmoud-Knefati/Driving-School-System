using System;
using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsDriver
    {
        public int ID                     {set; get;}
        public int PersonID               {set; get;}  
        public clsPerson Person           {set; get;}
        public DateTime CreationDate      {set; get;}
        public int CreatedByUserID        {set; get; }

        public string FullName
        {
            get
            {
                return Person.FullName;
            }
        }

        public string NationalNo
        {
            get
            {
                return Person.NationalNo;
            }
        }

        public string Gender
        {
            get
            {
                return Person.Gender == 0 ? "Male" : "Female"; 
            }
        }

        public DateTime DateOfBirth
        {
            get
            {
                return Person.DateOfBirth;
            }
        }

        public string ImagePath
        {
            get
            {
                return Person.ImagePath;
            }
        }

        public clsDriver()
        {
            ID = PersonID = CreatedByUserID = -1;
            CreationDate = default;
        }

        public static DataTable GetAllDriversInfo()
        {
            return clsDriversData.GetAllDriversInfo();
        }

        private bool _AddNewDriver()
        {
            ID = clsDriversData.AddNewDriver(PersonID , CreatedByUserID , CreationDate);

            return ID != -1; 
        }

        public bool Save()
        {
            return _AddNewDriver(); 
        }

        private clsDriver(int DriverID , int PersonID ,  DateTime CreationDate , int CreatedByUserID)
        {
            ID = DriverID;
            this.PersonID = PersonID;
            Person = clsPerson.Find(PersonID);
            this.CreationDate = CreationDate;
            this.CreatedByUserID = CreatedByUserID;
        }

        public static clsDriver FindByPersonID(int PersonID)
        {
            int DriverID = default, CreatedByUserID = default;
            DateTime CreationDate = default;

            if(clsDriversData.GetDriverInfoByPersonID(PersonID , ref DriverID , ref CreatedByUserID , ref CreationDate))
                       return new clsDriver(DriverID , PersonID , CreationDate , CreatedByUserID);

                       return null;
        }

       

        public static clsDriver FindByDriverID(int DriverID)
        {
            int PersonID = default, CreatedByUserID = default;
            DateTime CreationDate = default;

            if (clsDriversData.GetDriverInfoByDriverID(DriverID, ref PersonID,  ref CreatedByUserID, ref CreationDate))
                return new clsDriver(DriverID, PersonID, CreationDate, CreatedByUserID);

               return null;
        }

         public static int GetDriverIDByPersonID(int PersonID)
         {
            return clsDriversData.GetDriverIDByPersonID(PersonID);
         }

        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternatioinalLicenseByDriverID(DriverID);
        }
    }
}
