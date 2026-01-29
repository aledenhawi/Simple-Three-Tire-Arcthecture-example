using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Policy;

namespace ContactsDataAccessLayer
{

   
    public class clsContactsDataAccess
    {
        public static bool GetContactInfoByID(int ContactID, ref string FirstName, ref string LastName, ref string Email,
            ref string Phone, ref string Address, ref DateTime DateOfBirth, ref int CountryID,ref string ImagePath) 
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT * FROM Contacts WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(Query, connection);

            bool Isfound = false;
            SqlDataReader reader = null;

            command.Parameters.AddWithValue("@ContactID", ContactID);
            try 
            {
                connection.Open();
                reader = command.ExecuteReader();
                if(reader.Read()) 
                { 
                    Isfound = true;
                    FirstName = reader["FirstName"].ToString();
                    LastName = reader["LastName"].ToString();
                    Email = reader["Email"].ToString();
                    Phone = reader["Phone"].ToString();
                    Address = reader["Address"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    CountryID = Convert.ToInt32(reader["CountryID"]);

                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = reader["ImagePath"].ToString();
                    else
                        ImagePath = "";
                }
            }
            catch 
            { 
                Isfound =  false;
            }
            finally 
            {
                reader?.Close();
                connection?.Close();
            }
            
            return Isfound;
        }


        public static int AddNewContact(string FirstName,string LastName ,
            string Email , string Phone , string Address , DateTime DateOfBirth ,int CountryID,string ImagePath)
        {
            int NewContactID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"insert into Contacts
                              values(@FirstName ,@LastName ,@Email ,@Phone,@Address,@DateOfBirth,@CountryID,@ImagePath)
                              Select Scope_Identity()";
            SqlCommand command = new SqlCommand(Query, connection);

            object result = null;

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            if(ImagePath == "")
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            try
            {
                connection.Open();
                result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(),out int InsertedID))
                {
                    NewContactID = InsertedID;
                }

            }
            catch
            {
              
            }
            finally
            {
                connection?.Close();
            }

            return NewContactID;
        }

        public static bool UpdateContact(int ContactID, string FirstName, string LastName,
            string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            bool IsUpdated = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"UPDATE Contacts
                             SET FirstName = @FirstName,
                                 LastName = @LastName,
                                 Email = @Email,
                                 Phone = @Phone,
                                 Address = @Address,
                                 DateOfBirth = @DateOfBirth,
                                 CountryID = @CountryID,
                                 ImagePath = @ImagePath
                             WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            if (ImagePath == "")
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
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

        public static bool DeleteContact(int ContactID)
        {
            bool IsDeleted = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = @"DELETE Contacts
                             WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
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

        public static DataTable GetAllContacts() 
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            
            DataTable result = new DataTable();
            
            string Query = "SELECT * FROM Contacts";
            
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

        public static bool IsContactExists(int ContactID) {  
            bool IsExists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetteings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Contacts WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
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
    }
}
