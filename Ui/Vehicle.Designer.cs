namespace Cer_House
{
    partial class Vehicle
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
            btnAdd = new Button();
            txtPrice = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label2 = new Label();
            txtYear = new TextBox();
            txtBrand = new TextBox();
            txtVehicleId = new TextBox();
            button1 = new Button();
            btnsave = new Button();
            btnlogout = new Button();
            btndelete = new Button();
            btnupdate = new Button();
            btnsearch = new Button();
            label6 = new Label();
            label5 = new Label();
            button8 = new Button();
            button7 = new Button();
            textBox2 = new TextBox();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            textBox1 = new TextBox();
            label1 = new Label();
            txtModel = new TextBox();
            txtMileage = new TextBox();
            label3 = new Label();
            label11 = new Label();
            label12 = new Label();
            cmbStatus = new ComboBox();
            cmbCategory = new ComboBox();
            btnVehicleManagement_Click = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 192, 255);
            btnAdd.Location = new Point(749, 406);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(146, 34);
            btnAdd.TabIndex = 69;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += buttonadd_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(373, 332);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(195, 23);
            txtPrice.TabIndex = 68;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(305, 332);
            label10.Name = "label10";
            label10.Size = new Size(33, 15);
            label10.TabIndex = 67;
            label10.Text = "Price";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(305, 145);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 65;
            label9.Text = "Brand";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(309, 204);
            label8.Name = "label8";
            label8.Size = new Size(41, 15);
            label8.TabIndex = 64;
            label8.Text = "Model";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(309, 268);
            label7.Name = "label7";
            label7.Size = new Size(29, 15);
            label7.TabIndex = 63;
            label7.Text = "Year";
            label7.Click += label7_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(305, 91);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 62;
            label2.Text = "VehicleId";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(371, 265);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(197, 23);
            txtYear.TabIndex = 61;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(371, 145);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(197, 23);
            txtBrand.TabIndex = 60;
            // 
            // txtVehicleId
            // 
            txtVehicleId.Location = new Point(369, 91);
            txtVehicleId.Name = "txtVehicleId";
            txtVehicleId.Size = new Size(199, 23);
            txtVehicleId.TabIndex = 59;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 192, 255);
            button1.Location = new Point(40, 69);
            button1.Name = "button1";
            button1.Size = new Size(180, 64);
            button1.TabIndex = 58;
            button1.Text = "User Management";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(192, 255, 192);
            btnsave.Location = new Point(246, 406);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(146, 34);
            btnsave.TabIndex = 57;
            btnsave.Text = "Save";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(255, 128, 128);
            btnlogout.Location = new Point(40, 598);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(146, 34);
            btnlogout.TabIndex = 56;
            btnlogout.Text = "LogOut";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(255, 128, 0);
            btndelete.Location = new Point(917, 406);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(146, 34);
            btndelete.TabIndex = 55;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.Cyan;
            btnupdate.Location = new Point(580, 406);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(146, 34);
            btnupdate.TabIndex = 54;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btnsearch
            // 
            btnsearch.BackColor = Color.Yellow;
            btnsearch.Location = new Point(413, 406);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(146, 34);
            btnsearch.TabIndex = 53;
            btnsearch.Text = "Search";
            btnsearch.UseVisualStyleBackColor = false;
            btnsearch.Click += btnsearch_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(504, 15);
            label6.Name = "label6";
            label6.Size = new Size(190, 30);
            label6.TabIndex = 50;
            label6.Text = "Admin Dashboard";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.BackColor = Color.Silver;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(88, 17);
            label5.TabIndex = 43;
            label5.Text = "Back";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Gold;
            button8.Location = new Point(40, 355);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(180, 64);
            button8.TabIndex = 47;
            button8.Text = "Seles (Buy & Sell)";
            button8.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.DarkSlateGray;
            button7.ForeColor = SystemColors.ButtonFace;
            button7.Location = new Point(40, 265);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(180, 64);
            button7.TabIndex = 46;
            button7.Text = "Rent Management";
            button7.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 6);
            textBox2.Margin = new Padding(3, 2, 3, 2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(88, 23);
            textBox2.TabIndex = 51;
            // 
            // label4
            // 
            label4.Location = new Point(12, 6);
            label4.Name = "label4";
            label4.Size = new Size(88, 17);
            label4.TabIndex = 48;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(246, 456);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(847, 176);
            dataGridView1.TabIndex = 45;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 6);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(88, 23);
            textBox1.TabIndex = 52;
            // 
            // label1
            // 
            label1.Location = new Point(12, 6);
            label1.Name = "label1";
            label1.Size = new Size(88, 17);
            label1.TabIndex = 49;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(371, 196);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(197, 23);
            txtModel.TabIndex = 70;
            // 
            // txtMileage
            // 
            txtMileage.Location = new Point(714, 83);
            txtMileage.Name = "txtMileage";
            txtMileage.Size = new Size(181, 23);
            txtMileage.TabIndex = 71;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(628, 91);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 76;
            label3.Text = "Mileage";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(628, 150);
            label11.Name = "label11";
            label11.Size = new Size(39, 15);
            label11.TabIndex = 77;
            label11.Text = "Status";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(628, 209);
            label12.Name = "label12";
            label12.Size = new Size(55, 15);
            label12.TabIndex = 78;
            label12.Text = "Category";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Available", "Rented" });
            cmbStatus.Location = new Point(714, 147);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(181, 23);
            cmbStatus.TabIndex = 79;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Available", "Rented" });
            cmbCategory.Location = new Point(714, 209);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(181, 23);
            cmbCategory.TabIndex = 80;
            // 
            // btnVehicleManagement_Click
            // 
            btnVehicleManagement_Click.BackColor = Color.FromArgb(224, 224, 224);
            btnVehicleManagement_Click.Location = new Point(40, 168);
            btnVehicleManagement_Click.Name = "btnVehicleManagement_Click";
            btnVehicleManagement_Click.Size = new Size(180, 64);
            btnVehicleManagement_Click.TabIndex = 81;
            btnVehicleManagement_Click.Text = "Vehicle Managment";
            btnVehicleManagement_Click.UseVisualStyleBackColor = false;
            btnVehicleManagement_Click.Click += btnVehicleManagement_Click_Click;
            // 
            // Vehicle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 643);
            Controls.Add(btnVehicleManagement_Click);
            Controls.Add(cmbCategory);
            Controls.Add(cmbStatus);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label3);
            Controls.Add(txtMileage);
            Controls.Add(txtModel);
            Controls.Add(btnAdd);
            Controls.Add(txtPrice);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(txtYear);
            Controls.Add(txtBrand);
            Controls.Add(txtVehicleId);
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
            Name = "Vehicle";
            Text = "Vehicle Management ";
            Load += Vehicle_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private TextBox txtPrice;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label2;
        private TextBox txtYear;
        private TextBox txtBrand;
        private TextBox txtVehicleId;
        private Button button1;
        private Button btnsave;
        private Button btnlogout;
        private Button btndelete;
        private Button btnupdate;
        private Button btnsearch;
        private Label label6;
        private Label label5;
        private Button button8;
        private Button button7;
        private TextBox textBox2;
        private Label label4;
        private DataGridView dataGridView1;
        private TextBox textBox1;
        private Label label1;
        private TextBox txtModel;
        private TextBox txtMileage;
        private Label label3;
        private Label label11;
        private Label label12;
        private ComboBox cmbStatus;
        private ComboBox cmbCategory;
        private Button btnVehicleManagement_Click;
    }
}