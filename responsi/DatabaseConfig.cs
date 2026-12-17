using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace responsi
{
    public static class DatabaseConfig
    {
        private static string _host = "localhost";
        private static string _port = "5433";
        private static string _username = "postgres";
        private static string _password = "rakan";
        private static string _database = "responsi";

        public static string Database { 
            get {
                return $"Host={_host};Port={_port};Username={_username};Password={_password};Database={_database};IncludeErrorDetail=true";
            } 
        }
        public statil bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    // koneksi Berhasil
                    conn.Open();
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // koneksi gagal
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
