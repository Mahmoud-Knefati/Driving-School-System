using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsInternationalLicensesData
    {
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            int InternationalLicenseID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT InternationalLicenseID FROM InternationalLicenses
                            WHERE DriverID = @DriverID AND IsActive = 1";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result == null)
                {
                    return -1;
                }

                InternationalLicenseID = Convert.ToInt32(Result);
            }

            catch
            {
                return -1;
            }

            finally
            {
                Connection.Close();
            }

            return InternationalLicenseID;
        }

        public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID,
                                                 DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int InternationalLicenseID = -1; 
            SqlConnection Connection = new SqlConnection (clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO InternationalLicenses
                            (ApplicationID
                            ,DriverID
                            ,IssuedUsingLocalLicenseID
                            ,IssueDate
                            ,ExpirationDate
                            ,IsActive
                            ,CreatedByUserID)
                            VALUES
                            (@ApplicationID
                            ,@DriverID
                            ,@IssuedUsingLocalLicenseID
                            ,@IssueDate
                            ,@ExpirationDate
                            ,@IsActive
                            ,@CreatedByUserID)
                            SELECT SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null)
                {
                    InternationalLicenseID = Convert.ToInt32(Result);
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

            return InternationalLicenseID;
        }

        public static DataTable GetDriverInternationalLicense(int DriverID)
        {
            DataTable InternationalLicensesData = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT InternationalLicenseID , ApplicationID , IssuedUsingLocalLicenseID , IssueDate , 
                                ExpirationDate , IsActive
                                FROM InternationalLicenses
                                WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand (Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

             //   if (Reader.HasRows)
               // {
                    InternationalLicensesData.Load(Reader);
              //  }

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

            return InternationalLicensesData;
        }

        public static DataTable GetDriverInternationalLicensesByPersonID(int PersonID)
        {
            DataTable InternationalLicensesData = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT InternationalLicenseID , ApplicationID , IssuedUsingLocalLicenseID , IssueDate , ExpirationDate , IsActive
                            FROM InternationalLicenses INNER JOIN Drivers ON InternationalLicenses.DriverID = Drivers.DriverID
                            WHERE Drivers.PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                //   if (Reader.HasRows)
                // {
                InternationalLicensesData.Load(Reader);
                //  }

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

            return InternationalLicensesData;
        }

        public static bool GetInternationalLicenseInfoByID(int IntLicenseID, ref int ApplicationID, ref int DriverID, ref int LocalLicenseID,
                                                            ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool Found = true;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID"; 

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@InternationalLicenseID", IntLicenseID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (!Reader.HasRows || !Reader.Read())
                {
                    Reader.Close();
                    return false;
                }

                ApplicationID        = (int)Reader["ApplicationID"];
                DriverID             = (int)Reader["DriverID"];
                LocalLicenseID       = (int)Reader["IssuedUsingLocalLicenseID"];
                IssueDate            = (DateTime)Reader["IssueDate"];
                ExpirationDate       = (DateTime)Reader["ExpirationDate"];
                IsActive             = (bool)Reader["IsActive"];
                CreatedByUserID      = (int)Reader["CreatedByUserID"];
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
    }
}
