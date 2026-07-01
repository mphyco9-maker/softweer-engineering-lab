using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class user : Form
    {
        public user()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Sell_car form = new Sell_car();
            form.Show();// sell a vehicle
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //back to login form
            this.Close();

            LogIn form = new LogIn();
            form.Show();
        }

        private void user_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            this.Hide();
            Rent_car form = new Rent_car();
            form.Show();
        }// rent a vehicle
        

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Buy_car form = new Buy_car();
            form.Show();//buy a car
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // Back to user form
            this.Hide();
            LogIn form = new LogIn();
            form.Show();
        //log out
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //User name
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //Search By Model
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            // buy viecle
        }
    }
}
