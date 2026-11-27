using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsApplicationsData
    {

        public static int AddNewApplication(int ApplicantPersonID , DateTime AppDate , int AppTypID , byte AppStatusID , DateTime LastStatusDate , decimal PaidFees , int UserID)
        {
            int AppID = -1 ;
            SqlConnection Connection = new SqlConnection (clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Applications
                          (ApplicantPersonID
                          ,ApplicationDate
                          ,ApplicationTypeID
                          ,ApplicationStatus
                          ,LastStatusDate
                          ,PaidFees
                          ,CreatedByUserID)
                           VALUES
                          (@ApplicantPersonID
                          ,@Date
                          ,@ApplicationTypeID
                          ,@ApplicationStatus
                          ,@LastStatusDate
                          ,@PaidFees
                          ,@CreatedByUserID)   
                          SELECT SCOPE_IDENTITY();";


            SqlCommand Command = new SqlCommand (Query, Connection);

            Command.Parameters.AddWithValue("@ApplicantPersonID" , ApplicantPersonID);
            Command.Parameters.AddWithValue("@Date"   , AppDate);
            Command.Parameters.AddWithValue("@ApplicationTypeID" , AppTypID);
            Command.Parameters.AddWithValue("@ApplicationStatus" , AppStatusID);
            Command.Parameters.AddWithValue("@LastStatusDate"    , LastStatusDate);
            Command.Parameters.AddWithValue("@PaidFees"          , PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID"   , UserID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    AppID = InsertedID;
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

            return AppID; 
        }

        public static bool UpdateApplicationStatus(int AppID , byte AppStatusID)
        {
            int AffectedRows = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString) ;

            string Query = @"UPDATE Applications
                            SET 
                                   ApplicationStatus = @ApplicationStatus  ,
                                   LastStatusDate    = @LastStatusDate 
                           WHERE   ApplicationID     = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationStatus", AppStatusID);
            Command.Parameters.AddWithValue("@LastStatusDate"   , DateTime.Now);
            Command.Parameters.AddWithValue("@ApplicationID"    , AppID);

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

        public static bool GetApplicationInfoByID(int ApplicationID,
            ref int PersonID, ref DateTime Date , ref byte Status ,
            ref DateTime LastStatusDate , ref decimal Fees , ref int UserID)
        {
            bool Found = false; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT ApplicantPersonID , ApplicationDate , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID
                             FROM   Applications
                             WHERE  ApplicationID = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@ApplicationID" , ApplicationID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                    if (Reader.Read())
                    {
                        PersonID       = (int)     Reader["ApplicantPersonID"];
                        Date           = (DateTime)Reader["ApplicationDate"];
                        Status         = (byte)    Reader["ApplicationStatus"];
                        LastStatusDate = (DateTime)Reader["LastStatusDate"];
                        Fees           = (decimal) Reader["PaidFees"];
                        UserID         = (int)     Reader["CreatedByUserID"];
                        Found          = true;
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

        public static bool DeleteApplication(int ApplicationID)
        {
            bool Deleted = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"DELETE Applications WHERE ApplicationID = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                Connection.Open();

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

            return Deleted;
        }

        public static DataTable GetAllApplicationsDataOfType(int ApplicationTypeID)
        {
            DataTable dtApplicatioins = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT ApplicationID , ApplicantPersonID , ApplicationDate , 
                             CASE ApplicationStatus
                             WHEN 1 THEN 'New' 
                             WHEN 2 THEN 'Cancelled' 
                             WHEN 3 THEN 'Completted' END AS ApplicationStatus , 
                             LastStatusDate , PaidFees , CreatedByUserID
                             FROM Applications
                             WHERE ApplicationTypeID = @ApplicationTypeID";


            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
               Connection.Open();

               SqlDataReader Reader = Command.ExecuteReader();

               if (Reader.HasRows)
               {
                    dtApplicatioins.Load(Reader);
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

            return dtApplicatioins;
        }
    }
}
