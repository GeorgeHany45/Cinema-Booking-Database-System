namespace WinFormsApp1
{
    partial class HallForm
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
            hallIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            capacityDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hallBindingSource = new BindingSource(components);
            updatehall = new Button();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            insertbook = new Button();
            cap = new TextBox();
            hallname = new TextBox();
            hallid = new TextBox();
            hallload = new Button();
            halldelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hallBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { hallIDDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, capacityDataGridViewTextBoxColumn });
            dataGridView1.DataSource = hallBindingSource;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(427, 296);
            dataGridView1.TabIndex = 0;
            // 
            // hallIDDataGridViewTextBoxColumn
            // 
            hallIDDataGridViewTextBoxColumn.DataPropertyName = "HallID";
            hallIDDataGridViewTextBoxColumn.HeaderText = "HallID";
            hallIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            hallIDDataGridViewTextBoxColumn.Name = "hallIDDataGridViewTextBoxColumn";
            hallIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.Width = 125;
            // 
            // capacityDataGridViewTextBoxColumn
            // 
            capacityDataGridViewTextBoxColumn.DataPropertyName = "Capacity";
            capacityDataGridViewTextBoxColumn.HeaderText = "Capacity";
            capacityDataGridViewTextBoxColumn.MinimumWidth = 6;
            capacityDataGridViewTextBoxColumn.Name = "capacityDataGridViewTextBoxColumn";
            capacityDataGridViewTextBoxColumn.Width = 125;
            // 
            // hallBindingSource
            // 
            hallBindingSource.DataSource = typeof(Hall);
            // 
            // updatehall
            // 
            updatehall.BackColor = Color.MidnightBlue;
            updatehall.FlatAppearance.BorderSize = 0;
            updatehall.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updatehall.FlatStyle = FlatStyle.Flat;
            updatehall.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updatehall.ForeColor = SystemColors.ButtonHighlight;
            updatehall.Location = new Point(646, 289);
            updatehall.Name = "updatehall";
            updatehall.Size = new Size(178, 72);
            updatehall.TabIndex = 26;
            updatehall.Text = "Update";
            updatehall.UseVisualStyleBackColor = false;
            updatehall.Click += updatehall_Click;
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(584, 195);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(111, 27);
            custidlabel.TabIndex = 24;
            custidlabel.Text = "Capacity";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(569, 114);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(126, 27);
            paymethlabel.TabIndex = 23;
            paymethlabel.Text = "Hall Name";
            paymethlabel.Click += paymethlabel_Click;
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(599, 34);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(85, 27);
            bookidlabel.TabIndex = 22;
            bookidlabel.Text = "Hall ID";
            // 
            // insertbook
            // 
            insertbook.BackColor = Color.MidnightBlue;
            insertbook.FlatAppearance.BorderSize = 0;
            insertbook.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertbook.FlatStyle = FlatStyle.Flat;
            insertbook.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertbook.ForeColor = SystemColors.ButtonHighlight;
            insertbook.Location = new Point(448, 289);
            insertbook.Name = "insertbook";
            insertbook.Size = new Size(178, 72);
            insertbook.TabIndex = 21;
            insertbook.Text = "Insert";
            insertbook.UseVisualStyleBackColor = false;
            insertbook.Click += insertbook_Click;
            // 
            // cap
            // 
            cap.Location = new Point(556, 225);
            cap.Name = "cap";
            cap.Size = new Size(163, 27);
            cap.TabIndex = 19;
            // 
            // hallname
            // 
            hallname.Location = new Point(556, 144);
            hallname.Name = "hallname";
            hallname.Size = new Size(163, 27);
            hallname.TabIndex = 18;
            // 
            // hallid
            // 
            hallid.Location = new Point(556, 64);
            hallid.Name = "hallid";
            hallid.Size = new Size(163, 27);
            hallid.TabIndex = 17;
            // 
            // hallload
            // 
            hallload.BackColor = Color.MidnightBlue;
            hallload.FlatAppearance.BorderSize = 0;
            hallload.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            hallload.FlatStyle = FlatStyle.Flat;
            hallload.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hallload.ForeColor = SystemColors.ButtonHighlight;
            hallload.Location = new Point(12, 342);
            hallload.Name = "hallload";
            hallload.Size = new Size(178, 72);
            hallload.TabIndex = 27;
            hallload.Text = "Refresh Data";
            hallload.UseVisualStyleBackColor = false;
            hallload.Click += hallload_Click;
            // 
            // halldelete
            // 
            halldelete.BackColor = Color.MidnightBlue;
            halldelete.FlatAppearance.BorderSize = 0;
            halldelete.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            halldelete.FlatStyle = FlatStyle.Flat;
            halldelete.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            halldelete.ForeColor = SystemColors.ButtonHighlight;
            halldelete.Location = new Point(238, 342);
            halldelete.Name = "halldelete";
            halldelete.Size = new Size(178, 72);
            halldelete.TabIndex = 28;
            halldelete.Text = "Delete";
            halldelete.UseVisualStyleBackColor = false;
            halldelete.Click += halldelete_Click;
            // 
            // HallForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(836, 450);
            Controls.Add(halldelete);
            Controls.Add(hallload);
            Controls.Add(updatehall);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(insertbook);
            Controls.Add(cap);
            Controls.Add(hallname);
            Controls.Add(hallid);
            Controls.Add(dataGridView1);
            Name = "HallForm";
            Text = "HallForm";
            Load += HallForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)hallBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn hallIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn capacityDataGridViewTextBoxColumn;
        private BindingSource hallBindingSource;
        private Button updatehall;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button insertbook;
        private TextBox cap;
        private TextBox hallname;
        private TextBox hallid;
        private Button hallload;
        private Button halldelete;
    }
}