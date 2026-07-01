using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Cer_House.Repository
{
    public class LoginRepository
    {
       
        private readonly string connectionString = @"Data Source=alihafiz\sqlexpress;
                            Initial Catalog=RentalDB;
                            Integrated Security=True;
                            Persist Security Info=False;
                            Pooling=False;
                            MultipleActiveResultSets=False;
                            Encrypt=False;
                            TrustServerCertificate=True;
                            Application Name=""SQL Server Management Studio"";
                            Connect Timeout=30;";

     
        public string GetUserRole(string email, string password)
        {
            string role = ""; 
            string query = "SELECT email FROM logintab WHERE email=@Email AND password=@Password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                         
                            string dbEmail = reader["email"]?.ToString() ?? "";
                            role = (dbEmail == "admin@gmail.com") ? "Admin" : "User";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database connection error: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return role; 
        }
    }
}