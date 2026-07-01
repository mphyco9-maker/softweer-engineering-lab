using Cer_House.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class Vehicle : Form
    {
        string connectionString = @"Data Source=alihafiz\SQLEXPRESS;
                            Initial Catalog=RentalDB;
                            Integrated Security=True;
                            Persist Security Info=False;
                            Pooling=False;
                            MultipleActiveResultSets=False;
                            Encrypt=False;
                            TrustServerCertificate=True;
                            Application Name=""SQL Server Management Studio"";
                            Connect Timeout=30;";


        public Vehicle()
        {
            InitializeComponent();
            LoadVehicleData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
            if (e.RowIndex >= 0)
            {
              
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

             
                
                txtVehicleId.Text = row.Cells[0].Value?.ToString(); 
                txtBrand.Text = row.Cells[1].Value?.ToString(); 
                txtModel.Text = row.Cells[2].Value?.ToString(); 
                txtYear.Text = row.Cells[3].Value?.ToString(); 
                txtPrice.Text = row.Cells[4].Value?.ToString();
                txtMileage.Text = row.Cells[5].Value?.ToString(); 

               
                if (cmbStatus != null && row.Cells[6].Value != null)
                {
                    cmbStatus.SelectedItem = row.Cells[6].Value?.ToString(); 
                }
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Close();
            LogIn form = new LogIn();
            form.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void Vehicle_Load(object sender, EventArgs e)
        {
            
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Sedan");
            cmbCategory.Items.Add("SUV");
            cmbCategory.Items.Add("Microbus");
            cmbCategory.Items.Add("Truck");
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;

          
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Rented");
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            LoadVehicleData();



        }

        private void btnVehicleManagement_Click_Click(object sender, EventArgs e)
        {
            Vehicle obj = new Vehicle();
            obj.Show();
            this.Hide();

        }
        private void LoadVehicleData()
        {
            string query = "SELECT VehicleId, Brand, Model, Year, Price, Mileage, Status, CategoryId FROM Vehicles";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading vehicle data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }





        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
            LogIn form = new LogIn();
            form.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBrand.Text) || string.IsNullOrEmpty(txtModel.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please fill Brand, Model, and Price fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO Vehicles (Brand, Model, Year, Price, Mileage, Status) VALUES (@Brand, @Model, @Year, @Price, @Mileage, @Status)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Brand", txtBrand.Text.Trim());
                cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@Year", string.IsNullOrEmpty(txtYear.Text) ? 0 : Convert.ToInt32(txtYear.Text.Trim()));
                cmd.Parameters.AddWithValue("@Price", string.IsNullOrEmpty(txtPrice.Text) ? 0X00 : Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@Mileage", string.IsNullOrEmpty(txtMileage.Text) ? 0 : Convert.ToInt32(txtMileage.Text.Trim()));
                cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Available");

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Vehicle Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVehicleData(); 
                        buttonadd_Click(sender, e); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonadd_Click(object sender, EventArgs e)
        {
            txtVehicleId.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            txtMileage.Clear();
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;

            txtBrand.Focus();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtVehicleId.Text))
            {
                MessageBox.Show("Please enter a Vehicle ID to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string query = "SELECT Brand, Model, Year, Price, Mileage, Status FROM Vehicles WHERE VehicleId = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtVehicleId.Text.Trim());

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtBrand.Text = reader["Brand"].ToString();
                        txtModel.Text = reader["Model"].ToString();
                        txtYear.Text = reader["Year"].ToString();
                        txtPrice.Text = reader["Price"].ToString();
                        txtMileage.Text = reader["Mileage"].ToString();
                        cmbStatus.SelectedItem = reader["Status"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No vehicle found with this ID!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtVehicleId.Text))
            {
                MessageBox.Show("Please select or search a vehicle first to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE Vehicles SET Brand=@Brand, Model=@Model, Year=@Year, Price=@Price, Mileage=@Mileage, Status=@Status, Updated_at=GETDATE() WHERE VehicleId=@Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtVehicleId.Text.Trim());
                cmd.Parameters.AddWithValue("@Brand", txtBrand.Text.Trim());
                cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(txtYear.Text.Trim()));
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@Mileage", Convert.ToInt32(txtMileage.Text.Trim()));
                cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Available");

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Vehicle Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVehicleData();
                        txtVehicleId.Clear();
                        txtBrand.Clear();
                        txtModel.Clear();
                        txtYear.Clear();
                        txtPrice.Clear();
                        txtMileage.Clear();
                        if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
                        if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during update: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtVehicleId.Text))
            {
                MessageBox.Show("Please enter or select a Vehicle ID to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this vehicle permanently?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                string query = "DELETE FROM Vehicles WHERE VehicleId = @Id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtVehicleId.Text.Trim());

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Vehicle Deleted Successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadVehicleData();
                            buttonadd_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Vehicle ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error during delete: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
