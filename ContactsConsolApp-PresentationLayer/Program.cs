using System;
using System.Data;
using ContactsBusinessLayer;
using CountriesBusinesesLayer;

namespace ContactsConsolApp_PresentationLayer
{
    internal class Program
    { 
        static void testFindContact(int ID)
        {
            clsContacts clsContacts = clsContacts.Find(ID);

            if (clsContacts != null)
            {
                Console.WriteLine(clsContacts.ContactID);
                Console.WriteLine(clsContacts.FirstName);
                Console.WriteLine(clsContacts.LastName);
                Console.WriteLine(clsContacts.Email);
                Console.WriteLine(clsContacts.Phone);
                Console.WriteLine(clsContacts.Address);
                Console.WriteLine(clsContacts.DateOfBirth);
                Console.WriteLine(clsContacts.CountryID);
                Console.WriteLine(clsContacts.ImagePath);

            }
            else 
            {
                Console.WriteLine($"Contact [{ID}] did not found!");
            }
        }

        static void testFindCountry(int ID)
        {
            clsCountries Country = clsCountries.Find(ID);

            if (Country != null)
            {
                Console.WriteLine(Country.CountryID);
                Console.WriteLine(Country.CountryName);
            }
            else
            {
                Console.WriteLine($"Country [{ID}] did not found!");
            }
        }

        static void testAddContact()
        {
            clsContacts newContact = new clsContacts();

            newContact.FirstName = "John";
            newContact.LastName = "Doe";
            newContact.Email = "alsdjdsl@gmail.com";
            newContact.Phone = "1234567890";
            newContact.Address = "123 Main St, Anytown, USA";
            newContact.DateOfBirth = new DateTime(1990, 1, 1);
            newContact.CountryID = 1;
            newContact.ImagePath = "path/to/image.jpg";

            if (newContact.Save()) 
            {
                Console.WriteLine($"Contact added Successfully (-: with ID = {newContact.ContactID}");
            }

        }

        static void testAddCountry()
        {
            clsCountries NewCountry = new clsCountries();

           NewCountry.CountryName = "Syria";

            if (NewCountry.Save())
            {
                Console.WriteLine($"Country added Successfully (-: with ID = {NewCountry.CountryID}");
            }

        }

        static void testDeleteContact(int ID) 
        {
            
                if (clsContacts.DeleteContact(ID)) 
                {
                    Console.WriteLine("Contact deleted Successfully (-:");
                }
            else 
            {
                Console.WriteLine("Contact deletion failed (-:");
            }
        }


        static void testDeleteCoutnry(int ID)
        {

            if (clsCountries.DeleteCountry(ID))
            {
                Console.WriteLine("Country deleted Successfully (-:");
            }
            else
            {
                Console.WriteLine("Country deletion failed (-:");
            }
        }

        static void testUpdateContact(int ID) 
        {
        clsContacts existingContact = clsContacts.Find(ID);
            if (existingContact != null) 
            {
                existingContact.FirstName = "Fatima";
                existingContact.LastName = "Bhaa";
                existingContact.Email = "Fatimabhaa@gmail.com";
                existingContact.Phone = "09245783853";
                existingContact.Address = "123 Main St, Al Qastal, Syria";
                existingContact.DateOfBirth = new DateTime(2004, 4, 1);
                existingContact.CountryID = 1;
                existingContact.ImagePath = "path/to/image.jpg";

                if (existingContact.Save()) 
                {
                    Console.WriteLine("Contact updated Successfully (-:");
                }
            }

        }

        static void testUpdateCountry(int ID)
        {
            clsCountries existingCountry= clsCountries.Find(ID);
            if (existingCountry != null)
            {

                existingCountry.CountryName = "Syria";
                if (existingCountry.Save())
                {
                    Console.WriteLine("Country Updated Successfully (-:");
                }
                else 
                {
                    Console.WriteLine("Country Did not Updated");
                }
            }

        }

        static void ContactsList() 
        {
            DataTable contactsTable = clsContacts.GetAllContacts();
            foreach (DataRow row in contactsTable.Rows) 
            {
                Console.WriteLine($"ID: {row["ContactID"]}, Name: {row["FirstName"]} {row["LastName"]}, Email: {row["Email"]}");
            }
        }

        static void CountriesList()
        {
            DataTable countriesTable = clsCountries.GetAllCountries();
            foreach (DataRow row in countriesTable.Rows)
            {
                Console.WriteLine($"ID: {row["CountryID"]}, Name: {row["CountryName"]}");
            }
        }

        static void testIsContactFound(int ID) 
        {
            bool isFound = clsContacts.IsContactExists(ID);
            
            if (isFound) 
                Console.WriteLine($"Contact with ID {ID} exists.");
            else 
                Console.WriteLine($"Contact with ID {ID} does not exist.");
        }

        static void testIsCountryFound(int ID)
        {
            bool isFound = clsCountries.IsCountryExists(ID);

            if (isFound)
                Console.WriteLine($"Country with ID {ID} exists.");
            else
                Console.WriteLine($"Country with ID {ID} does not exist.");
        }

        static void testFindCountryByName(string CountryName)
        {
            clsCountries Country = clsCountries.FindCountryByName(CountryName);

            if (Country != null)
            {
                Console.WriteLine(Country.CountryID);
                Console.WriteLine(Country.CountryName);
            }
            else 
            {
                Console.WriteLine($"There is no country with name = {CountryName}");
            }
        }

        static void testIsCountryExistsByName(string CountryName) 
        {
            if (clsCountries.IsCountryExist(CountryName))
                Console.WriteLine("Yes , Country Exists");
            else
                Console.WriteLine("No , Country is NOT Exists");
        }

        static void Main(string[] args)
        {
            //testFindContact(5);
            //testAddContact();
            //testUpdateContact(6);
            //testDeleteContact(7);
            //testIsContactFound(3);
            //******************************
            //testAddCountry();
            //testDeleteCoutnry(7);
            //testUpdateCountry(6);
            //testFindCountry(6);
            //CountriesList();
            //testIsCountryFound(1);
            //testIsCountryExistsByName("Syria");
           
        }
    } 
    
}
