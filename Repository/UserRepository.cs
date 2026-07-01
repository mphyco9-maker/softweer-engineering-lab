using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Cer_House.Repository
{
    public class UserRepository
    {
       
        private readonly string connectionString = @"Data Source=alihafiz\SQLEXPRESS;
                            Initial Catalog=RentalDB;
                            Integrated Security=True;
                            Persist Security Info=False;
                            Pooling=False;
                            MultipleActiveResultSets=False;
                            Encrypt=False;
                            TrustServerCertificate=True;
                            Application Name=""SQL Server Management Studio"";
                            Connect Timeout=30;";


        //USER MANAGEMENT 
  
        public DataTable GetAllUsers()
        {
            string query = "SELECT * FROM usertab";
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user data: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }

       
        public DataTable GetFilteredUsers()
        {
            string query = "SELECT UserId, UserName, Gender, Email, Phone FROM usertab";
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error filtering user data: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }

 
        public bool AddUser(string name, string gender, string email, string phone)
        {
            string query = "INSERT INTO usertab (UserName, Gender, Email, Phone) VALUES (@Name, @Gender, @Email, @Phone)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while adding new row: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

  
        public bool UpdateUser(int id, string name, string gender, string email, string phone)
        {
            string query = "UPDATE usertab SET UserName = @Name, Gender = @Gender, Email = @Email, Phone = @Phone WHERE UserId = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during update: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public bool DeleteUser(int id)
        {
            string query = "DELETE FROM usertab WHERE UserId = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during delete: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

 
        public DataTable SearchUserById(int id)
        {
            string query = "SELECT UserName, Gender, Email, Phone FROM usertab WHERE UserId = @Id";
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during search: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }



        // RENT MANAGEMENT 
     
        public DataTable GetRentManagementData()
        {
            string query = @"SELECT R.rent_id, U.full_name, V.model, R.rent_start, R.rent_end, R.total_amount
                             FROM Rents R
                             JOIN Users U ON R.user_id = U.user_id
                             JOIN Vehicles V ON R.vehicle_id = V.vehicle_id";
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Rent data: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }


      
        //SALES MANAGEMENT
       
        public DataTable GetSalesManagementData()
        {
            string query = @"SELECT S.sale_id, U.full_name, V.model, S.sale_price, S.sale_date
                             FROM Sales S
                             JOIN Users U ON S.buyer_id = U.user_id
                             JOIN Vehicles V ON S.vehicle_id = V.vehicle_id";
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Sales data: " + ex.Message, "Repository Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }
    }
}