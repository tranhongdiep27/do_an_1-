using System.Data.SqlClient;

namespace Do_an_1
{
    internal class DBConnection
    {
        public static string connString =
            @"Data Source=localhost;
                Initial Catalog=CarPredictionDB;
                Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
    }
}
