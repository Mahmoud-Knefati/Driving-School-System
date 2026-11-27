using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsLicenseClass
    {
        public int LicenseClassID { set; get; }
        public string ClassName { set; get; }
        public string ClassDescription { set; get; }
        public byte MinimumAllowedAge {  set; get; }
        public byte DefaultValidityLength {  set; get; }
        public decimal ClassFees { set; get; }

        public static DataTable GetAllLicenceClasses()
        {
           return clsLicenseClassesData.GetAllLicenseClasses();
        }

        private clsLicenseClass(int LicenseClassID , string ClassName , string ClassDescription , byte MinimumAllowedAge , byte DefaultValidityLength ,  decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID ;
            this.ClassName = ClassName ;
            this.ClassDescription = ClassDescription ;
            this.MinimumAllowedAge = MinimumAllowedAge ;
            this.DefaultValidityLength = DefaultValidityLength ;
            this.ClassFees = ClassFees ;
        }

        public static clsLicenseClass Find(int LicenseClassID)
        {
            string ClassName = default, ClassDescription = default;

            byte MinimumAllowedAge = default, DefaultValidityLength = default;

            decimal ClassFees = default;

            if (clsLicenseClassesData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
            {
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            else
            {
                return null;
            }
        }
    }
}
