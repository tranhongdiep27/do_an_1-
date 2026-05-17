using System.Data;
using System.Data.SqlClient;

namespace Do_an_1.DAL
{
    internal class PredictionDAL
    {
        public DataTable GetCustomers()
        {
            SqlConnection conn = DBConnection.GetConnection();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT CustomerID, FullName FROM Customers",
                conn
            );

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public DataTable GetCustomerInfo(int customerId)
        {
            SqlConnection conn = DBConnection.GetConnection();

            string query = @"
                SELECT 
                    CustomerID,
                    FullName,
                    Phone,
                    Age,
                    Salary,
                    NetWorth
                FROM Customers
                WHERE CustomerID = @id
            ";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", customerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public DataTable GetCustomerPredictionData(int customerId)
        {
            SqlConnection conn = DBConnection.GetConnection();

            string query = @"
                SELECT Age, Salary, NetWorth
                FROM Customers
                WHERE CustomerID = @id
            ";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", customerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public void SavePredictionHistory(
            int customerId,
            float amount
        )
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = @"
                INSERT INTO PredictionHistory
                (CustomerID, PredictedAmount)
                VALUES (@customerId,@amount)
            ";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@customerId", customerId);
            cmd.Parameters.AddWithValue("@amount", amount);

            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
