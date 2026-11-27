using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class clsTestType
    {

        public enum enTestTypes { VisionTest = 1 , WrittenTest =  2  , StreetTest = 3 };

        public enTestTypes ID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Fees { get; set; }


        private clsTestType(enTestTypes ID, string Title, string Description , decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
        }

        public static DataTable GetAllTestsTypes()
        {
            return clsTestTypesData.GetAllTestsTypes();
        }

        public static clsTestType Find(enTestTypes ID)
        {
            string Title = default , Description = default;
            decimal Fees = default;

            if (clsTestTypesData.GetTestTypeInfoByID((int) ID , ref Title, ref Description , ref Fees))
            {
                return new clsTestType(ID, Title, Description , Fees);
            }

            else
            {
                return null;
            }
        }

        public bool Save()
        {
            return clsTestTypesData.UpdateTestType((int) ID, Title, Description, Fees);
        }
    }
}
