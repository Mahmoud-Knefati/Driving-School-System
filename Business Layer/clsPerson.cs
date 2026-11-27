using System;
using System.Data;
using DataAccessLayer;


namespace BusinessLayer
{
    public class clsPerson
    {
        private enum _enMode {AddNew = 1 , Update = 2};
        private _enMode _Mode; 

        public int PersonID         { set; get; }
        public string NationalNo    { set; get; }
        public string FirstName     { set; get; }
        public string SecondName    { set; get; }
        public string ThirdName     { set; get; }
        public string LastName      { set; get; }

        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }
        }

        public DateTime DateOfBirth { set; get; }
        public byte Gender          { set; get; }   //0 Male 1 Female 
        public string Address       { set; get; }
        public string Phone         { set; get; }
        public string Email         { set; get; }
        public int CountryID        { set; get; }
        public string ImagePath     { set; get; }

       

        public clsCountry CountryInfo;


        private bool _AddNewContact()
        {
            PersonID = clsPeopleData.AddNewPerson(NationalNo , FirstName , SecondName , ThirdName , LastName  ,
                DateOfBirth , Gender , Address , Phone , Email , CountryID , ImagePath);

              return PersonID != -1;
        }


        private bool _UpdateContact()
        {
            return clsPeopleData.UpdatePerson(PersonID , NationalNo , FirstName , SecondName , ThirdName , LastName , 
                DateOfBirth , Gender , Address , Phone , Email , CountryID , ImagePath);
        }


        public static DataTable GetAllPeople()
        {
            return clsPeopleData.GetAllPeople();
        }


        public static bool IsPersonExist(string NationalNo)
        {
            return clsPeopleData.IsPersonExist(NationalNo);
        }


        public static clsPerson Find(int PersonID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                   Address = "" , Phone = "" , Email = "" , ImagePath = "";

            DateTime DateOfBirth = default;
            byte Gender = default;
            int CountryID = default;

            if (clsPeopleData.GetPersonByID(PersonID, ref NationalNo, ref FirstName, ref SecondName
                 , ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))


                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath);

            else
                return null;
        }

        public static clsPerson Find(string NationalNo)
        {
            string  FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                   Address = "", Phone = "", Email = "", ImagePath = "";

            DateTime DateOfBirth = default;
            byte Gender = default;
            int CountryID = default , PersonID = default;

            if (clsPeopleData.GetPersonByNationalNo(ref PersonID, NationalNo, ref FirstName, ref SecondName
                 , ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))


                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath);

            else
                return null;
        }

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = this.SecondName = this.ThirdName = this.LastName = this.Address = this.Phone = this.Email = this.ImagePath = default;
            this.DateOfBirth = default; 
            this.Gender = default;
            this.CountryID = default;
            this._Mode = _enMode.AddNew;
        }

        public static bool DeletePersonByID(int ID)
        {
            return clsPeopleData.DeletePerson(ID);
        }

        private clsPerson(int PersonID , string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.CountryID = CountryID;
            this.ImagePath = ImagePath;
            CountryInfo = clsCountry.Find(CountryID);
            _Mode = _enMode.Update;
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case _enMode.AddNew:

                    if (_AddNewContact())
                    {
                        _Mode = _enMode.Update;
                        return true;
                    }

                    else 
                    { return false; }
                    
                case _enMode.Update:
                    return _UpdateContact();

            }

            return false;
        }


    }
}
