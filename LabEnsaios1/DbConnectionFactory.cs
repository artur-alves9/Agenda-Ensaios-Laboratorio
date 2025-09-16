using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabEnsaios1
{
    internal class DbConnectionFactory
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=zelda291;Database=postgres";
        public static IDbConnection GetOpenConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
