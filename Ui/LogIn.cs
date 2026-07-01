using Cer_House.Properties;
using Cer_House.Repository; 
using System;
using System.Windows.Forms;

namespace Cer_House
{
    public partial class LogIn : Form
    {
     

        public LogIn()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

          
            LoginRepository loginRepo = new LoginRepository();

         
            string role = loginRepo.GetUserRole(email, password);

       
            if (!string.IsNullOrEmpty(role))
            {
                this.Hide();
                if (role == "Admin")
                {
                    Admin adminForm = new Admin();
                    adminForm.ShowDialog();
                }
                else
                {
                    user userForm = new user();
                    userForm.ShowDialog();
                }
                this.Show();
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // user name input
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // password input
        }
    }
}