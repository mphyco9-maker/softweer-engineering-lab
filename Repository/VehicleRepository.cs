using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;

namespace Cer_House.Repository
{
    public class VehicleRepository
    {
        private readonly string connectionString = @"Data Source=alihafiz\SQLEXPRESS;
                                                     Initial Catalog=RentalDB;
                                                     Integrated Security=True;
                                                     Persist Security Info=False;
                                                     Pooling=False;
                                                     MultipleActiveResultSets=False;
                                                     Encrypt=False;
                                                     TrustServerCertificate=True;";

      
        public DataTable GetAllVehicles()
        {
            string query = "SELECT VehicleId, Brand, Model, Year, Price, Mileage, Status, CategoryId FROM Vehicles";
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
                    MessageBox.Show("Repository Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt; 
        }

     
        public bool AddVehicle(string brand, string model, int year, decimal price, int mileage, string status)
        {
            string query = "INSERT INTO Vehicles (Brand, Model, Year, Price, Mileage, Status) VALUES (@Brand, @Model, @Year, @Price, @Mileage, @Status)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Brand", brand);
                cmd.Parameters.AddWithValue("@Model", model);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Mileage", mileage);
                cmd.Parameters.AddWithValue("@Status", status);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0; 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Repository Save Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}
