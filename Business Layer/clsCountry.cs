using System.Data;
using DataAccessLayer;


namespace BusinessLayer
{
    public class clsCountry
    {
        public int CountryID { set; get; }

        public string CountryName { get;}

        private clsCountry(int CountryID , string CountryName)
        {
            this.CountryID = CountryID ;
            this.CountryName = CountryName ;
        }
       
        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = default;

            if (clsCountryData.GetCountryNameByID(CountryID , ref CountryName))
            {
                return new clsCountry(CountryID , CountryName);
            }

            return null;
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = default;

            if(clsCountryData.GetCountryIDByName(CountryName , ref CountryID))
            {
                return new clsCountry(CountryID, CountryName);
            }

            return null;       
        }
    }
}
