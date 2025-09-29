namespace WinFormsApp1
{
    partial class CustomerForm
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            customerIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            phoneNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ageDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            customerBindingSource = new BindingSource(components);
            customerload = new Button();
            customerBindingSource1 = new BindingSource(components);
            delete = new Button();
            label2 = new Label();
            label3 = new Label();
            updatebutton = new Button();
            lastname = new TextBox();
            fname = new TextBox();
            shidlabel = new Label();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            insertcust = new Button();
            age = new TextBox();
            phone = new TextBox();
            email = new TextBox();
            customid = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { customerIDDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, phoneNumberDataGridViewTextBoxColumn, ageDataGridViewTextBoxColumn });
            dataGridView1.DataSource = customerBindingSource;
            dataGridView1.Location = new Point(12, 24);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(802, 419);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // customerIDDataGridViewTextBoxColumn
            // 
            customerIDDataGridViewTextBoxColumn.DataPropertyName = "CustomerID";
            customerIDDataGridViewTextBoxColumn.HeaderText = "CustomerID";
            customerIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            customerIDDataGridViewTextBoxColumn.Name = "customerIDDataGridViewTextBoxColumn";
            customerIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.Width = 125;
            // 
            // phoneNumberDataGridViewTextBoxColumn
            // 
            phoneNumberDataGridViewTextBoxColumn.DataPropertyName = "PhoneNumber";
            phoneNumberDataGridViewTextBoxColumn.HeaderText = "PhoneNumber";
            phoneNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            phoneNumberDataGridViewTextBoxColumn.Name = "phoneNumberDataGridViewTextBoxColumn";
            phoneNumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // ageDataGridViewTextBoxColumn
            // 
            ageDataGridViewTextBoxColumn.DataPropertyName = "Age";
            ageDataGridViewTextBoxColumn.HeaderText = "Age";
            ageDataGridViewTextBoxColumn.MinimumWidth = 6;
            ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            ageDataGridViewTextBoxColumn.Width = 125;
            // 
            // customerBindingSource
            // 
            customerBindingSource.DataSource = typeof(Customer);
            // 
            // customerload
            // 
            customerload.BackColor = Color.MidnightBlue;
            customerload.FlatAppearance.BorderSize = 0;
            customerload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            customerload.FlatStyle = FlatStyle.Flat;
            customerload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            customerload.ForeColor = SystemColors.ButtonHighlight;
            customerload.Location = new Point(143, 501);
            customerload.Name = "customerload";
            customerload.Size = new Size(178, 72);
            customerload.TabIndex = 2;
            customerload.Text = "Refresh Data";
            customerload.UseVisualStyleBackColor = false;
            customerload.Click += customerload_Click;
            // 
            // customerBindingSource1
            // 
            customerBindingSource1.DataSource = typeof(Customer);
            // 
            // delete
            // 
            delete.BackColor = Color.MidnightBlue;
            delete.FlatAppearance.BorderSize = 0;
            delete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            delete.FlatStyle = FlatStyle.Flat;
            delete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delete.ForeColor = SystemColors.ButtonHighlight;
            delete.Location = new Point(441, 501);
            delete.Name = "delete";
            delete.Size = new Size(178, 72);
            delete.TabIndex = 3;
            delete.Text = "Delete";
            delete.UseVisualStyleBackColor = false;
            delete.Click += delete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(852, 252);
            label2.Name = "label2";
            label2.Size = new Size(131, 27);
            label2.TabIndex = 37;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(850, 157);
            label3.Name = "label3";
            label3.Size = new Size(133, 27);
            label3.TabIndex = 36;
            label3.Text = "First Name";
            // 
            // updatebutton
            // 
            updatebutton.BackColor = Color.MidnightBlue;
            updatebutton.FlatAppearance.BorderSize = 0;
            updatebutton.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updatebutton.FlatStyle = FlatStyle.Flat;
            updatebutton.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updatebutton.ForeColor = SystemColors.ButtonHighlight;
            updatebutton.Location = new Point(921, 487);
            updatebutton.Name = "updatebutton";
            updatebutton.Size = new Size(178, 72);
            updatebutton.TabIndex = 34;
            updatebutton.Text = "Update";
            updatebutton.UseVisualStyleBackColor = false;
            updatebutton.Click += updatebutton_Click;
            // 
            // lastname
            // 
            lastname.Location = new Point(839, 282);
            lastname.Name = "lastname";
            lastname.Size = new Size(163, 27);
            lastname.TabIndex = 32;
            // 
            // fname
            // 
            fname.Location = new Point(837, 187);
            fname.Name = "fname";
            fname.Size = new Size(163, 27);
            fname.TabIndex = 31;
            fname.TextChanged += fname_TextChanged;
            // 
            // shidlabel
            // 
            shidlabel.AutoSize = true;
            shidlabel.BackColor = Color.Transparent;
            shidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shidlabel.ForeColor = Color.MidnightBlue;
            shidlabel.Location = new Point(1098, 252);
            shidlabel.Name = "shidlabel";
            shidlabel.Size = new Size(57, 27);
            shidlabel.TabIndex = 29;
            shidlabel.Text = "Age";
            shidlabel.Click += shidlabel_Click;
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(1029, 157);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(178, 27);
            custidlabel.TabIndex = 28;
            custidlabel.Text = "Phone Number";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(1082, 73);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(73, 27);
            paymethlabel.TabIndex = 27;
            paymethlabel.Text = "Email";
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(850, 73);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(145, 27);
            bookidlabel.TabIndex = 26;
            bookidlabel.Text = "CustomerID";
            bookidlabel.Click += bookidlabel_Click;
            // 
            // insertcust
            // 
            insertcust.BackColor = Color.MidnightBlue;
            insertcust.FlatAppearance.BorderSize = 0;
            insertcust.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertcust.FlatStyle = FlatStyle.Flat;
            insertcust.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertcust.ForeColor = SystemColors.ButtonHighlight;
            insertcust.Location = new Point(921, 371);
            insertcust.Name = "insertcust";
            insertcust.Size = new Size(178, 72);
            insertcust.TabIndex = 25;
            insertcust.Text = "Insert";
            insertcust.UseVisualStyleBackColor = false;
            insertcust.Click += insertcust_Click;
            // 
            // age
            // 
            age.Location = new Point(1038, 282);
            age.Name = "age";
            age.Size = new Size(163, 27);
            age.TabIndex = 24;
            // 
            // phone
            // 
            phone.Location = new Point(1038, 187);
            phone.Name = "phone";
            phone.Size = new Size(163, 27);
            phone.TabIndex = 23;
            // 
            // email
            // 
            email.Location = new Point(1038, 103);
            email.Name = "email";
            email.Size = new Size(163, 27);
            email.TabIndex = 22;
            // 
            // customid
            // 
            customid.Location = new Point(839, 103);
            customid.Name = "customid";
            customid.Size = new Size(163, 27);
            customid.TabIndex = 21;
            customid.TextChanged += bookid_TextChanged;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1219, 620);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(updatebutton);
            Controls.Add(lastname);
            Controls.Add(fname);
            Controls.Add(shidlabel);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(insertcust);
            Controls.Add(age);
            Controls.Add(phone);
            Controls.Add(email);
            Controls.Add(customid);
            Controls.Add(delete);
            Controls.Add(customerload);
            Controls.Add(dataGridView1);
            Name = "CustomerForm";
            Text = "CustomerForm";
            Load += CustomerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource customerBindingSource;
        private Button customerload;
        private BindingSource customerBindingSource1;
        private DataGridViewTextBoxColumn customerIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private Button delete;
        private Label label2;
        private Label label3;
        private Button updatebutton;
        private TextBox lastname;
        private TextBox fname;
        private Label shidlabel;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button insertcust;
        private TextBox age;
        private TextBox phone;
        private TextBox email;
        private TextBox customid;

    }
}