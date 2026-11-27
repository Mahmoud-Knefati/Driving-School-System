using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsDriversData
    {
        public static int AddNewDriver(int PersonID , int CreatedByUserID , DateTime CreationDate)
        {
            int DriverID = -1; 
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Drivers(PersonID ,CreatedByUserID,CreatedDate)
                            VALUES              (@PersonID,@CreatedByUserID,@CreatedDate)
                            SELECT SCOPE_IDENTITY()"; 

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@CreatedDate", CreationDate);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result == null)
                {
                    return -1;
                }

                DriverID = Convert.ToInt32(Command.ExecuteScalar());
            }
            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return DriverID;
        }

        public static bool GetDriverInfoByPersonID(int PersonID ,ref int DriverID,ref int CreatedByUserID,ref DateTime CreationDate)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM Drivers WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (!Reader.HasRows)
                {
                    Reader.Close();
                    return false;
                }

                if (!Reader.Read())
                {
                    Reader.Close();
                    return false;
                }


                DriverID = (int)Reader["DriverID"];
                CreatedByUserID = (int)Reader["CreatedByUserID"];
                CreationDate = (DateTime)Reader["CreatedDate"];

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

            return true;
        }

        public static bool GetDriverInfoByDriverID(int DriverID , ref int PersonID, ref int CreatedByUserID, ref DateTime CreationDate)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM Drivers WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (!Reader.HasRows)
                    return false;

                if (!Reader.Read())
                    return false;


                PersonID = (int)Reader["PersonID"];
                CreatedByUserID = (int)Reader["CreatedByUserID"];
                CreationDate = (DateTime)Reader["CreatedDate"];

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

            return true;
        }

        public static DataTable GetAllDriversInfo()
        {
            DataTable DriversData = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT DriverID , D.PersonID , NationalNo , FirstName + ' ' + SecondName + ' ' + ISNULL(ThirdName + ' ' , '') + LastName AS FullName , CreatedDate ,
                           (SELECT COUNT(LicenseID) FROM Licenses WHERE D.DriverID = Licenses.DriverID AND IsActive = 1) AS NumberOfActiveLicenses
                           FROM Drivers D INNER JOIN People P ON D.PersonID = P.PersonID
                           ORDER BY DriverID DESC";


            SqlCommand Command = new SqlCommand(Query , Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                DriversData.Load(Reader);

                Reader.Close();
            }

            catch
            {
                return null; 
            }

            finally
            {
                Connection.Close();
            }

            return DriversData;
        }

        public static int GetDriverIDByPersonID(int PersonID)
        {
            int DriverID = -1; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT DriverID FROM Drivers WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result == null)
                {
                    return -1;
                }

                DriverID = Convert.ToInt32(Result);
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return DriverID;
        }
    }
}
