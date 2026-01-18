using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace class_management_system
{
    internal class Database
    {
        string _connection = "server=localhost;database=ClassroomManagement;uid=root;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connection);
        } 
    }
}
