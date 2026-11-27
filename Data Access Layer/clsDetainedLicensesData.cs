using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsDetainedLicensesData
    {
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dtDetainedLicenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT DetainID, DetainedLicenses.LicenseID, DetainDate, IsReleased, FineFees, 
                            ReleaseDate, NationalNo, FirstName + ' ' + SecondName + ISNULL(' ' + ThirdName , '') + ' ' + LastName AS FullName , ReleaseApplicationID
                            FROM DetainedLicenses                                                        INNER JOIN
                            Licenses	 ON DetainedLicenses.LicenseID			  = Licenses.LicenseID   INNER JOIN
                            Drivers		 ON Licenses.DriverID					  = Drivers.DriverID	 INNER JOIN
                            People       ON Drivers.PersonID					  = People.PersonID
                            ORDER BY ReleaseDate";

            SqlCommand Command = new SqlCommand(Query , Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                   dtDetainedLicenses.Load(Reader);
                }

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

            return dtDetainedLicenses;
        }

        public static int AddNewDetainedLicense(int LicenseID , decimal FineFees , int CreatedByUserID)
        {
            int ID = -1; 
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO DetainedLicenses
                           (LicenseID
                           ,DetainDate
                           ,FineFees
                           ,CreatedByUserID
                           ,IsReleased
                           ,ReleaseDate
                           ,ReleasedByUserID
                           ,ReleaseApplicationID)
                            VALUES
                           (@LicenseID 
                           ,@DetainDate
                           ,@FineFees
                           ,@CreatedByUserID 
                           ,@IsReleased 
                           ,@ReleaseDate
                           ,@ReleasedByUserID 
                           ,@ReleaseApplicationID)
                            SELECT SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID" , LicenseID);
            Command.Parameters.AddWithValue("@DetainDate", DateTime.Today);
            Command.Parameters.AddWithValue("@FineFees"  , FineFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@IsReleased", false);
            Command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
            Command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
            Command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result == null)
                {
                    return -1;
                }

                ID = Convert.ToInt32(Result);
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return ID;
        }

        public static bool ReleaseLicense(int DetainID , int ReleaseApplicationID , int ReleasedByUserID)
        {
            int RowsAffected = 0; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE DetainedLicenses
                             SET IsReleased = 1
                            ,ReleaseDate = @ReleaseDate
                            ,ReleasedByUserID = @ReleasedByUserID
                            ,ReleaseApplicationID = @ReleaseApplicationID
                             WHERE DetainID = @DetainID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ReleaseDate", DateTime.Today);
            Command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            Command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            Command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return RowsAffected == 1;
        }

        public static bool GetDetainedLicenseInfoByDetainID(int DetainID ,ref int LicenseID, ref DateTime DetainDate, ref decimal FineFees , ref int CreatedByUserID)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM DetainedLicenses
                             WHERE DetainID = @DetainID AND IsReleased = 0";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                    if(Reader.Read())
                    {
                        LicenseID = (int)Reader["LicenseID"];
                        DetainDate           = (DateTime)Reader["DetainDate"];
                        FineFees             = (decimal)Reader["FineFees"];
                        CreatedByUserID      = (int)Reader["CreatedByUserID"];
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

        public static int GetDetainmentID(int LicenseID)
        {
           int DetainmentID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT DetainID FROM DetainedLicenses
                             WHERE LicenseID = @LicenseID AND IsReleased = 0";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null)
                {
                    DetainmentID = Convert.ToInt32(Result);
                }
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return DetainmentID;
        }

        public static bool IsDetainmentReleased(int DetainID)
        {
            bool IsReleased = default;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT IsReleased FROM DetainedLicenses
                             WHERE DetainID = @DetainID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null)
                {
                    IsReleased = Convert.ToBoolean(Result);
                }
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return IsReleased;
        }
    }    
}
