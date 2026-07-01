using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class Sell_car : Form
    {
        string connectionString = @"Data Source=SAFKAT-LAPTOP\SQLEXPRESS;
                                Initial Catalog=CarHouseDB;
                                Integrated Security=True;
                                Connect Timeout=30;";

        private int currentBuyerId = 1; // Set current buyer/user ID at class level

        public Sell_car()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Back to user form
            this.Close();
            user form = new user();
            form.Show();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // Clear all TextBoxes
            textBox1.Text = ""; // year
            textBox2.Text = ""; // price
            textBox3.Text = ""; // mileage
            textBox4.Text = ""; // phone
            textBox5.Text = ""; // car model
            textBox6.Text = ""; // car brand
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Insert sale record into Sales table
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = @"INSERT INTO Sales (buyer_id, vehicle_id, sale_price, phone, sale_date)SELECT @buyerId,v.ID,@price,@phone,GETDATE() FROM Vehicles v WHERE v.model = @model AND v.brand = @brand AND v.year = @year";

                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@buyerId", currentBuyerId);
                    cmd.Parameters.AddWithValue("@model", textBox5.Text);
                    cmd.Parameters.AddWithValue("@brand", textBox6.Text);
                    cmd.Parameters.AddWithValue("@year", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@price", decimal.Parse(textBox2.Text));
                    cmd.Parameters.AddWithValue("@phone", textBox4.Text);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Car added to Sales successfully!");
                    else
                        MessageBox.Show("Error adding car to Sales.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for Year and Price.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Optional TextChanged handlers
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }

        private void Sell_car_Load(object sender, EventArgs e)
        {

        }
    }

}
