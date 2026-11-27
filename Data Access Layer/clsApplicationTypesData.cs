using System.Data;
using System.Data.SqlClient;


namespace DataAccessLayer
{
    public class clsApplicationTypesDataAccess
    {
        public static DataTable GetAllApplicationsTypes()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = "SELECT * FROM ApplicationTypes"; 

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

        public static bool Find(int ID , ref string Title , ref decimal Fees)
        {
            bool Found = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT * 
                            FROM ApplicationTypes
                            WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ID);


            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                       
                        Title = (string)reader["ApplicationTypeTitle"];
                        Fees  = (decimal)reader["ApplicationFees"];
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

        public static bool UpdateApplicationType(int ID , string NewTitle , decimal NewFees)
        {
            int EffectedRows = default;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE ApplicationTypes
                           SET ApplicationTypeTitle = @ApplicationTypeTitle,
                           ApplicationFees = @ApplicationFees
                           WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeTitle" , NewTitle); 
            Command.Parameters.AddWithValue("@ApplicationFees" , NewFees); 
            Command.Parameters.AddWithValue("@ApplicationTypeID" , ID);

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
