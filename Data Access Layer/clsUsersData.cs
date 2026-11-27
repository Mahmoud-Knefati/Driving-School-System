using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace DataAccessLayer
{
    public class clsUsersData
    {
        public static bool GetUserByUserNameAndPassword(ref int UserID , ref int PersonID , string Username, string Password , ref bool IsActive)
        {
            bool IsFound = default;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * FROM Users WHERE UserName = @UserName AND Password = @Password";

            SqlCommand command = new SqlCommand(query , connection);

            command.Parameters.AddWithValue("@UserName", Username);
            command.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();


                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        IsFound = true;
                        UserID = (int)reader["UserID"];
                        PersonID = (int)reader["PersonID"];
                        IsActive = (bool)reader["IsActive"];
                    }
                }
                else
                {
                    IsFound = false;
                }
            }
            catch
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool GetUserByID(int UserID, ref int PersonID, ref string Username, ref string Password, ref bool IsActive)
        {
            bool IsFound = default; 

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand (query , connection);

            command.Parameters.AddWithValue("@UserID" , UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        IsFound = true;
                        PersonID = (int)reader["PersonID"];
                        Username = (string)reader["UserName"];
                        Password = (string)reader["Password"];
                        IsActive = (bool)reader["IsActive"];

                    }
                }
                else
                {
                    IsFound = false;
                }

                reader.Close();
            
            }
            catch 
            { 
                IsFound = false; 
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dtAllUsers = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT Users.* , FullName = People.FirstName + ' ' + People.SecondName + ' ' + CASE WHEN People.ThirdName is not null THEN People.ThirdName + ' ' ELSE '' END + People.LastName
                             FROM Users INNER JOIN People ON Users.PersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query , connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    dtAllUsers.Load(reader);
                }
                reader.Close();
            }
            catch
            {
                return null;
            }
            finally
            {
                connection.Close();
            }
            return dtAllUsers;
        }

        public static int AddNewUser(int PersonID , string Username , string Password , bool IsActive)
        {
            int UserID = -1; 


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive)
                             VALUES(@PersonID ,@UserName ,@Password ,@IsActive)
                             SELECT SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand (query , connection);

            command.Parameters.AddWithValue("@PersonID" , PersonID);
            command.Parameters.AddWithValue("@UserName" , Username);
            command.Parameters.AddWithValue("@Password" , Password);
            command.Parameters.AddWithValue("@IsActive" , IsActive);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString() , out int ID))
                {
                    UserID = ID;
                }
            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }

            return UserID;
        }

        public static bool Delete(int UserID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Users
                            WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID" , UserID);

            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();

                return result > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        public static bool UpdateUser(int UserID, string UserName, string Password, bool IsActive)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Users
                            SET UserName = @UserName ,
                            Password = @Password , 
                            IsActive = @IsActive
                            WHERE UserID = @UserID"; 

            SqlCommand command = new SqlCommand(query , connection);

            command.Parameters.AddWithValue("@UserName" , UserName);    
            command.Parameters.AddWithValue("@Password" , Password);
            command.Parameters.AddWithValue("@IsActive" , IsActive);
            command.Parameters.AddWithValue("@UserID"   , UserID);

            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();

                return result > 0;
            }
            catch
            {
                return false ;
            }
            finally 
            { 
                connection.Close(); 
            }
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool IsFound = default;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString) ;

            string query = "SELECT FOUND = 1 FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query , connection);

            command.Parameters.AddWithValue("@PersonID" , PersonID); 

            try
            {
                connection.Open();

                IsFound = command.ExecuteScalar() != null; 
            }
            catch
            {
               IsFound = false;
            }

            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool IsUserExist(string UserName)
        {
            bool IsFound = default;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(query , connection);

            command.Parameters.AddWithValue("@UserName" , UserName);

            try
            {
                connection.Open();

                IsFound = command.ExecuteScalar() != null;
            }

            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
    }
}
