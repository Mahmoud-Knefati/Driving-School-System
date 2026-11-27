

using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsLocalLicenseApplicationData
    {
        public static DataTable GetAllLocalLicenseApplications()
        {
            DataTable dt = new DataTable(); 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM LocalDrivingLicenseApplications_View ORDER BY LocalDrivingLicenseApplicationID DESC";


            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                dt.Load(Reader);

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

            return dt;
        }

        public static int AddNewLocalLicenseApplication(int ApplicationID , int LicenseClassID)
        {
            int LocalDrivingLicenseApplication = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID ,LicenseClassID) VALUES (@ApplicationID , @LicenseClassID); SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@ApplicationID"  , ApplicationID);
            Command.Parameters.AddWithValue("@LicenseClassID" , LicenseClassID);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null)
                {
                    if (int.TryParse(result.ToString(), out int InsertedID))
                    {
                        LocalDrivingLicenseApplication = InsertedID;
                    }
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

            return LocalDrivingLicenseApplication;
        }

        public static bool UpdateLocalLicenseApplication(int LicenseClassID , int LocalDrivingLicenseApplication)
        {
            int AffectedRows = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString) ;

            string Query = @"UPDATE LocalDrivingLicenseApplications SET LicenseClassID = @LicenseClassID WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID"; 

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);

            try
            {
                Connection.Open();

                AffectedRows = Command.ExecuteNonQuery();
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }
            return AffectedRows > 0; 
        }

        public static bool GetLocalLicenseApplicationByID(int LocalDrivingLicenseApplicationID ,  ref int ApplicationID  , ref int LicenseClassID)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID" , LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    if(Reader.Read())
                    {
                        ApplicationID = (int)Reader["ApplicationID"];
                        LicenseClassID = (int)Reader["LicenseClassID"];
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

        public static bool FindByPersonIDAndLicenseClassID(int PersonID, int LicenseClassID , ref int LocalDrivingLicenseApplicationID , ref int ApplicationID , ref int UserID , ref DateTime ApplicationDate , ref DateTime LastStatusDate , ref byte ApplicationStatus , ref decimal PaidFees)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT  LocalDrivingLicenseApplicationID , Applications.ApplicationID ,
	                    	 ApplicationDate , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID

                             FROM   LocalDrivingLicenseApplications INNER JOIN Applications 
                             ON     Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             WHERE  LicenseClassID = @LicenseClassID AND ApplicantPersonID = @ApplicantPersonID AND ApplicationStatus IN (1 , 3)";


            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    if(Reader.Read())
                    {
                        LocalDrivingLicenseApplicationID = (int)     Reader["LocalDrivingLicenseApplicationID"];
                        ApplicationID                    = (int)     Reader["ApplicationID"];
                        ApplicationDate                  = (DateTime)Reader["ApplicationDate"];
                        ApplicationStatus                = (byte)    Reader["ApplicationStatus"];
                        LastStatusDate                   = (DateTime)Reader["LastStatusDate"];
                        PaidFees                         = (decimal) Reader["PaidFees"];
                        UserID                           = (int)     Reader["CreatedByUserID"];
                        Found = true;
                    }
                }

                Reader.Close();           
            }

            catch
            {
                return false ;
            }

            finally
            {
                Connection.Close();
            }

            return Found ;
        }

        public static bool DeleteLocalLicenseApplication(int LocalLicenseApplicationID , out int BaseApplicationID)
        {
            BaseApplicationID = -1;

            bool Deleted = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            try
            { 
                string Query = @"SELECT ApplicationID FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                SqlCommand Command = new SqlCommand(Query, Connection);

                Connection.Open();

                object Result = Command.ExecuteReader();

                if (Result == null)
                {
                    return false;
                }

                BaseApplicationID = Convert.ToInt32(Result);

                Query = @"DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalLicenseApplicationID);

                Deleted = (Command.ExecuteNonQuery() == 1);    
            }

            catch
            {
               // return false; 
            } 

            finally
            {
                Connection.Close();
            }

            return Deleted ;
        }
    }
}
