using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsInternationalLicenseApplication : clsApplication
    {
        public int InternationalLicenseApplicationID
        {
            get
            {
                return ApplicationID;
            }
        }

        public clsInternationalLicenseApplication() : base(enApplicationType.NewInternationalDrivingLicense)
        {
            Status = enApplicationStatus.Completed;
        }

        public static new bool Delete(int InternationalApplicationID)
        {
            return clsApplication.Delete(InternationalApplicationID); 
        }

        public static DataTable GetAllApplicationsData()
        {
            return GetAllApplicationsDataOfType(enApplicationType.NewInternationalDrivingLicense);
        }
    }
}
