using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace TRANSITCORE.DAL
{
    public class ConexionDB
    {
        private readonly string connectionString;

        public ConexionDB()
        {
            connectionString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
