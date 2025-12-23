using Microsoft.Data.Sqlite;

namespace car_rental_api.DAL
{
    public class Database
    {

        public static string ConnectionString = "Data Source=Data/car.db";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
