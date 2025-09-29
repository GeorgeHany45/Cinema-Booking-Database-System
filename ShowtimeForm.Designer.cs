namespace WinFormsApp1
{
    partial class ShowtimeForm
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
            showtimeIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            movieIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hallIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            startTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            endTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            movieDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hallDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            showtimeBindingSource = new BindingSource(components);
            updateshow = new Button();
            shidlabel = new Label();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            showdelete = new Button();
            insertshow = new Button();
            hallid = new TextBox();
            movieid = new TextBox();
            showid = new TextBox();
            showload = new Button();
            label1 = new Label();
            starttime = new DateTimePicker();
            endtime = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)showtimeBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { showtimeIDDataGridViewTextBoxColumn, movieIDDataGridViewTextBoxColumn, hallIDDataGridViewTextBoxColumn, startTimeDataGridViewTextBoxColumn, endTimeDataGridViewTextBoxColumn, movieDataGridViewTextBoxColumn, hallDataGridViewTextBoxColumn });
            dataGridView1.DataSource = showtimeBindingSource;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(675, 363);
            dataGridView1.TabIndex = 0;
            // 
            // showtimeIDDataGridViewTextBoxColumn
            // 
            showtimeIDDataGridViewTextBoxColumn.DataPropertyName = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.HeaderText = "ShowtimeID";
            showtimeIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            showtimeIDDataGridViewTextBoxColumn.Name = "showtimeIDDataGridViewTextBoxColumn";
            showtimeIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // movieIDDataGridViewTextBoxColumn
            // 
            movieIDDataGridViewTextBoxColumn.DataPropertyName = "MovieID";
            movieIDDataGridViewTextBoxColumn.HeaderText = "MovieID";
            movieIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            movieIDDataGridViewTextBoxColumn.Name = "movieIDDataGridViewTextBoxColumn";
            movieIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // hallIDDataGridViewTextBoxColumn
            // 
            hallIDDataGridViewTextBoxColumn.DataPropertyName = "HallID";
            hallIDDataGridViewTextBoxColumn.HeaderText = "HallID";
            hallIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            hallIDDataGridViewTextBoxColumn.Name = "hallIDDataGridViewTextBoxColumn";
            hallIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // startTimeDataGridViewTextBoxColumn
            // 
            startTimeDataGridViewTextBoxColumn.DataPropertyName = "StartTime";
            startTimeDataGridViewTextBoxColumn.HeaderText = "StartTime";
            startTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            startTimeDataGridViewTextBoxColumn.Name = "startTimeDataGridViewTextBoxColumn";
            startTimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // endTimeDataGridViewTextBoxColumn
            // 
            endTimeDataGridViewTextBoxColumn.DataPropertyName = "EndTime";
            endTimeDataGridViewTextBoxColumn.HeaderText = "EndTime";
            endTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            endTimeDataGridViewTextBoxColumn.Name = "endTimeDataGridViewTextBoxColumn";
            endTimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // movieDataGridViewTextBoxColumn
            // 
            movieDataGridViewTextBoxColumn.DataPropertyName = "Movie";
            movieDataGridViewTextBoxColumn.HeaderText = "Movie";
            movieDataGridViewTextBoxColumn.MinimumWidth = 6;
            movieDataGridViewTextBoxColumn.Name = "movieDataGridViewTextBoxColumn";
            movieDataGridViewTextBoxColumn.Width = 125;
            // 
            // hallDataGridViewTextBoxColumn
            // 
            hallDataGridViewTextBoxColumn.DataPropertyName = "Hall";
            hallDataGridViewTextBoxColumn.HeaderText = "Hall";
            hallDataGridViewTextBoxColumn.MinimumWidth = 6;
            hallDataGridViewTextBoxColumn.Name = "hallDataGridViewTextBoxColumn";
            hallDataGridViewTextBoxColumn.Width = 125;
            // 
            // showtimeBindingSource
            // 
            showtimeBindingSource.DataSource = typeof(Showtime);
            // 
            // updateshow
            // 
            updateshow.BackColor = Color.MidnightBlue;
            updateshow.FlatAppearance.BorderSize = 0;
            updateshow.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updateshow.FlatStyle = FlatStyle.Flat;
            updateshow.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateshow.ForeColor = SystemColors.ButtonHighlight;
            updateshow.Location = new Point(937, 443);
            updateshow.Name = "updateshow";
            updateshow.Size = new Size(178, 72);
            updateshow.TabIndex = 28;
            updateshow.Text = "Update";
            updateshow.UseVisualStyleBackColor = false;
            updateshow.Click += updateshow_Click;
            // 
            // shidlabel
            // 
            shidlabel.AutoSize = true;
            shidlabel.BackColor = Color.Transparent;
            shidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shidlabel.ForeColor = Color.MidnightBlue;
            shidlabel.Location = new Point(838, 281);
            shidlabel.Name = "shidlabel";
            shidlabel.Size = new Size(127, 27);
            shidlabel.TabIndex = 27;
            shidlabel.Text = "Start Time";
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(865, 193);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(85, 27);
            custidlabel.TabIndex = 26;
            custidlabel.Text = "Hall ID";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(853, 112);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(107, 27);
            paymethlabel.TabIndex = 25;
            paymethlabel.Text = "Movie ID";
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(838, 32);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(152, 27);
            bookidlabel.TabIndex = 24;
            bookidlabel.Text = "Showtime ID";
            bookidlabel.Click += bookidlabel_Click;
            // 
            // showdelete
            // 
            showdelete.BackColor = Color.MidnightBlue;
            showdelete.FlatAppearance.BorderSize = 0;
            showdelete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            showdelete.FlatStyle = FlatStyle.Flat;
            showdelete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            showdelete.ForeColor = SystemColors.ButtonHighlight;
            showdelete.Location = new Point(363, 417);
            showdelete.Name = "showdelete";
            showdelete.Size = new Size(178, 72);
            showdelete.TabIndex = 23;
            showdelete.Text = "Delete";
            showdelete.UseVisualStyleBackColor = false;
            showdelete.Click += showdelete_Click;
            // 
            // insertshow
            // 
            insertshow.BackColor = Color.MidnightBlue;
            insertshow.FlatAppearance.BorderSize = 0;
            insertshow.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertshow.FlatStyle = FlatStyle.Flat;
            insertshow.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertshow.ForeColor = SystemColors.ButtonHighlight;
            insertshow.Location = new Point(709, 443);
            insertshow.Name = "insertshow";
            insertshow.Size = new Size(178, 72);
            insertshow.TabIndex = 22;
            insertshow.Text = "Insert";
            insertshow.UseVisualStyleBackColor = false;
            insertshow.Click += insertshow_Click;
            // 
            // hallid
            // 
            hallid.Location = new Point(827, 223);
            hallid.Name = "hallid";
            hallid.Size = new Size(163, 27);
            hallid.TabIndex = 20;
            // 
            // movieid
            // 
            movieid.Location = new Point(827, 142);
            movieid.Name = "movieid";
            movieid.Size = new Size(163, 27);
            movieid.TabIndex = 19;
            // 
            // showid
            // 
            showid.Location = new Point(827, 62);
            showid.Name = "showid";
            showid.Size = new Size(163, 27);
            showid.TabIndex = 18;
            // 
            // showload
            // 
            showload.BackColor = Color.MidnightBlue;
            showload.FlatAppearance.BorderSize = 0;
            showload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            showload.FlatStyle = FlatStyle.Flat;
            showload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            showload.ForeColor = SystemColors.ButtonHighlight;
            showload.Location = new Point(103, 417);
            showload.Name = "showload";
            showload.Size = new Size(178, 72);
            showload.TabIndex = 17;
            showload.Text = "Refresh Data";
            showload.UseVisualStyleBackColor = false;
            showload.Click += showload_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(845, 366);
            label1.Name = "label1";
            label1.Size = new Size(115, 27);
            label1.TabIndex = 30;
            label1.Text = "End Time";
            // 
            // starttime
            // 
            starttime.Format = DateTimePickerFormat.Time;
            starttime.Location = new Point(776, 311);
            starttime.Name = "starttime";
            starttime.Size = new Size(250, 27);
            starttime.TabIndex = 31;
            // 
            // endtime
            // 
            endtime.Format = DateTimePickerFormat.Time;
            endtime.Location = new Point(776, 396);
            endtime.Name = "endtime";
            endtime.Size = new Size(250, 27);
            endtime.TabIndex = 32;
            // 
            // ShowtimeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1140, 543);
            Controls.Add(endtime);
            Controls.Add(starttime);
            Controls.Add(label1);
            Controls.Add(updateshow);
            Controls.Add(shidlabel);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(showdelete);
            Controls.Add(insertshow);
            Controls.Add(hallid);
            Controls.Add(movieid);
            Controls.Add(showid);
            Controls.Add(showload);
            Controls.Add(dataGridView1);
            Name = "ShowtimeForm";
            Text = "ShowtimeForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)showtimeBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn showtimeIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn movieIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hallIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn startTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn endTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn movieDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hallDataGridViewTextBoxColumn;
        private BindingSource showtimeBindingSource;
        private Button updateshow;
        private Label shidlabel;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button showdelete;
        private Button insertshow;
        private TextBox hallid;
        private TextBox movieid;
        private TextBox showid;
        private Button showload;
        private Label label1;
        private DateTimePicker starttime;
        private DateTimePicker endtime;
    }
}