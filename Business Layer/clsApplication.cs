using System;
using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsApplication
    {
        public    enum enApplicationStatus : byte { New = 1, Cancelled, Completed };

        protected enum enApplicationMode { Add, Update };
        protected      enApplicationMode Mode;

        public enum enApplicationType
        {
            NewLocalLicense = 1 , RenewDrivingLicense , ReplacementForLostDrivingLicense  , ReplacementForDamagedDrivingLicense  ,
            ReleaseDetainedDrivingLicense , NewInternationalDrivingLicense, RetakeTest
        }

       

        public int ApplicationID { set; get; }

        public int ApplicantPersonID {  set; get; }

        private clsPerson _Person;

        public clsPerson Person 
        { 
            set 
            {
                _Person = value;
            }
            
            get 
            {
                if (ApplicantPersonID == -1)
                {
                    return null; 
                }

                if(_Person == null)
                {
                   return _Person = clsPerson.Find(ApplicantPersonID);
                }

                return _Person;
            } 
        }   

        public DateTime Date {  set; get; }

        public enApplicationType Type { set; get; }

        public enApplicationStatus Status { set; get; } 

        public DateTime LastStatusDate { set; get; }

        public decimal PaidFees { set; get; }   

        public int CreatedByUserID {  set; get; }    

        public clsApplication(enApplicationType ApplicationType)
        {
             ApplicationID   = -1;
             ApplicantPersonID = -1;
             Person          = null;
             Type            = ApplicationType;
             Status          = enApplicationStatus.New;
             PaidFees        = clsApplicationType.Find(ApplicationType).Fees;
             CreatedByUserID = -1;
             Mode            = enApplicationMode.Add;
        }


        protected clsApplication(int ApplicationID , int PersonID , enApplicationType ApplicationType , DateTime Date , enApplicationStatus Status , DateTime LastStatusDate , decimal PaidFees , int CreatedByUserID)
        {
            this.ApplicationID   = ApplicationID;
            ApplicantPersonID    = PersonID;
            Person               = clsPerson.Find(PersonID);
            Type                 = ApplicationType;
            this.Date            = Date;
            this.Status          = Status;
            this.LastStatusDate  = LastStatusDate;
            this.PaidFees        = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            Mode                 = enApplicationMode.Update;
        }

        public static clsApplication FindBaseApplicationByID(int ApplicationID)
        {
            int PersonID = default, CreatedByUserID = default, ApplicationType = default ;
            byte ApplicationStatus = default;  
            DateTime ApplicationDate = default, LastStatusDate = default;
            decimal PaidFees = default;

            if (clsApplicationsData.GetApplicationInfoByID(ApplicationID, ref PersonID, ref ApplicationDate, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ApplicationID , PersonID , (enApplicationType) ApplicationType , ApplicationDate , (enApplicationStatus)ApplicationStatus
                    , LastStatusDate , PaidFees , CreatedByUserID);                                                        
                                    
            }

            return null;
        }

        private bool _AddNew()
        {
            Date = LastStatusDate = DateTime.Now;

            ApplicationID = clsApplicationsData.AddNewApplication(ApplicantPersonID, Date, (int)Type , (byte) Status, LastStatusDate, PaidFees , CreatedByUserID);

            return ApplicationID != -1; 
        }

        public static bool Delete(int ApplicationID)
        {
            return clsApplicationsData.DeleteApplication(ApplicationID); 
        }

        public bool Cancel()
        {
            LastStatusDate = DateTime.Now;
            Status = enApplicationStatus.Cancelled;

            return clsApplicationsData.UpdateApplicationStatus(ApplicationID, (byte)enApplicationStatus.Cancelled);
        }

        public bool SetComplete()
        {
            LastStatusDate = DateTime.Now;
            Status = enApplicationStatus.Completed;

            return clsApplicationsData.UpdateApplicationStatus(ApplicationID, (byte)enApplicationStatus.Completed);
        }

        protected static DataTable GetAllApplicationsDataOfType(enApplicationType ApplicationType)
        {
            return clsApplicationsData.GetAllApplicationsDataOfType((int)ApplicationType);  
        }

        public virtual bool Save()
        {
            switch (Mode)
            {
                case enApplicationMode.Add:

                    if (_AddNew())            
                    {
                        Mode = enApplicationMode.Update;
                        return true;
                    }
                    return false;


             
                default:
                    return false;
            }
        }
    }
}
