using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataAccessLayer
{
    static class clsDataAccessSetteings
    {
         internal static string ConnectionString = "Server=.;Database=ContactsDB;User Id=sa; Password=123456;";
    }
    class clsClass2
    {
        static void Nothing()
        {
       clsDataAccessSetteings.ConnectionString.ToString();
        } 
    }
}
