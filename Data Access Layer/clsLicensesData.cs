using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLicensesData
    {
        public static int AddNewLicense(int ApplicationID, int DriverID,  int LicenseClassID, DateTime IssueDate,
                                        DateTime ExpirationDate,  string Notes,  decimal PaidFees,  bool IsActive,
                                        int IssueReason,  int CreatedUserID)
        {
            int LicenseID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Licenses
                           (ApplicationID
                           ,DriverID
                           ,LicenseClass
                           ,IssueDate
                           ,ExpirationDate
                           ,Notes
                           ,PaidFees
                           ,IsActive
                           ,IssueReason
                           ,CreatedByUserID)
                            VALUES
                           (@ApplicationID
                           ,@DriverID
                           ,@LicenseClass
                           ,@IssueDate
                           ,@ExpirationDate
                           ,@Notes
                           ,@PaidFees
                           ,@IsActive
                           ,@IssueReason
                           ,@CreatedByUserID)
                           SELECT SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes == "")
            {
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            {
                Command.Parameters.AddWithValue("@Notes", Notes);
            }

            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@IssueReason", IssueReason);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedUserID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result == null)
                    return -1; 

                LicenseID = Convert.ToInt32(Command.ExecuteScalar());
            }

            catch 
            {
                    return -1; 
            }

            finally
            {
                Connection.Close();
            }

            return LicenseID;
        }

        public static bool GetLicenseInfoByBaseApplicationID(int ApplicationID, ref int LicenseID, ref int DriverID, ref int LicenseClassID, 
                                                            ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, 
                                                            ref bool IsActive, ref byte IssueReason, ref int CreatedUserID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM Licenses WHERE ApplicationID = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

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

                LicenseID = (int)Reader["LicenseID"];
                DriverID = (int)Reader["DriverID"];
                LicenseClassID = (int)Reader["LicenseClass"];
                IssueDate = (DateTime)Reader["IssueDate"];
                ExpirationDate = (DateTime)Reader["ExpirationDate"];

                if (Reader["Notes"] != DBNull.Value)
                {
                    Notes = (string)Reader["Notes"];
                }

                else
                {
                    Notes = "";
                }

                PaidFees = (decimal)Reader["PaidFees"];
                IsActive = (bool)Reader["IsActive"];
                IssueReason = (byte)Reader["IssueReason"];
                CreatedUserID = (int)Reader["CreatedByUserID"];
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

        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClassID,
                                                    ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees,
                                                    ref bool IsActive, ref byte IssueReason, ref int CreatedUserID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * FROM Licenses WHERE LicenseID = @LicenseID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

                ApplicationID =  (int)Reader["ApplicationID"];
                DriverID = (int)      Reader["DriverID"];
                LicenseClassID = (int)Reader["LicenseClass"];
                IssueDate = (DateTime)Reader["IssueDate"];
                ExpirationDate = (DateTime)Reader["ExpirationDate"];

                if (Reader["Notes"] != DBNull.Value)
                {
                    Notes = (string)Reader["Notes"];
                }

                else
                {
                    Notes = "";
                }

                PaidFees = (decimal)Reader["PaidFees"];
                IsActive = (bool)Reader["IsActive"];
                IssueReason = (byte)Reader["IssueReason"];
                CreatedUserID = (int)Reader["CreatedByUserID"];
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


        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1; 

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT LicenseID
                            FROM Licenses INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                            WHERE PersonID = @PersonID AND LicenseClass = @LicenseClassID AND IsActive = 1";

            SqlCommand Command = new SqlCommand(Query , Connection);

            Command.Parameters.AddWithValue("@PersonID" , PersonID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if(result == null)
                    return -1;

                LicenseID = Convert.ToInt32(result);
            }
            catch 
            {
                return -1;
            }
            finally
            {
                Connection.Close();
            }
            
            return LicenseID;
        }

        public static DataTable GetDriverLicenses(int DriverID) 
        {
            DataTable LicensesData = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT LicenseID , DriverID , CASE LicenseClass 
                            WHEN 1 THEN  'Class 1 - Small Motorcycle'
                            WHEN 2 THEN  'Class 2 - Heavy Motorcycle License'
                            WHEN 3 THEN  'Class 3 - Ordinary driving license'
                            WHEN 4 THEN  'Class 4 - Commercial'
                            WHEN 5 THEN  'Class 5 - Agricultural'
                            WHEN 6 THEN  'Class 6 - Small and medium bus'
                            WHEN 7 THEN  'Class 7 - Truck and heavy vehicle'
                            END AS LicenseClass , IssueDate , ExpirationDate , IsActive 
                            FROM Licenses
                            WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query,Connection);

            Command.Parameters.AddWithValue("@DriverID" , DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    LicensesData.Load(Reader);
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

            return LicensesData;
        }

        public static bool DeactivateLicense(int LicenseID)
        {
            int AffectedRows = 0; 
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE Licenses
                            SET IsActive = 0
                            WHERE LicenseID = @LicenseID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

            return AffectedRows == 1;
        }
    }
}
