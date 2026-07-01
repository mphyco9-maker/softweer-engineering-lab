using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class Rent_car : Form
    {
        public Rent_car()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //back to user form
            this.Close();
            user form = new user();
            form.Show();
        }

        private void Rent_car_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //selsct car from databse
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            //seslect start date
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            //seslect end date
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // calculate total day
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // enter name
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            // enter phone number
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            // enter email
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            // sataset ammunt to pay
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // rent a car and save data to database
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Back to user form
            this.Close();
            Rent_car form = new Rent_car();
            form.Show();
        }// clear all input fields
    }

    }

