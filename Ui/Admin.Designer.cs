namespace Cer_House.Properties
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            button2 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            textBox2 = new TextBox();
            button7 = new Button();
            button8 = new Button();
            label5 = new Label();
            label6 = new Label();
            btnsearch = new Button();
            btnupdate = new Button();
            btndelete = new Button();
            btnlogout = new Button();
            btnsave = new Button();
            button1 = new Button();
            txtUserId = new TextBox();
            txtUserName = new TextBox();
            txtEmail = new TextBox();
            label2 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            cmbGender = new ComboBox();
            label10 = new Label();
            txtPhone = new TextBox();
            buttonadd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.Gainsboro;
            button2.Location = new Point(46, 157);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(180, 64);
            button2.TabIndex = 1;
            button2.Text = "Vechile Management";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(88, 17);
            label1.TabIndex = 19;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(0, 0);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(88, 23);
            textBox1.TabIndex = 23;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(234, 455);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(920, 255);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label4
            // 
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(88, 17);
            label4.TabIndex = 18;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(0, 0);
            textBox2.Margin = new Padding(3, 2, 3, 2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(88, 23);
            textBox2.TabIndex = 22;
            // 
            // button7
            // 
            button7.BackColor = Color.DarkSlateGray;
            button7.ForeColor = SystemColors.ButtonFace;
            button7.Location = new Point(46, 259);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(180, 64);
            button7.TabIndex = 13;
            button7.Text = "Rent Management";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Gold;
            button8.Location = new Point(46, 350);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(180, 64);
            button8.TabIndex = 14;
            button8.Text = "Seles (Buy & Sell)";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(0, 3);
            label5.Name = "label5";
            label5.Size = new Size(88, 17);
            label5.TabIndex = 0;
            label5.Text = "Back";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(492, 9);
            label6.Name = "label6";
            label6.Size = new Size(190, 30);
            label6.TabIndex = 21;
            label6.Text = "Admin Dashboard";
            // 
            // btnsearch
            // 
            btnsearch.BackColor = Color.Yellow;
            btnsearch.Location = new Point(401, 400);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(146, 34);
            btnsearch.TabIndex = 25;
            btnsearch.Text = "Search";
            btnsearch.UseVisualStyleBackColor = false;
            btnsearch.Click += btnadd_Click;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.Cyan;
            btnupdate.Location = new Point(568, 400);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(146, 34);
            btnupdate.TabIndex = 26;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(255, 128, 0);
            btndelete.Location = new Point(737, 400);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(146, 34);
            btndelete.TabIndex = 27;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(255, 128, 128);
            btnlogout.Location = new Point(46, 651);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(146, 34);
            btnlogout.TabIndex = 28;
            btnlogout.Text = "LogOut";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(192, 255, 192);
            btnsave.Location = new Point(234, 400);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(146, 34);
            btnsave.TabIndex = 29;
            btnsave.Text = "Save";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 192, 255);
            button1.Location = new Point(46, 70);
            button1.Name = "button1";
            button1.Size = new Size(180, 64);
            button1.TabIndex = 31;
            button1.Text = "User Management";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(357, 85);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(335, 23);
            txtUserId.TabIndex = 32;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(359, 139);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(335, 23);
            txtUserName.TabIndex = 33;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(359, 259);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(335, 23);
            txtEmail.TabIndex = 34;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(293, 85);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 35;
            label2.Text = "UserId";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(301, 259);
            label7.Name = "label7";
            label7.Size = new Size(41, 15);
            label7.TabIndex = 36;
            label7.Text = "E-mail";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(297, 198);
            label8.Name = "label8";
            label8.Size = new Size(45, 15);
            label8.TabIndex = 37;
            label8.Text = "Gender";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(293, 139);
            label9.Name = "label9";
            label9.Size = new Size(60, 15);
            label9.TabIndex = 38;
            label9.Text = "Username";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Others" });
            cmbGender.Location = new Point(359, 198);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(335, 23);
            cmbGender.TabIndex = 39;
            cmbGender.SelectedIndexChanged += cmbGender_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(293, 326);
            label10.Name = "label10";
            label10.Size = new Size(58, 15);
            label10.TabIndex = 40;
            label10.Text = "Phone no";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(361, 326);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(335, 23);
            txtPhone.TabIndex = 41;
            // 
            // buttonadd
            // 
            buttonadd.BackColor = Color.FromArgb(255, 192, 255);
            buttonadd.Location = new Point(924, 400);
            buttonadd.Name = "buttonadd";
            buttonadd.Size = new Size(146, 34);
            buttonadd.TabIndex = 42;
            buttonadd.Text = "Add";
            buttonadd.UseVisualStyleBackColor = false;
            buttonadd.Click += buttonadd_Click;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 717);
            Controls.Add(buttonadd);
            Controls.Add(txtPhone);
            Controls.Add(label10);
            Controls.Add(cmbGender);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(txtUserName);
            Controls.Add(txtUserId);
            Controls.Add(button1);
            Controls.Add(btnsave);
            Controls.Add(btnlogout);
            Controls.Add(btndelete);
            Controls.Add(btnupdate);
            Controls.Add(btnsearch);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Admin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Car house - Admin Dashboard";
            Load += Admin_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private Label label1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private Label label4;
        private TextBox textBox2;
        private Button button7;
        private Button button8;
        private Label label5;
        private Label label6;
        private Button btnsearch;
        private Button btnupdate;
        private Button btndelete;
        private Button btnlogout;
        private Button btnsave;
        private Button button1;
        private TextBox txtUserId;
        private TextBox txtUserName;
        private TextBox txtEmail;
        private Label label2;
        private Label label7;
        private Label label8;
        private Label label9;
        private ComboBox cmbGender;
        private Label label10;
        private TextBox txtPhone;
        private Button buttonadd;
    }
}