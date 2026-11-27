using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsPeopleData
    {
        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select PersonID , NationalNo , FirstName , SecondName , ThirdName , LastName ,
                            Gender = case WHEN Gender = 0 then 'Male' ELSE 'Female' END ,
                            DateOfBirth , CountryName As Nationality , Phone , Email 
                            from People INNER JOIN Countries ON People.CountryID = Countries.CountryID"; 

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
               
                if(reader.HasRows) 
                dt.Load(reader);

                connection.Close();
                reader.Close();

            }

            catch
            {

            }

            finally
            {
                connection.Close();
            }
            return dt;
        }


        public static bool IsPersonExist(string NationalNo)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT Exist = 1
                            WHERE exists(
                            SELECT NationalNO 
                            FROM People
                            WHERE NationalNo = @NationalNo
                            )";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                connection.Close() ;

                return result != null;
            }

            catch 
            {
                return false;
            }

        }


        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO People (NationalNo ,FirstName , SecondName ,ThirdName , LastName , 
                           DateOfBirth , Gender , Address , Phone , Email , CountryID , ImagePath)
                           VALUES
                           (@NationalNo ,@FirstName , @SecondName ,@ThirdName , @LastName , 
                           @DateOfBirth , @Gender , @Address , @Phone , @Email , @CountryID , @ImagePath)
                           SELECT SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);


            if (NationalNo != "")
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            else
            command.Parameters.AddWithValue("@NationalNo", System.DBNull.Value);


            if (FirstName != "")
            command.Parameters.AddWithValue("@FirstName", FirstName);
            else
            command.Parameters.AddWithValue("@FirstName", System.DBNull.Value);


            if (SecondName != "")
            command.Parameters.AddWithValue("@SecondName", SecondName);
            else
            command.Parameters.AddWithValue("@SecondName", System.DBNull.Value);
                   

            if (ThirdName != "")
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);


            if (LastName != "")
            command.Parameters.AddWithValue("@LastName", LastName);
            else
            command.Parameters.AddWithValue("@LastName", System.DBNull.Value);

          
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);


            command.Parameters.AddWithValue("@Gender" , Gender);


            if (Address != "")
            command.Parameters.AddWithValue("@Address", Address);
            else
            command.Parameters.AddWithValue("@Address", System.DBNull.Value);


            if (Phone != "")
            command.Parameters.AddWithValue("@Phone", Phone);
            else
            command.Parameters.AddWithValue("@Phone", System.DBNull.Value);


            if (Email != "")
            command.Parameters.AddWithValue("@Email", Email);
            else
            command.Parameters.AddWithValue("@Email", System.DBNull.Value);


            command.Parameters.AddWithValue("@CountryID", CountryID);


            if(ImagePath != "")
            command.Parameters.AddWithValue("@ImagePath" , ImagePath);
            else 
            command.Parameters.AddWithValue("@ImagePath" , System.DBNull.Value);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    if (int.TryParse(result.ToString(), out int InsertedID))
                    {
                        ContactID = InsertedID;
                    }
                }
            }

            catch 
            { 

            }

            finally
            {
                connection.Close();
            }
            return ContactID;
        }


        public static bool GetPersonByID(int PersonID , ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref byte Gender, ref string Address, ref string Phone, ref string Email,ref int CountryID,ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * 
                            FROM People
                            WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID" , PersonID);

            try
            {
              connection.Open();

               SqlDataReader reader = command.ExecuteReader();

               if(reader.Read())
               {
                    IsFound = true;
                    NationalNo = (string)reader["NationalNo"];
                    FirstName  = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];

                    if (reader["ThirdName"] != System.DBNull.Value)
                    ThirdName  = (string)reader["ThirdName"];

                    LastName   = (string)reader["LastName"];
                    Address    = (string)reader["Address"];
                    Phone      = (string)reader["Phone"];

                    if (reader["Email"] != System.DBNull.Value)
                    Email      = (string)reader["Email"];

                    if(reader["ImagePath"] != System.DBNull.Value) 
                    ImagePath  = (string)reader["ImagePath"];



                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender      =     (byte)reader["Gender"];
                    CountryID   =      (int)reader["CountryID"];               
               }

               reader.Close();
               connection.Close();
            }
            catch
            {

            }

            return IsFound;

        }

        public static bool GetPersonByNationalNo(ref int PersonID, string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref byte Gender, ref string Address, ref string Phone, ref string Email, ref int CountryID, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * 
                            FROM People
                            WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];

                    if (reader["ThirdName"] != System.DBNull.Value)
                        ThirdName = (string)reader["ThirdName"];

                     LastName = (string)reader["LastName"];
                     Address = (string)reader["Address"];
                     Phone = (string)reader["Phone"];

                    if (reader["Email"] != System.DBNull.Value)
                        Email = (string)reader["Email"];

                    if (reader["ImagePath"] != System.DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];



                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = (byte)reader["Gender"];
                    CountryID = (int)reader["CountryID"];
                }

                reader.Close();
                connection.Close();
            }
            catch
            {

            }

            return IsFound;

        }


        public static bool UpdatePerson(int PersonID , string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE People
                              SET NationalNo  =  @NationalNo
                              ,FirstName   =  @FirstName
                              ,SecondName  =  @SecondName
                              ,ThirdName   =  @ThirdName
                              ,LastName    =  @LastName
                              ,DateOfBirth =  @DateOfBirth
                              ,Gender      =  @Gender
                              ,Address     =  @Address
                              ,Phone       =  @Phone
                              ,Email       =  @Email
                              ,CountryID   =  @CountryID
                              ,ImagePath   =  @ImagePath
                               WHERE PersonID    =  @PersonID";


                 SqlCommand command = new SqlCommand(query, connection);

        
                command.Parameters.AddWithValue("@NationalNo", NationalNo);
        
                command.Parameters.AddWithValue("@FirstName", FirstName);
        
                command.Parameters.AddWithValue("@SecondName", SecondName);          

                if (ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
                else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);


                command.Parameters.AddWithValue("@LastName", LastName);
        
                command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);

                command.Parameters.AddWithValue("@Gender", Gender);

                command.Parameters.AddWithValue("@Address", Address);
               
                command.Parameters.AddWithValue("@Phone", Phone);


                if (Email != "")
                command.Parameters.AddWithValue("@Email", Email);
                else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);


                command.Parameters.AddWithValue("@CountryID", CountryID);


                if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
                else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

                command.Parameters.AddWithValue("@PersonID", PersonID); 


            try
            {
                connection.Open();
                AffectedRows = command.ExecuteNonQuery();
                connection.Close();        
            }

            catch
            {

            }

            return AffectedRows > 0; 
        }

        public static bool DeletePerson(int PersonID)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM People
                            WHERE PersonID = @PersonID";

          
            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                AffectedRows = command.ExecuteNonQuery();             
            }

            catch
            {
                return false;
            }

            finally
            {
                connection.Close();
            }

            return AffectedRows > 0; 
        }
    }
}