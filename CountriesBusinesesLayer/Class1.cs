using CountriesDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CountriesBusinesesLayer
{
    public class clsCountries
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        private enum eMode { Update = 0, AddNew = 1 }
        private eMode Mode { get; set; }

        public static clsCountries Find(int CountryID)
        {
            string CountryName = string.Empty;
            

            if (clsCountriesDataAccess.GetCountryInfoByID(CountryID, ref CountryName))
            {
                return new clsCountries(CountryID, CountryName);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewCountry()
        {
            this.CountryID = clsCountriesDataAccess.AddNewCountry(this.CountryName);

            return (this.CountryID != -1);
        }

        private bool _UpdateCountry()
        {
            return clsCountriesDataAccess.UpdateCountry(CountryID,CountryName);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.AddNew:
                    if (_AddNewCountry())
                    {
                        Mode = eMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case eMode.Update:
                    return _UpdateCountry();
                default:
                    return false;
            }
        }

        private clsCountries(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
            this.Mode = eMode.Update;
        }

        public clsCountries()
        {
            this.CountryID  = -1;
            this.CountryName = CountryName;
            this.Mode = eMode.AddNew;
        }


        public static bool DeleteCountry(int ContactID)
        {
            return clsCountriesDataAccess.DeleteCountry(ContactID);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountriesDataAccess.GetAllCountries();
        }

        public static bool IsCountryExists(int ContactID)
        {
            return clsCountriesDataAccess.IsCountryExists(ContactID);
        }

        public static clsCountries FindCountryByName(string CountryName)
        {
            int ID = -1;
            if (clsCountriesDataAccess.FindCountryByName(ref ID, CountryName))
                return new clsCountries(ID, CountryName);
            else
                return null;
        }

        public static bool IsCountryExist(string CountryName) 
        {
            return clsCountriesDataAccess.IsCountryExistsByName(CountryName);
        }
    }
}
