namespace WinFormsApp1
{
    partial class MovieForm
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
            label2 = new Label();
            label3 = new Label();
            updatebutton = new Button();
            title = new TextBox();
            shidlabel = new Label();
            custidlabel = new Label();
            paymethlabel = new Label();
            bookidlabel = new Label();
            insertcust = new Button();
            maincast = new TextBox();
            duration = new TextBox();
            movieid = new TextBox();
            dataGridView1 = new DataGridView();
            movieIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            titleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            genreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            durationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ratingDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mainCastDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            releaseDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            movieBindingSource = new BindingSource(components);
            label1 = new Label();
            reldate = new TextBox();
            deletemovie = new Button();
            loadmovie = new Button();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)movieBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(321, 517);
            label2.Name = "label2";
            label2.Size = new Size(82, 27);
            label2.TabIndex = 51;
            label2.Text = "Genre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(84, 601);
            label3.Name = "label3";
            label3.Size = new Size(60, 27);
            label3.TabIndex = 50;
            label3.Text = "Title";
            // 
            // updatebutton
            // 
            updatebutton.BackColor = Color.MidnightBlue;
            updatebutton.FlatAppearance.BorderSize = 0;
            updatebutton.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            updatebutton.FlatStyle = FlatStyle.Flat;
            updatebutton.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updatebutton.ForeColor = SystemColors.ButtonHighlight;
            updatebutton.Location = new Point(982, 575);
            updatebutton.Name = "updatebutton";
            updatebutton.Size = new Size(178, 72);
            updatebutton.TabIndex = 49;
            updatebutton.Text = "Update";
            updatebutton.UseVisualStyleBackColor = false;
            updatebutton.Click += updatebutton_Click;
            // 
            // title
            // 
            title.Location = new Point(32, 631);
            title.Name = "title";
            title.Size = new Size(163, 27);
            title.TabIndex = 47;
            title.TextChanged += title_TextChanged;
            // 
            // shidlabel
            // 
            shidlabel.AutoSize = true;
            shidlabel.BackColor = Color.Transparent;
            shidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shidlabel.ForeColor = Color.MidnightBlue;
            shidlabel.Location = new Point(530, 601);
            shidlabel.Name = "shidlabel";
            shidlabel.Size = new Size(122, 27);
            shidlabel.TabIndex = 46;
            shidlabel.Text = "Main Cast";
            // 
            // custidlabel
            // 
            custidlabel.AutoSize = true;
            custidlabel.BackColor = Color.Transparent;
            custidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            custidlabel.ForeColor = Color.MidnightBlue;
            custidlabel.Location = new Point(554, 517);
            custidlabel.Name = "custidlabel";
            custidlabel.Size = new Size(85, 27);
            custidlabel.TabIndex = 45;
            custidlabel.Text = "Rating";
            // 
            // paymethlabel
            // 
            paymethlabel.AutoSize = true;
            paymethlabel.BackColor = Color.Transparent;
            paymethlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paymethlabel.ForeColor = Color.MidnightBlue;
            paymethlabel.Location = new Point(307, 601);
            paymethlabel.Name = "paymethlabel";
            paymethlabel.Size = new Size(109, 27);
            paymethlabel.TabIndex = 44;
            paymethlabel.Text = "Duration";
            // 
            // bookidlabel
            // 
            bookidlabel.AutoSize = true;
            bookidlabel.BackColor = Color.Transparent;
            bookidlabel.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookidlabel.ForeColor = Color.MidnightBlue;
            bookidlabel.Location = new Point(64, 517);
            bookidlabel.Name = "bookidlabel";
            bookidlabel.Size = new Size(107, 27);
            bookidlabel.TabIndex = 43;
            bookidlabel.Text = "Movie ID";
            // 
            // insertcust
            // 
            insertcust.BackColor = Color.MidnightBlue;
            insertcust.FlatAppearance.BorderSize = 0;
            insertcust.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            insertcust.FlatStyle = FlatStyle.Flat;
            insertcust.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insertcust.ForeColor = SystemColors.ButtonHighlight;
            insertcust.Location = new Point(982, 484);
            insertcust.Name = "insertcust";
            insertcust.Size = new Size(178, 72);
            insertcust.TabIndex = 42;
            insertcust.Text = "Insert";
            insertcust.UseVisualStyleBackColor = false;
            insertcust.Click += insertcust_Click;
            // 
            // maincast
            // 
            maincast.Location = new Point(507, 631);
            maincast.Name = "maincast";
            maincast.Size = new Size(163, 27);
            maincast.TabIndex = 41;
            // 
            // duration
            // 
            duration.Location = new Point(277, 631);
            duration.Name = "duration";
            duration.Size = new Size(163, 27);
            duration.TabIndex = 39;
            // 
            // movieid
            // 
            movieid.Location = new Point(34, 547);
            movieid.Name = "movieid";
            movieid.Size = new Size(163, 27);
            movieid.TabIndex = 38;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { movieIDDataGridViewTextBoxColumn, titleDataGridViewTextBoxColumn, genreDataGridViewTextBoxColumn, durationDataGridViewTextBoxColumn, ratingDataGridViewTextBoxColumn, mainCastDataGridViewTextBoxColumn, releaseDateDataGridViewTextBoxColumn });
            dataGridView1.DataSource = movieBindingSource;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(920, 482);
            dataGridView1.TabIndex = 52;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // movieIDDataGridViewTextBoxColumn
            // 
            movieIDDataGridViewTextBoxColumn.DataPropertyName = "MovieID";
            movieIDDataGridViewTextBoxColumn.HeaderText = "MovieID";
            movieIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            movieIDDataGridViewTextBoxColumn.Name = "movieIDDataGridViewTextBoxColumn";
            movieIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            titleDataGridViewTextBoxColumn.HeaderText = "Title";
            titleDataGridViewTextBoxColumn.MinimumWidth = 6;
            titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            titleDataGridViewTextBoxColumn.Width = 125;
            // 
            // genreDataGridViewTextBoxColumn
            // 
            genreDataGridViewTextBoxColumn.DataPropertyName = "Genre";
            genreDataGridViewTextBoxColumn.HeaderText = "Genre";
            genreDataGridViewTextBoxColumn.MinimumWidth = 6;
            genreDataGridViewTextBoxColumn.Name = "genreDataGridViewTextBoxColumn";
            genreDataGridViewTextBoxColumn.Width = 125;
            // 
            // durationDataGridViewTextBoxColumn
            // 
            durationDataGridViewTextBoxColumn.DataPropertyName = "Duration";
            durationDataGridViewTextBoxColumn.HeaderText = "Duration";
            durationDataGridViewTextBoxColumn.MinimumWidth = 6;
            durationDataGridViewTextBoxColumn.Name = "durationDataGridViewTextBoxColumn";
            durationDataGridViewTextBoxColumn.Width = 125;
            // 
            // ratingDataGridViewTextBoxColumn
            // 
            ratingDataGridViewTextBoxColumn.DataPropertyName = "Rating";
            ratingDataGridViewTextBoxColumn.HeaderText = "Rating";
            ratingDataGridViewTextBoxColumn.MinimumWidth = 6;
            ratingDataGridViewTextBoxColumn.Name = "ratingDataGridViewTextBoxColumn";
            ratingDataGridViewTextBoxColumn.Width = 125;
            // 
            // mainCastDataGridViewTextBoxColumn
            // 
            mainCastDataGridViewTextBoxColumn.DataPropertyName = "MainCast";
            mainCastDataGridViewTextBoxColumn.HeaderText = "MainCast";
            mainCastDataGridViewTextBoxColumn.MinimumWidth = 6;
            mainCastDataGridViewTextBoxColumn.Name = "mainCastDataGridViewTextBoxColumn";
            mainCastDataGridViewTextBoxColumn.Width = 125;
            // 
            // releaseDateDataGridViewTextBoxColumn
            // 
            releaseDateDataGridViewTextBoxColumn.DataPropertyName = "ReleaseDate";
            releaseDateDataGridViewTextBoxColumn.HeaderText = "ReleaseDate";
            releaseDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            releaseDateDataGridViewTextBoxColumn.Name = "releaseDateDataGridViewTextBoxColumn";
            releaseDateDataGridViewTextBoxColumn.Width = 125;
            // 
            // movieBindingSource
            // 
            movieBindingSource.DataSource = typeof(Movie);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(719, 571);
            label1.Name = "label1";
            label1.Size = new Size(161, 27);
            label1.TabIndex = 54;
            label1.Text = "Release Year";
            // 
            // reldate
            // 
            reldate.Location = new Point(717, 601);
            reldate.Name = "reldate";
            reldate.Size = new Size(163, 27);
            reldate.TabIndex = 53;
            // 
            // deletemovie
            // 
            deletemovie.BackColor = Color.MidnightBlue;
            deletemovie.FlatAppearance.BorderSize = 0;
            deletemovie.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            deletemovie.FlatStyle = FlatStyle.Flat;
            deletemovie.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deletemovie.ForeColor = SystemColors.ButtonHighlight;
            deletemovie.Location = new Point(982, 235);
            deletemovie.Name = "deletemovie";
            deletemovie.Size = new Size(178, 72);
            deletemovie.TabIndex = 56;
            deletemovie.Text = "Delete";
            deletemovie.UseVisualStyleBackColor = false;
            deletemovie.Click += deletemovie_Click;
            // 
            // loadmovie
            // 
            loadmovie.BackColor = Color.MidnightBlue;
            loadmovie.FlatAppearance.BorderSize = 0;
            loadmovie.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            loadmovie.FlatStyle = FlatStyle.Flat;
            loadmovie.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loadmovie.ForeColor = SystemColors.ButtonHighlight;
            loadmovie.Location = new Point(982, 75);
            loadmovie.Name = "loadmovie";
            loadmovie.Size = new Size(178, 72);
            loadmovie.TabIndex = 55;
            loadmovie.Text = "Refresh Data";
            loadmovie.UseVisualStyleBackColor = false;
            loadmovie.Click += loadmovie_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Action", "Adventure", "Animation", "Comedy", "Drama", "Fantasy", "Horror", "Musical", "Mystery", "Romance", "SciFi", "Thriller", "War" });
            comboBox1.Location = new Point(289, 547);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 57;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "G", "PG", "PG-12", "PG-13", "R16", "R18" });
            comboBox2.Location = new Point(519, 546);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 58;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // MovieForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cinemabg2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1220, 672);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(deletemovie);
            Controls.Add(loadmovie);
            Controls.Add(label1);
            Controls.Add(reldate);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(updatebutton);
            Controls.Add(title);
            Controls.Add(shidlabel);
            Controls.Add(custidlabel);
            Controls.Add(paymethlabel);
            Controls.Add(bookidlabel);
            Controls.Add(insertcust);
            Controls.Add(maincast);
            Controls.Add(duration);
            Controls.Add(movieid);
            Name = "MovieForm";
            Text = "MovieForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)movieBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label3;
        private Button updatebutton;
        private TextBox title;
        private Label shidlabel;
        private Label custidlabel;
        private Label paymethlabel;
        private Label bookidlabel;
        private Button insertcust;
        private TextBox maincast;
        private TextBox duration;
        private TextBox movieid;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn movieIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn genreDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn durationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ratingDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mainCastDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn releaseDateDataGridViewTextBoxColumn;
        private BindingSource movieBindingSource;
        private Label label1;
        private TextBox reldate;
        private Button deletemovie;
        private Button loadmovie;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
    }
}