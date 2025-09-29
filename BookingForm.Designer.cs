namespace WinFormsApp1
{
    partial class BookingForm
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
            bookingBindingSource2 = new BindingSource(components);
            bookingBindingSource = new BindingSource(components);
            bookingBindingSource1 = new BindingSource(components);
            bookingload = new Button();
            bookid = new TextBox();
            custid = new TextBox();
            shid = new TextBox();
            insertbook = new Button();
            bookdelete = new Button();
            bookidlabel = new Label();
            paymethlabel = new Label();
            custidlabel = new Label();
            shidlabel = new Label();
            updatebutton = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            seatidcombo = new ComboBox();
            dataGridView1 = new DataGridView();
            bookingIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            paymentMethodDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            customerIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            showtimeIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            seatIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookingBindingSource3 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource3).BeginInit();
            SuspendLayout();
            // 
            // bookingBindingSource2
            // 
            bookingBindingSource2.DataSource = typeof(Booking);
            // 
            // bookingBindingSource
            // 
            bookingBindingSource.DataSource = typeof(Booking);
            // 
            // bookingBindingSource1
            // 
            bookingBindingSource1.DataSource = typeof(Booking);
            // 
            // bookingload
            // 
            bookingload.BackColor = Color.MidnightBlue;
            bookingload.FlatAppearance.BorderSize = 0;
            bookingload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            bookingload.FlatStyle = FlatStyle.Flat;
            bookingload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookingload.ForeColor = SystemColors.ButtonHighlight;
            bookingload.Location = new Point(75, 454);
            bookingload.Name = "bookingload";
            bookingload.Size = new Size(178, 72);
            bookingload.TabIndex = 1;
            bookingload.Text = "Refresh Data";
            bookingload.UseVisualStyleBackColor = false;
            bookingload.Click += bookingload_Click;
            // 
            // bookid
            // 
            bookid.Location = new Point(729, 62);
            bookid.Name = "bookid";
            bookid.Size = new Size(163, 27);
            bookid.TabIndex = 2;
            bookid.TextChanged += bookid_TextChanged;
            // 
            // custid
            // 
            custid.Location = new Point(729, 223);
            custid.Name = "custid";
            custid.Size = new Size(163, 27);
            custid.TabIndex = 4;
            custid.TextChanged += custid_TextChanged;
            // 
            // shid
            // 
            shid.Location = new Point(729, 311);
            shid.Name = "shid";
            shid.Size = new Size(163, 27);
            shid.TabIndex = 5;
            shid.TextChanged += shid_TextChanged;
            // 
            // insertbook
            // 
            insertbook.BackColor = Color.MidnightBlue;
            insertbook.FlatAppearance.BorderSize = 0;
            insertbook.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertbook.FlatStyle = FlatStyle.Flat;
            insertbook.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertbook.ForeColor = SystemColors.ButtonHighlight;
            insertbook.Location = new Point(618, 454);
            insertbook.Name = "insertbook";
            insertbook.Size = new Size(178, 72);
            insertbook.TabIndex = 6;
            insertbook.Text = "Insert";
            insertbook.UseVisualStyleBackColor = false;
            insertbook.Click += insertbook_Click;
            // 
            // bookdelete
            // 
            bookdelete.BackColor = Color.MidnightBlue;
            bookdelete.FlatAppearance.BorderSize = 0;
            bookdelete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            bookdelete.FlatStyle = FlatStyle.Flat;
            bookdelete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookdelete.ForeColor = SystemColors.ButtonHighlight;
            bookdelete.Location = new Point(335, 454);
            bookdelete.Name = "bookdelete";
            bookdelete.Size = new Size(178, 72);
            bookdelete.TabIndex = 7;
            bookdelete.Text = "Delete";
            bookdelete.UseVisualStyleBackColor = false;
            bookdelete.Click += bookdelete_Click;
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(747, 32);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(128, 27);
            bookidlabel.TabIndex = 8;
            bookidlabel.Text = "BookingID";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(714, 112);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(198, 27);
            paymethlabel.TabIndex = 9;
            paymethlabel.Text = "Payment Mehtod";
            paymethlabel.Click += label1_Click;
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(730, 193);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(145, 27);
            custidlabel.TabIndex = 10;
            custidlabel.Text = "CustomerID";
            custidlabel.Click += custidlabel_Click;
            // 
            // shidlabel
            // 
            shidlabel.AutoSize = true;
            shidlabel.BackColor = Color.Transparent;
            shidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shidlabel.ForeColor = Color.MidnightBlue;
            shidlabel.Location = new Point(730, 281);
            shidlabel.Name = "shidlabel";
            shidlabel.Size = new Size(146, 27);
            shidlabel.TabIndex = 11;
            shidlabel.Text = "ShowtimeID";
            // 
            // updatebutton
            // 
            updatebutton.BackColor = Color.MidnightBlue;
            updatebutton.FlatAppearance.BorderSize = 0;
            updatebutton.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updatebutton.FlatStyle = FlatStyle.Flat;
            updatebutton.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updatebutton.ForeColor = SystemColors.ButtonHighlight;
            updatebutton.Location = new Point(831, 454);
            updatebutton.Name = "updatebutton";
            updatebutton.Size = new Size(178, 72);
            updatebutton.TabIndex = 16;
            updatebutton.Text = "Update";
            updatebutton.UseVisualStyleBackColor = false;
            updatebutton.Click += updatebutton_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Cash", "Credit Card", "InstaPay" });
            comboBox1.Location = new Point(730, 142);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 17;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(730, 370);
            label1.Name = "label1";
            label1.Size = new Size(93, 27);
            label1.TabIndex = 18;
            label1.Text = "Seat ID";
            label1.Click += label1_Click_1;
            // 
            // seatidcombo
            // 
            seatidcombo.FormattingEnabled = true;
            seatidcombo.Location = new Point(730, 400);
            seatidcombo.Name = "seatidcombo";
            seatidcombo.Size = new Size(151, 28);
            seatidcombo.TabIndex = 19;
            seatidcombo.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { bookingIDDataGridViewTextBoxColumn, paymentMethodDataGridViewTextBoxColumn, customerIDDataGridViewTextBoxColumn, showtimeIDDataGridViewTextBoxColumn, seatIDDataGridViewTextBoxColumn });
            dataGridView1.DataSource = bookingBindingSource3;
            dataGridView1.Location = new Point(21, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(671, 416);
            dataGridView1.TabIndex = 20;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // bookingIDDataGridViewTextBoxColumn
            // 
            bookingIDDataGridViewTextBoxColumn.DataPropertyName = "BookingID";
            bookingIDDataGridViewTextBoxColumn.HeaderText = "BookingID";
            bookingIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            bookingIDDataGridViewTextBoxColumn.Name = "bookingIDDataGridViewTextBoxColumn";
            bookingIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // paymentMethodDataGridViewTextBoxColumn
            // 
            paymentMethodDataGridViewTextBoxColumn.DataPropertyName = "PaymentMethod";
            paymentMethodDataGridViewTextBoxColumn.HeaderText = "PaymentMethod";
            paymentMethodDataGridViewTextBoxColumn.MinimumWidth = 6;
            paymentMethodDataGridViewTextBoxColumn.Name = "paymentMethodDataGridViewTextBoxColumn";
            paymentMethodDataGridViewTextBoxColumn.Width = 125;
            // 
            // customerIDDataGridViewTextBoxColumn
            // 
            customerIDDataGridViewTextBoxColumn.DataPropertyName = "CustomerID";
            customerIDDataGridViewTextBoxColumn.HeaderText = "CustomerID";
            customerIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            customerIDDataGridViewTextBoxColumn.Name = "customerIDDataGridViewTextBoxColumn";
            customerIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // showtimeIDDataGridViewTextBoxColumn
            // 
            showtimeIDDataGridViewTextBoxColumn.DataPropertyName = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.HeaderText = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            showtimeIDDataGridViewTextBoxColumn.Name = "showtimeIDDataGridViewTextBoxColumn";
            showtimeIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // seatIDDataGridViewTextBoxColumn
            // 
            seatIDDataGridViewTextBoxColumn.DataPropertyName = "SeatID";
            seatIDDataGridViewTextBoxColumn.HeaderText = "SeatID";
            seatIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            seatIDDataGridViewTextBoxColumn.Name = "seatIDDataGridViewTextBoxColumn";
            seatIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // bookingBindingSource3
            // 
            bookingBindingSource3.DataSource = typeof(Booking);
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1034, 597);
            Controls.Add(dataGridView1);
            Controls.Add(seatidcombo);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(updatebutton);
            Controls.Add(shidlabel);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(bookdelete);
            Controls.Add(insertbook);
            Controls.Add(shid);
            Controls.Add(custid);
            Controls.Add(bookid);
            Controls.Add(bookingload);
            Name = "BookingForm";
            Text = "BookingForm";
            Load += BookingForm_Load;
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookingBindingSource3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridViewTextBoxColumn customerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn showtimeDataGridViewTextBoxColumn;
        private BindingSource bookingBindingSource;
        private Button bookingload;
        private TextBox bookid;
        private TextBox custid;
        private TextBox shid;
        private Button insertbook;
        private Button bookdelete;
        private Label bookidlabel;
        private Label paymethlabel;
        private Label custidlabel;
        private Label shidlabel;
        private Button updatebutton;
        private ComboBox comboBox1;
        private Label label1;
        private ComboBox seatidcombo;
        private BindingSource bookingBindingSource1;
        private BindingSource bookingBindingSource2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn bookingIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn paymentMethodDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn customerIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn showtimeIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn seatIDDataGridViewTextBoxColumn;
        private BindingSource bookingBindingSource3;
    }
}