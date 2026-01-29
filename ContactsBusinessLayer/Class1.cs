using System;
using System.Collections.Specialized;
using System.Data;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer
{
    public class clsContacts
    {
        private enum eMode {Update= 0 , AddNew = 1}
        private eMode Mode { get; set; }

        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }


        public static clsContacts Find(int ContactID) 
        {
            string FirstName = string.Empty;
            string LastName = string.Empty;
            string Email = string.Empty;
            string Phone = string.Empty;
            string Address = string.Empty;
            DateTime DateOfBirth = default(DateTime);
            int CountryID = 0;
            string ImagePath = string.Empty;

            if(clsContactsDataAccess.GetContactInfoByID(ContactID, ref FirstName, ref LastName, ref Email, ref Phone, ref Address, ref DateOfBirth, ref CountryID, ref ImagePath))
            {
                return new clsContacts(ContactID, FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewContact() 
        {
            this.ContactID = clsContactsDataAccess.AddNewContact(this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);

            return (this.ContactID != -1);
        }

        private bool _UpdateContact()
        {
            return clsContactsDataAccess.UpdateContact(ContactID,FirstName,LastName,Email,Phone,Address,DateOfBirth,CountryID,ImagePath);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.AddNew:
                    if (_AddNewContact())
                    {
                        Mode = eMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case eMode.Update:
                    return _UpdateContact();
                default:
                    return false;
            }
        }

        private clsContacts(int ContactID ,string FirstName , string LastName , string Email , string Phone, string address , DateTime DateOfBirth , int CountryID , string ImagePath)
        {
            this.ContactID = ContactID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = address;
            this.DateOfBirth = DateOfBirth;
            this.CountryID = CountryID;
            this.ImagePath = ImagePath;

            this.Mode = eMode.Update;
        }
    
        public clsContacts() 
        {
            this.ContactID = -1;
            this.FirstName = default(string);
            this.LastName  = default(string);
            this.Email     = default(string);
            this.Phone     = default(string);
            this.Address   = default(string);
            this.DateOfBirth = default(DateTime);
            this.CountryID = default(int);
            this.ImagePath = default(string);

            this.Mode = eMode.AddNew;
        }

        public static bool DeleteContact(int ContactID) 
        {
        return clsContactsDataAccess.DeleteContact(ContactID);
        }

        public static DataTable GetAllContacts() 
        {
            return clsContactsDataAccess.GetAllContacts();
        }

        public static bool IsContactExists(int ContactID) 
        {
            return clsContactsDataAccess.IsContactExists(ContactID);
        } 
    }
}
