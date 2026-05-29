using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    internal class DatabaseConnection
    {
        private string connectionString =
           "Server=AYESHA-RASHID\\SQLEXPRESS;Database=CrimeReportingSystem;Trusted_Connection=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
