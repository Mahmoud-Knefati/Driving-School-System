

using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsLicenseClassesData
    {
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM LicenseClasses"; 

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
               Connection.Open();

               SqlDataReader reader =  Command.ExecuteReader();

                dt.Load(reader);

               reader.Close();
            }

            catch
            {
                return null;
            }

            finally
            {
                Connection.Close();
            }

            return dt;
        }

        public static bool GetLicenseClassInfoByID(int LicenseClassID , ref string ClassName , ref string ClassDescription 
            , ref byte MinimumAllowedAge , ref byte DefaultValidityLength , ref decimal ClassFees)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@LicenseClassID" , LicenseClassID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                    if (Reader.Read())
                    {
                        ClassName = (string)Reader["ClassName"];
                        ClassDescription = (string)Reader["ClassDescription"];
                        MinimumAllowedAge = (byte)Reader["MinimumAllowedAge"];
                        DefaultValidityLength = (byte)Reader["DefaultValidityLength"];
                        ClassFees = (decimal)Reader["ClassFees"];
                        Found = true;
                    }
                }
                Reader.Close();
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return Found;
        }
    }
}
