using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PresentationLayer
{
    public class clsValidation
    {
        public static bool ValidateEmail(string EmailAddress)
        {
            string Pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            return Regex.IsMatch(EmailAddress, Pattern);
        }

        public static bool ValidateInteger(string Number)
        {
            string Pattern = @"^[0-9]+$";

            return Regex.IsMatch(Number, Pattern);
        }

        public static bool ValidateFloat(string Number)
        {
            string Pattern = @"^[0-9]+(?:\.[0-9]*)?$";

            return Regex.IsMatch(Number, Pattern);
        }

        public static bool IsNumber(string Number)
        {
            return (ValidateInteger(Number) || ValidateFloat(Number));
        }

        public static bool IsName(string Name)
        {
            string Pattern = @"^[A-Z][a-z]*$";

            return Regex.IsMatch(Name, Pattern);
        }
    }
}
