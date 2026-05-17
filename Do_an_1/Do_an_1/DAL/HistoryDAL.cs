using System.Data;
using System.Data.SqlClient;

namespace Do_an_1.DAL
{
    internal class HistoryDAL
    {
        public DataTable GetPredictionHistory()
        {
            SqlConnection conn = DBConnection.GetConnection();

            string query = @"
                SELECT
                    c.FullName,
                    p.PredictedAmount,
                    p.PredictDate
                FROM PredictionHistory p
                JOIN Customers c
                ON p.CustomerID = c.CustomerID
            ";
            SqlDataAdapter da =
               new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
}
