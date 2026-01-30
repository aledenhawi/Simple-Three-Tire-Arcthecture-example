using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountriesDataAccessLayer
{
    public class clsCountriesDataAccess
    {


        public static bool GetCountryInfoByID(int CountryID, ref string CountryName)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT * FROM Countries WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(Query, connection);

            bool Isfound = false;
            SqlDataReader reader = null;

            command.Parameters.AddWithValue("@CountryID", CountryID);
            try
            {
                connection.Open();
                reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Isfound = true;
                    CountryName = reader["CountryName"].ToString();  
                }
            }
            catch
            {
                Isfound = false;
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }

            return Isfound;
        }


        public static int AddNewCountry(string CountryName)
        {
            int NewCountryID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"insert into countries
                              values(@CountryName)
                              Select Scope_Identity()";
            SqlCommand command = new SqlCommand(Query, connection);

            object result = null;

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    NewCountryID = InsertedID;
                }

            }
            catch
            {

            }
            finally
            {
                connection?.Close();
            }

            return NewCountryID;
        }

        public static bool UpdateCountry(int CountryID, string CountryName)
        {
            bool IsUpdated = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"UPDATE Countries
                             SET CountryName = @CountryName
                             WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                IsUpdated = (rowsAffected > 0);
            }
            catch
            {

            }
            finally
            {
                connection?.Close();
            }
            return IsUpdated;
        }
        
        public static bool DeleteCountry(int CountryID)
        {
            bool IsDeleted = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"DELETE Countries
                             WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                IsDeleted = (rowsAffected > 0);
            }
            catch
            {
              
            }
            finally
            {
                connection?.Close();
            }
            return IsDeleted;
        }

        public static DataTable GetAllCountries()
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);

            DataTable result = new DataTable();

            string Query = "SELECT * FROM Countries";

            SqlCommand command = new SqlCommand(Query, connection);

            SqlDataReader reader = null;


            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    result.Load(reader);
                }
            }
            catch
            {
                result = null;
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }
            return result;
        }

        public static bool IsCountryExists(int CountryID)
        {
            bool IsExists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Countries WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsExists = reader.HasRows;
            }
            catch
            {
            }
            finally
            {
                connection?.Close();
            }
            return IsExists;
        }

        public static bool FindCountryByName(ref int CountryID ,string CountryName) 
        {
            bool IsExists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT * FROM Countries WHERE CountryName = @CountryName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            SqlDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();
       
                if (reader.Read())
                {
                     CountryID = int.Parse(reader["CountryID"].ToString());
                    IsExists = true;
                }
                
            }
            catch
            {
            }
            finally
            {
                connection?.Close();
                reader?.Close();
            }
            return IsExists;
        }
        public static bool IsCountryExistsByName(string CountryName)
        {
            bool IsExists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Countries WHERE CountryName = @CountryName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            SqlDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();
                IsExists = reader.HasRows;

            }
            catch
            {
               
            }
            finally
            {
                connection?.Close();
                reader?.Close();
            }
            return IsExists;
        }

    }
}
