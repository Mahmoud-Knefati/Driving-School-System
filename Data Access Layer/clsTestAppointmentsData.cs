using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTestAppointmentsData
    {
        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalLicenseApplicationID , int TestTypeID)
        {
            DataTable dtTestAppointments = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM TestAppointments
                           WHERE LocalDrivingLicenseApplicationID = @LocalLicenseApplicationID AND TestTypeID = @TestTypeID 
                           ORDER BY TestAppointmentID DESC";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalLicenseApplicationID", LocalLicenseApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();
         
                dtTestAppointments.Load(Reader);        
            }

            catch
            {
                return null;
            }

            finally
            {
                Connection.Close();
            }

            return dtTestAppointments;
        }

        public static bool GetIfLocalLicenseApplicationHasScheduledTest(int LocalLicenseApplicationID , int TestTypeID)
        {
            bool HasScheduledTest = false; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT HasScheduledTest = 'true' FROM TestAppointments 
                           WHERE LocalDrivingLicenseApplicationID = @LocalLicenseApplicationID AND TestTypeID = @TestTypeID AND IsLocked = 0";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalLicenseApplicationID", LocalLicenseApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();

                object Obj = Command.ExecuteScalar();

                HasScheduledTest = (Obj != null);
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return HasScheduledTest;
        }

        public static bool GetTestAppointmenInfotByID
        (int TestAppointmentID , ref int TestTypeID , ref int LocalLicenseApplicationID , ref DateTime AppointmentDate , ref decimal PaidFees , ref int UserID , ref bool IsLocked , ref int RetakeTestApplicationID )
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID"; 

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    if(Reader.Read())
                    {
                        TestTypeID                = (int)     Reader["TestTypeID"];
                        LocalLicenseApplicationID = (int)     Reader["LocalDrivingLicenseApplicationID"];
                        AppointmentDate           = (DateTime)Reader["AppointmentDate"];
                        PaidFees                  = (decimal) Reader["PaidFees"];
                        UserID                    = (int)     Reader["CreatedByUserID"];
                        IsLocked                  = (bool)    Reader["IsLocked"];

                        if (Reader["RetakeTestApplicationID"] != DBNull.Value)
                        RetakeTestApplicationID = (int)Reader["RetakeTestApplicationID"];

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

        public static int AddNewTestAppointment(int TestTypeID, int LocalLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int UserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int TestAppointmentID = -1; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO TestAppointments
                          (TestTypeID
                          ,LocalDrivingLicenseApplicationID
                          ,AppointmentDate
                          ,PaidFees
                          ,CreatedByUserID
                          ,IsLocked
                          ,RetakeTestApplicationID)
                           VALUES (
                          @TestTypeID
                         ,@LocalDrivingLicenseApplicationID
                         ,@AppointmentDate
                         ,@PaidFees
                         ,@CreatedByUserID
                         ,@IsLocked
                         ,@RetakeTestApplicationID)
                          SELECT SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalLicenseApplicationID);
            Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", UserID);
            Command.Parameters.AddWithValue("@IsLocked", IsLocked);

            if (RetakeTestApplicationID == -1)
            {
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            }
            else
            {
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            }

            try
            {
                Connection.Open();

                TestAppointmentID = Convert.ToInt32(Command.ExecuteScalar());
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return TestAppointmentID;
        }

        public static bool UpdateTestAppointment(int TestAppointmentID, DateTime ApplicationDate)
        {
            int AffectedRows = 0; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE TestAppointments SET AppointmentDate = @AppointmentDate
                            WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@AppointmentDate", ApplicationDate);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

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

    }
}
