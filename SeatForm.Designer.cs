namespace WinFormsApp1
{
    partial class SeatForm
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
            seatdelete = new Button();
            seatload = new Button();
            updateseat = new Button();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            insertseat = new Button();
            hallid = new TextBox();
            seatid = new TextBox();
            dataGridView1 = new DataGridView();
            seatIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hallIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hallDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            seatBindingSource = new BindingSource(components);
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)seatBindingSource).BeginInit();
            SuspendLayout();
            // 
            // seatdelete
            // 
            seatdelete.BackColor = Color.MidnightBlue;
            seatdelete.FlatAppearance.BorderSize = 0;
            seatdelete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            seatdelete.FlatStyle = FlatStyle.Flat;
            seatdelete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            seatdelete.ForeColor = SystemColors.ButtonHighlight;
            seatdelete.Location = new Point(251, 345);
            seatdelete.Name = "seatdelete";
            seatdelete.Size = new Size(178, 72);
            seatdelete.TabIndex = 38;
            seatdelete.Text = "Delete";
            seatdelete.UseVisualStyleBackColor = false;
            seatdelete.Click += seatdelete_Click;
            // 
            // seatload
            // 
            seatload.BackColor = Color.MidnightBlue;
            seatload.FlatAppearance.BorderSize = 0;
            seatload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            seatload.FlatStyle = FlatStyle.Flat;
            seatload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            seatload.ForeColor = SystemColors.ButtonHighlight;
            seatload.Location = new Point(31, 345);
            seatload.Name = "seatload";
            seatload.Size = new Size(178, 72);
            seatload.TabIndex = 37;
            seatload.Text = "Refresh Data";
            seatload.UseVisualStyleBackColor = false;
            seatload.Click += seatload_Click;
            // 
            // updateseat
            // 
            updateseat.BackColor = Color.MidnightBlue;
            updateseat.FlatAppearance.BorderSize = 0;
            updateseat.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updateseat.FlatStyle = FlatStyle.Flat;
            updateseat.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateseat.ForeColor = SystemColors.ButtonHighlight;
            updateseat.Location = new Point(659, 292);
            updateseat.Name = "updateseat";
            updateseat.Size = new Size(178, 72);
            updateseat.TabIndex = 36;
            updateseat.Text = "Update";
            updateseat.UseVisualStyleBackColor = false;
            updateseat.Click += updateseat_Click;
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(597, 198);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(115, 27);
            custidlabel.TabIndex = 35;
            custidlabel.Text = "Category";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(612, 117);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(85, 27);
            paymethlabel.TabIndex = 34;
            paymethlabel.Text = "Hall ID";
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(612, 37);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(93, 27);
            bookidlabel.TabIndex = 33;
            bookidlabel.Text = "Seat ID";
            // 
            // insertseat
            // 
            insertseat.BackColor = Color.MidnightBlue;
            insertseat.FlatAppearance.BorderSize = 0;
            insertseat.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertseat.FlatStyle = FlatStyle.Flat;
            insertseat.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertseat.ForeColor = SystemColors.ButtonHighlight;
            insertseat.Location = new Point(461, 292);
            insertseat.Name = "insertseat";
            insertseat.Size = new Size(178, 72);
            insertseat.TabIndex = 32;
            insertseat.Text = "Insert";
            insertseat.UseVisualStyleBackColor = false;
            insertseat.Click += insertseat_Click;
            // 
            // hallid
            // 
            hallid.Location = new Point(569, 147);
            hallid.Name = "hallid";
            hallid.Size = new Size(163, 27);
            hallid.TabIndex = 30;
            // 
            // seatid
            // 
            seatid.Location = new Point(569, 67);
            seatid.Name = "seatid";
            seatid.Size = new Size(163, 27);
            seatid.TabIndex = 29;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { seatIDDataGridViewTextBoxColumn, hallIDDataGridViewTextBoxColumn, categoryDataGridViewTextBoxColumn, hallDataGridViewTextBoxColumn });
            dataGridView1.DataSource = seatBindingSource;
            dataGridView1.Location = new Point(12, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(428, 299);
            dataGridView1.TabIndex = 39;
            // 
            // seatIDDataGridViewTextBoxColumn
            // 
            seatIDDataGridViewTextBoxColumn.DataPropertyName = "SeatID";
            seatIDDataGridViewTextBoxColumn.HeaderText = "SeatID";
            seatIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            seatIDDataGridViewTextBoxColumn.Name = "seatIDDataGridViewTextBoxColumn";
            seatIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // hallIDDataGridViewTextBoxColumn
            // 
            hallIDDataGridViewTextBoxColumn.DataPropertyName = "HallID";
            hallIDDataGridViewTextBoxColumn.HeaderText = "HallID";
            hallIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            hallIDDataGridViewTextBoxColumn.Name = "hallIDDataGridViewTextBoxColumn";
            hallIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // categoryDataGridViewTextBoxColumn
            // 
            categoryDataGridViewTextBoxColumn.DataPropertyName = "Category";
            categoryDataGridViewTextBoxColumn.HeaderText = "Category";
            categoryDataGridViewTextBoxColumn.MinimumWidth = 6;
            categoryDataGridViewTextBoxColumn.Name = "categoryDataGridViewTextBoxColumn";
            categoryDataGridViewTextBoxColumn.Width = 125;
            // 
            // hallDataGridViewTextBoxColumn
            // 
            hallDataGridViewTextBoxColumn.DataPropertyName = "Hall";
            hallDataGridViewTextBoxColumn.HeaderText = "Hall";
            hallDataGridViewTextBoxColumn.MinimumWidth = 6;
            hallDataGridViewTextBoxColumn.Name = "hallDataGridViewTextBoxColumn";
            hallDataGridViewTextBoxColumn.Width = 125;
            // 
            // seatBindingSource
            // 
            seatBindingSource.DataSource = typeof(Seat);
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Standard", "VIP" });
            comboBox1.Location = new Point(581, 228);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 40;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // SeatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(877, 450);
            Controls.Add(comboBox1);
            Controls.Add(dataGridView1);
            Controls.Add(seatdelete);
            Controls.Add(seatload);
            Controls.Add(updateseat);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(insertseat);
            Controls.Add(hallid);
            Controls.Add(seatid);
            Name = "SeatForm";
            Text = "SeatForm";
            Load += SeatForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)seatBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button seatdelete;
        private Button seatload;
        private Button updateseat;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button insertseat;
        private TextBox hallid;
        private TextBox seatid;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn seatIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hallIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hallDataGridViewTextBoxColumn;
        private BindingSource seatBindingSource;
        private ComboBox comboBox1;
    }
}