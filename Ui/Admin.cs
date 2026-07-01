using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Cer_House.Repository; 

namespace Cer_House.Properties
{
    public partial class Admin : Form
    {

        private readonly UserRepository _userRepo = new UserRepository();

        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }


        private void LoadUserData()
        {
            dataGridView1.DataSource = _userRepo.GetAllUsers();
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _userRepo.GetFilteredUsers();
        }

        // Rent Management
        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _userRepo.GetRentManagementData();
        }

        // Sales Management 
        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _userRepo.GetSalesManagementData();
        }


        private void buttonadd_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text.Trim();
            string gender = cmbGender.SelectedItem?.ToString() ?? "";
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill in the User Name and Email fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            bool success = _userRepo.AddUser(name, gender, email, phone);

            if (success)
            {
                MessageBox.Show("New User Row Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserData();
                ResetFields();
                txtUserName.Focus();
            }
        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserId.Text))
            {
                MessageBox.Show("Please enter or select a User ID to update.");
                return;
            }

            if (string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(txtEmail.Text))
            {
                MessageBox.Show("User Name and Email cannot be empty!");
                return;
            }

            int id = Convert.ToInt32(txtUserId.Text.Trim());
            string name = txtUserName.Text.Trim();
            string gender = cmbGender.SelectedItem?.ToString() ?? "";
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();


            if (_userRepo.UpdateUser(id, name, gender, email, phone))
            {
                MessageBox.Show("User Updated Successfully!");
                ResetFields();
                LoadUserData();
            }
        }


        private void btndelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserId.Text))
            {
                MessageBox.Show("Please enter or select a User ID to delete.");
                return;
            }

            DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this user permanently?",
                                                         "Confirm Delete",
                                                         MessageBoxButtons.YesNo,
                                                         MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                int id = Convert.ToInt32(txtUserId.Text.Trim());


                if (_userRepo.DeleteUser(id))
                {
                    MessageBox.Show("User Deleted Successfully!");
                    ResetFields();
                    LoadUserData();
                }
            }
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserId.Text))
            {
                MessageBox.Show("Please enter a User ID to search.");
                return;
            }

            int id = Convert.ToInt32(txtUserId.Text.Trim());
            DataTable result = _userRepo.SearchUserById(id);

            if (result.Rows.Count > 0)
            {
                txtUserName.Text = result.Rows[0]["UserName"].ToString();
                cmbGender.SelectedItem = result.Rows[0]["Gender"].ToString();
                txtEmail.Text = result.Rows[0]["Email"].ToString();
                txtPhone.Text = result.Rows[0]["Phone"].ToString();
            }
            else
            {
                MessageBox.Show("User not found with this ID!");
                ResetFields();
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtUserId.Text = row.Cells[0].Value?.ToString();
                txtUserName.Text = row.Cells[1].Value?.ToString();
                cmbGender.SelectedItem = row.Cells[2].Value?.ToString();
                txtEmail.Text = row.Cells[3].Value?.ToString();
                txtPhone.Text = row.Cells[4].Value?.ToString();
            }
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            txtUserId.Clear();
            txtUserName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Vehicle obj = new Vehicle();
            obj.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Close();
            LogIn form = new LogIn();
            form.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
            LogIn form = new LogIn();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }

        private void button4_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void buttonSave_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void btnsave_Click(object sender, EventArgs e) { }

        private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}