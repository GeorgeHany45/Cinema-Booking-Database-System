namespace WinFormsApp1
{
    partial class TicketForm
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
            ticketIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookingIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            seatIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            showtimeIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookingDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            seatDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            showtimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ticketBindingSource = new BindingSource(components);
            label1 = new Label();
            updateticket = new Button();
            shidlabel = new Label();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            ticketdelete = new Button();
            insertticket = new Button();
            seatid = new TextBox();
            bookingid = new TextBox();
            ticketid = new TextBox();
            ticketload = new Button();
            showid = new TextBox();
            pricet = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ticketBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ticketIDDataGridViewTextBoxColumn, bookingIDDataGridViewTextBoxColumn, seatIDDataGridViewTextBoxColumn, showtimeIDDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn, bookingDataGridViewTextBoxColumn, seatDataGridViewTextBoxColumn, showtimeDataGridViewTextBoxColumn });
            dataGridView1.DataSource = ticketBindingSource;
            dataGridView1.Location = new Point(12, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(678, 370);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ticketIDDataGridViewTextBoxColumn
            // 
            ticketIDDataGridViewTextBoxColumn.DataPropertyName = "TicketID";
            ticketIDDataGridViewTextBoxColumn.HeaderText = "TicketID";
            ticketIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            ticketIDDataGridViewTextBoxColumn.Name = "ticketIDDataGridViewTextBoxColumn";
            ticketIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // bookingIDDataGridViewTextBoxColumn
            // 
            bookingIDDataGridViewTextBoxColumn.DataPropertyName = "BookingID";
            bookingIDDataGridViewTextBoxColumn.HeaderText = "BookingID";
            bookingIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            bookingIDDataGridViewTextBoxColumn.Name = "bookingIDDataGridViewTextBoxColumn";
            bookingIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // seatIDDataGridViewTextBoxColumn
            // 
            seatIDDataGridViewTextBoxColumn.DataPropertyName = "SeatID";
            seatIDDataGridViewTextBoxColumn.HeaderText = "SeatID";
            seatIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            seatIDDataGridViewTextBoxColumn.Name = "seatIDDataGridViewTextBoxColumn";
            seatIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // showtimeIDDataGridViewTextBoxColumn
            // 
            showtimeIDDataGridViewTextBoxColumn.DataPropertyName = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.HeaderText = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            showtimeIDDataGridViewTextBoxColumn.Name = "showtimeIDDataGridViewTextBoxColumn";
            showtimeIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.HeaderText = "Price";
            priceDataGridViewTextBoxColumn.MinimumWidth = 6;
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            priceDataGridViewTextBoxColumn.Width = 125;
            // 
            // bookingDataGridViewTextBoxColumn
            // 
            bookingDataGridViewTextBoxColumn.DataPropertyName = "Booking";
            bookingDataGridViewTextBoxColumn.HeaderText = "Booking";
            bookingDataGridViewTextBoxColumn.MinimumWidth = 6;
            bookingDataGridViewTextBoxColumn.Name = "bookingDataGridViewTextBoxColumn";
            bookingDataGridViewTextBoxColumn.Width = 125;
            // 
            // seatDataGridViewTextBoxColumn
            // 
            seatDataGridViewTextBoxColumn.DataPropertyName = "Seat";
            seatDataGridViewTextBoxColumn.HeaderText = "Seat";
            seatDataGridViewTextBoxColumn.MinimumWidth = 6;
            seatDataGridViewTextBoxColumn.Name = "seatDataGridViewTextBoxColumn";
            seatDataGridViewTextBoxColumn.Width = 125;
            // 
            // showtimeDataGridViewTextBoxColumn
            // 
            showtimeDataGridViewTextBoxColumn.DataPropertyName = "Showtime";
            showtimeDataGridViewTextBoxColumn.HeaderText = "Showtime";
            showtimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            showtimeDataGridViewTextBoxColumn.Name = "showtimeDataGridViewTextBoxColumn";
            showtimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // ticketBindingSource
            // 
            ticketBindingSource.DataSource = typeof(Ticket);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(877, 353);
            label1.Name = "label1";
            label1.Size = new Size(71, 27);
            label1.TabIndex = 44;
            label1.Text = "Price";
            // 
            // updateticket
            // 
            updateticket.BackColor = Color.MidnightBlue;
            updateticket.FlatAppearance.BorderSize = 0;
            updateticket.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updateticket.FlatStyle = FlatStyle.Flat;
            updateticket.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateticket.ForeColor = SystemColors.ButtonHighlight;
            updateticket.Location = new Point(949, 430);
            updateticket.Name = "updateticket";
            updateticket.Size = new Size(178, 72);
            updateticket.TabIndex = 43;
            updateticket.Text = "Update";
            updateticket.UseVisualStyleBackColor = false;
            updateticket.Click += updateticket_Click;
            // 
            // shidlabel
            // 
            shidlabel.AutoSize = true;
            shidlabel.BackColor = Color.Transparent;
            shidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shidlabel.ForeColor = Color.MidnightBlue;
            shidlabel.Location = new Point(847, 268);
            shidlabel.Name = "shidlabel";
            shidlabel.Size = new Size(152, 27);
            shidlabel.TabIndex = 42;
            shidlabel.Text = "Showtime ID";
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(877, 180);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(93, 27);
            custidlabel.TabIndex = 41;
            custidlabel.Text = "Seat ID";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(847, 99);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(134, 27);
            paymethlabel.TabIndex = 40;
            paymethlabel.Text = "Booking ID";
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(865, 19);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(111, 27);
            bookidlabel.TabIndex = 39;
            bookidlabel.Text = "Ticket ID";
            // 
            // ticketdelete
            // 
            ticketdelete.BackColor = Color.MidnightBlue;
            ticketdelete.FlatAppearance.BorderSize = 0;
            ticketdelete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            ticketdelete.FlatStyle = FlatStyle.Flat;
            ticketdelete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ticketdelete.ForeColor = SystemColors.ButtonHighlight;
            ticketdelete.Location = new Point(354, 430);
            ticketdelete.Name = "ticketdelete";
            ticketdelete.Size = new Size(178, 72);
            ticketdelete.TabIndex = 38;
            ticketdelete.Text = "Delete";
            ticketdelete.UseVisualStyleBackColor = false;
            ticketdelete.Click += ticketdelete_Click;
            // 
            // insertticket
            // 
            insertticket.BackColor = Color.MidnightBlue;
            insertticket.FlatAppearance.BorderSize = 0;
            insertticket.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertticket.FlatStyle = FlatStyle.Flat;
            insertticket.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertticket.ForeColor = SystemColors.ButtonHighlight;
            insertticket.Location = new Point(721, 430);
            insertticket.Name = "insertticket";
            insertticket.Size = new Size(178, 72);
            insertticket.TabIndex = 37;
            insertticket.Text = "Insert";
            insertticket.UseVisualStyleBackColor = false;
            insertticket.Click += insertticket_Click;
            // 
            // seatid
            // 
            seatid.Location = new Point(839, 210);
            seatid.Name = "seatid";
            seatid.Size = new Size(163, 27);
            seatid.TabIndex = 36;
            // 
            // bookingid
            // 
            bookingid.Location = new Point(839, 129);
            bookingid.Name = "bookingid";
            bookingid.Size = new Size(163, 27);
            bookingid.TabIndex = 35;
            // 
            // ticketid
            // 
            ticketid.Location = new Point(839, 49);
            ticketid.Name = "ticketid";
            ticketid.Size = new Size(163, 27);
            ticketid.TabIndex = 34;
            // 
            // ticketload
            // 
            ticketload.BackColor = Color.MidnightBlue;
            ticketload.FlatAppearance.BorderSize = 0;
            ticketload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            ticketload.FlatStyle = FlatStyle.Flat;
            ticketload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ticketload.ForeColor = SystemColors.ButtonHighlight;
            ticketload.Location = new Point(84, 430);
            ticketload.Name = "ticketload";
            ticketload.Size = new Size(178, 72);
            ticketload.TabIndex = 33;
            ticketload.Text = "Refresh Data";
            ticketload.UseVisualStyleBackColor = false;
            ticketload.Click += ticketload_Click;
            // 
            // showid
            // 
            showid.Location = new Point(839, 298);
            showid.Name = "showid";
            showid.Size = new Size(163, 27);
            showid.TabIndex = 45;
            // 
            // pricet
            // 
            pricet.Location = new Point(839, 383);
            pricet.Name = "pricet";
            pricet.Size = new Size(163, 27);
            pricet.TabIndex = 46;
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1177, 547);
            Controls.Add(pricet);
            Controls.Add(showid);
            Controls.Add(label1);
            Controls.Add(updateticket);
            Controls.Add(shidlabel);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(ticketdelete);
            Controls.Add(insertticket);
            Controls.Add(seatid);
            Controls.Add(bookingid);
            Controls.Add(ticketid);
            Controls.Add(ticketload);
            Controls.Add(dataGridView1);
            Name = "TicketForm";
            Text = "TicketForm";
            Load += TicketForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ticketBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ticketIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bookingIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn seatIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn showtimeIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bookingDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn seatDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn showtimeDataGridViewTextBoxColumn;
        private BindingSource ticketBindingSource;
        private Label label1;
        private Button updateticket;
        private Label shidlabel;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button ticketdelete;
        private Button insertticket;
        private TextBox seatid;
        private TextBox bookingid;
        private TextBox ticketid;
        private Button ticketload;
        private TextBox showid;
        private TextBox pricet;
    }
}