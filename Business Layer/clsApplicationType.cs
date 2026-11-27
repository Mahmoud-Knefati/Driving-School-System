using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsApplicationType
    {
        public int ID { get; set; } 

        public string Title { get; set; }   

        public decimal Fees { get; set; }   

        private clsApplicationType(int ID , string Title , decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
        }

        public static DataTable GetAllApplicationsTypes()
        {
            return clsApplicationTypesDataAccess.GetAllApplicationsTypes();
        }

        public static clsApplicationType Find(int ID)
        {
            string Title = default;
            decimal Fees = default;

            if (clsApplicationTypesDataAccess.Find(ID, ref Title, ref Fees))
            {
                return new clsApplicationType(ID, Title, Fees);
            }

            else 
            {
                return null;
            }
        }

        public static clsApplicationType Find(clsApplication.enApplicationType ApplicationType)
        {
            return Find((int)ApplicationType);
        }

        public bool Save()
        {
             return clsApplicationTypesDataAccess.UpdateApplicationType(ID , Title , Fees);
        }
    }
}
