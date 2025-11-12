using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationWpf
{
    public static class Connect
    {
        private const string ConnString = "Server=localhost;Database=application;Uid=root;password=;Sslmode=None";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(ConnString);
            conn.Open();
            return conn;
        }
    }
}
