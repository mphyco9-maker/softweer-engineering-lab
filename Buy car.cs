using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class Buy_car : Form
    {
        public Buy_car()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Buy_car_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            LogIn form = new LogIn();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Buy_car form = new Buy_car();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            this.Close();
            Payment form = new Payment();
            form.Show();
        
    }
    }
}
