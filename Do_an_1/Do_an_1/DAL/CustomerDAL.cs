using Do_an_1.DTO;
using System.Data;
using System.Data.SqlClient;

namespace Do_an_1.DAL
{
    internal class CustomerDAL
    {
        public DataTable GetAllCustomers()
        {
            SqlConnection conn = DBConnection.GetConnection();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Customers",
                conn
            );

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public void AddCustomer(CustomerDTO customer)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = @"INSERT INTO Customers
                        (FullName, Phone, Age, Salary, NetWorth)
                        VALUES (@name,@phone,@age,@salary,@networth)";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", customer.FullName);
            cmd.Parameters.AddWithValue("@phone", customer.Phone);
            cmd.Parameters.AddWithValue("@age", customer.Age);
            cmd.Parameters.AddWithValue("@salary", customer.Salary);
            cmd.Parameters.AddWithValue("@networth", customer.NetWorth);

            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void UpdateCustomer(CustomerDTO customer)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = @"
                        UPDATE Customers
                        SET
                            FullName = @name,
                            Phone = @phone,
                            Age = @age,
                            Salary = @salary,
                            NetWorth = @networth
                        WHERE CustomerID = @id
                    ";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", customer.FullName);
            cmd.Parameters.AddWithValue("@phone", customer.Phone);
            cmd.Parameters.AddWithValue("@age", customer.Age);
            cmd.Parameters.AddWithValue("@salary", customer.Salary);
            cmd.Parameters.AddWithValue("@networth", customer.NetWorth);
            cmd.Parameters.AddWithValue("@id", customer.CustomerID);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void DeleteCustomer(int id)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query =
                "DELETE FROM Customers WHERE CustomerID = @id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public bool CheckPhoneExists(string phone)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = "SELECT COUNT(*) FROM Customers WHERE Phone = @phone";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@phone", phone);

            int count = (int)cmd.ExecuteScalar();

            conn.Close();

            return count > 0;
        }
        public bool CheckPhoneExistsForUpdate(string phone, int customerId)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = @"
                    SELECT COUNT(*) 
                    FROM Customers 
                    WHERE Phone = @phone 
                    AND CustomerID != @id
                ";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@id", customerId);

            int count = (int)cmd.ExecuteScalar();

            conn.Close();

            return count > 0;
        }
    }
}
