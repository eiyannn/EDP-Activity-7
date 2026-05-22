// DatabaseHelper.cs
// ─────────────────────────────────────────────────────────────
// UPDATE the connection string below with your XAMPP credentials
// ─────────────────────────────────────────────────────────────
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public static class DatabaseHelper
    {
        // ← Edit these values to match your MySQL setup
        private const string ConnectionString =
    "server=localhost;" +
    "port=3306;" +
    "database=LibraryManagementSystem;" +
    "uid=root;" +
    "password=ianian123;";    

        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}