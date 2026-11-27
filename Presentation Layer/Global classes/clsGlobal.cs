using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Win32;

using System.Windows.Forms;
using BusinessLayer;
using System.Security.Cryptography;

namespace PresentationLayer
{
    public class clsGlobal
    {
        private static string keyPath = @"HKEY_CURRENT_USER\DVLD\UserCredentials";

        public static clsUser CurrentUser;

        public static string ComputeHash(string Data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] HashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Data));

                return BitConverter.ToString(HashedBytes).Replace("-", "").ToLower();
            }
        }

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {      
            try
            {
                Registry.SetValue(keyPath, "UserName", Username);
                Registry.SetValue(keyPath, "Password", Password);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredentials(ref string Username, ref string Password)
        {
            try
            {
                Username = Registry.GetValue(keyPath , "UserName" , null) as string;
                Password = Registry.GetValue(keyPath , "Password" , null) as string;
            }

            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

            if(Username == "" || Password == "")
              return false;

              return true;

        }
    }
}
