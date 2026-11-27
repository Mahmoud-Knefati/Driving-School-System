using System.Data.SqlClient;
using System.Data;


namespace DataAccessLayer
{
    public class clsTestTypesData
    {
        public static DataTable GetAllTestsTypes()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = "SELECT * FROM TestTypes";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                dt.Load(reader);

                reader.Close();

            }

            catch
            {

            }

            finally
            {
                Connection.Close();
            }

            return dt;
        }

        public static bool GetTestTypeInfoByID(int ID, ref string Title, ref string Description , ref decimal Fees)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * 
                            FROM TestTypes
                            WHERE TestTypeID = @TestTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", ID);


            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    if (reader.Read())
                    {

                        Title =       (string)reader["TestTypeTitle"];
                        Description = (string)reader["TestTypeDescription"];
                        Fees = (decimal)      reader["TestTypeFees"];
                        Found = true;
                    }
                }
                reader.Close();
            }

            catch
            {
                Found = false;
            }

            finally
            {
                Connection.Close();
            }

            return Found;
        }

        public static bool UpdateTestType(int ID, string NewTitle, string NewDescription , decimal NewFees)
        {
            int EffectedRows = default;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE TestTypes
                           SET TestTypeTitle = @TestTypeTitle,
                           TestTypeDescription = @TestTypeDescription,
                           TestTypeFees = @TestTypeFees
                           WHERE TestTypeID = @TestTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeTitle", NewTitle);
            Command.Parameters.AddWithValue("@TestTypeDescription", NewDescription);
            Command.Parameters.AddWithValue("@TestTypeFees", NewFees);
            Command.Parameters.AddWithValue("@TestTypeID", ID);

            try
            {
                Connection.Open();

                EffectedRows = Command.ExecuteNonQuery();
            }

            catch
            {
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return EffectedRows > 0;
        }
    }
}
