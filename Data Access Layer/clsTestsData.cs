using System;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsTestsData
    {
        public static int GetPassedTestCountForALocalLicenseApplication(int LocalLicenseApplicationID)
        {
            int PassedTestsCount = -1; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT NumberOfPassedTests = COUNT(TestTypeID)
                           FROM TestAppointments INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                           WHERE LocalDrivingLicenseApplicationID = @LocalLicenseApplicationID AND TestResult = 1";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalLicenseApplicationID", LocalLicenseApplicationID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result == null)
                {
                    return -1;
                }

                PassedTestsCount = Convert.ToInt32(Command.ExecuteScalar());
            }

            catch
            {
                return -1; 
            }

            finally
            {
                Connection.Close();
            }

            return PassedTestsCount;
        }

        public static int GetTestAttemptsCountForALocalLicenseApplication(int TestTypeID , int LocalLicenseApplicationID)
        {
            int LocalLicenseApplicationTestAttempts = -1; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT COUNT(*)
                           FROM Tests JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                           WHERE LocalDrivingLicenseApplicationID = @LocalLicenseApplicationID AND TestTypeID = @TestTypeID";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@LocalLicenseApplicationID", LocalLicenseApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();

                object Obj = Command.ExecuteScalar();

                LocalLicenseApplicationTestAttempts = (int)Obj;
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return LocalLicenseApplicationTestAttempts;
        }

        public static int AddNew(int TestAppointmentID , byte TestResult , string Notes , int UserID)
        {
            int TestID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Tests
                           (TestAppointmentID
                           ,TestResult
                           ,Notes
                           ,CreatedByUserID)
                           VALUES
                           (@TestAppointmentID
                           ,@TestResult
                           ,@Notes
                           ,@CreatedByUserID)
        
             UPDATE TestAppointments 
             SET IsLocked = 1 
             WHERE TestAppointmentID = @TestAppointmentID 

                            SELECT SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            Command.Parameters.AddWithValue("@TestResult", TestResult);
            Command.Parameters.AddWithValue("@Notes", Notes);
            Command.Parameters.AddWithValue("@CreatedByUserID", UserID);

            try
            {
                Connection.Open();

                TestID = Convert.ToInt32(Command.ExecuteScalar()); 
            }

            catch
            {
                return -1; 
            }

            finally
            {
                Connection.Close();
            }

            return TestID;
        }

        public static bool GetTestInfoByID(int TestID , ref int TestAppointmentID, ref byte TestResult, ref string Notes, ref int UserID)
        {
            bool Found = false; 
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * 
                            FROM Tests
                            WHERE TestID = @TestID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestID", TestID);

            
            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                TestAppointmentID = (int)   Reader["TestAppointmentID"];
                TestResult        = (byte)  Reader["TestResult"];
                Notes             = (string)Reader["Notes"];
                UserID            = (int)   Reader["CreatedByUserID"];
                Reader.Close();
                Found = true;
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

        public static bool Update(int TestID, string Notes)
        {
            int AffectedRows = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE Tests
                            SET  Notes = @Notes  
                            WHERE TestID = @TestID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestID", TestID);
            Command.Parameters.AddWithValue("@Notes", Notes);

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

        public static bool GetByTestAppointmentID(int TestAppointmentID, ref int TestID, ref byte TestResult, ref string Notes, ref int UserID)
        {
            bool Found = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * 
                            FROM Tests
                            WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                    if(Reader.Read())
                    {
                        TestID     = (int)Reader["TestID"];

                        TestResult = Convert.ToByte(Reader["TestResult"]);

                        if (Reader["Notes"] == DBNull.Value)
                        { 
                            Notes = ""; 
                        }
                        else
                        {
                            Notes = (string)Reader["Notes"];
                        }
                         

                        UserID = (int)Reader["CreatedByUserID"];
                        Reader.Close();
                        Found = true;
                    }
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

            return Found;
        }

        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT TestID 
                            FROM Tests
                            WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();

                TestID = Convert.ToInt32(Command.ExecuteScalar());  
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return TestID;
        }
    }
}
