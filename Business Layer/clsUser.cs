using System.Data;
using DataAccessLayer;
using System.Security.Cryptography;
using System.Text;
using System;

namespace BusinessLayer
{
    public class clsUser
    {
        public enum enMode { AddNew, Update };
        private enMode _Mode;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo; 

        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }


        private static string ComputeHash(string Data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] HashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Data));

                return BitConverter.ToString(HashedBytes).Replace("-", "").ToLower();
            }
        }


        private bool _AddNewUser()
        {
            UserID = clsUsersData.AddNewUser(PersonID, UserName, Password, IsActive);

            return UserID != -1;
        }

     

        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(UserID , UserName , Password, IsActive );
        }

        private clsUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = UserName;

            this.Password = Password;
            this.IsActive = IsActive;
            _Mode = enMode.Update;
        }

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = default;
            this.Password = default;
            this.IsActive = true;
            _Mode = enMode.AddNew;
        }



        public static clsUser FindByUsernameAndPassword(string UserName, string Password)
        {
            int UserID = default;
            int PersonID = default;
            bool IsActive = default;


            if (clsUsersData.GetUserByUserNameAndPassword(ref UserID, ref PersonID, UserName, ComputeHash(Password), ref IsActive))
                return new clsUser(UserID, PersonID, UserName, ComputeHash(Password), IsActive);
            else
                return null;
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }

        public static clsUser FindByID(int UserID)
        {
            int PersonID = default;
            string UserName = default;
            string Password = default;
            bool IsActive = default;

            if (clsUsersData.GetUserByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
               
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }

            else return null;
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewUser())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    else
                    {
                        return false;
                    }


                case enMode.Update:
                  return _UpdateUser();
                   
            }
            return false;
        }

     

        public static bool Delete(int UserID)
        {
            return clsUsersData.Delete(UserID);   
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUsersData.IsUserExistForPersonID(PersonID);    
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUsersData.IsUserExist(UserName); 
        }
    }
}
