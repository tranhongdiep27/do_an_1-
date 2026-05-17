using Do_an_1.DTO;
using System.Data.SqlClient;


namespace Do_an_1.DAL
{
    internal class LoginDAL
    {
        public UserDTO Login(UserDTO user)
        {
            SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            string query = @"
                SELECT *
                FROM Users
                WHERE Username=@u
                AND Password=@p
            ";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@p", user.Password);

            SqlDataReader reader = cmd.ExecuteReader();

            UserDTO loginUser = null;

            if (reader.Read())
            {
                loginUser = new UserDTO()
                {
                    Username = reader["Username"].ToString(),
                    Role = reader["Role"].ToString()
                };
            }
            conn.Close();

            return loginUser;
        }
    }
    }
