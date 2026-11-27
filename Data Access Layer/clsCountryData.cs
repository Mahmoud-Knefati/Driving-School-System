using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsCountryData
    {
        public static DataTable GetAllCountries()
        {
            DataTable dtCountries = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT CountryName FROM Countries";

            SqlCommand command = new SqlCommand(query, connection); 

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows) 
                dtCountries.Load(reader);
                reader.Close();
            }

            catch
            {

            }

            finally
            {
               connection.Close();
            }

            return dtCountries;
        }

        public static bool GetCountryNameByID(int CountryID ,  ref string CountryName)
        {       
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT CountryName FROM Countries WHERE CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID" , CountryID);

            try
            {
                connection.Open();

                object obj = command.ExecuteScalar();

                CountryName = obj?.ToString() ?? CountryName;

                IsFound = obj != null;  
            }

            catch
            {

            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool GetCountryIDByName(string CountryName , ref int CountryID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT CountryID FROM Countries WHERE CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                object obj = command.ExecuteScalar();

                if (obj != null)
                {
                    CountryID = (int)obj;
                    IsFound = true;
                }
            }

            catch
            {

            }

            finally
            {
                connection.Close();
            }
            return IsFound ;
        }
    }
}
