using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MovieForm : Form
    {
        private readonly MovieService _movieService;
        public MovieForm()
        {
            InitializeComponent();
            _movieService = new MovieService();
        }

        private void loadmovie_Click(object sender, EventArgs e)
        {
            var movies = _movieService.GetMoviesFromDatabase();

            dataGridView1.DataSource = movies;
        }

        private void insertcust_Click(object sender, EventArgs e)
        {
            int movieID = int.Parse(movieid.Text);
            string tit = title.Text;
            string gen = comboBox1.SelectedItem.ToString();
            int dur = int.Parse(duration.Text);
            string rat = comboBox2.SelectedItem.ToString();
            string main = maincast.Text;
            int releaseDate = int.Parse(reldate.Text);

            // Insert data into the database
            InsertMovieData(movieID, tit, gen, dur, rat, main, releaseDate);
        }

        private void InsertMovieData(int movieID, string tit, string gen, int dur, string rat, string main, int releaseDate)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // use your DB connection string
            string query = "INSERT INTO Movie (MovieID, Title, Genre, Duration, Rating, MainCast, ReleaseDate) " +
                "VALUES (@MovieID, @Title, @Genre, @Duration, @Rating, @MainCast, @ReleaseDate)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MovieID", movieID);
                cmd.Parameters.AddWithValue("@Title", tit);
                cmd.Parameters.AddWithValue("@Genre", gen);
                cmd.Parameters.AddWithValue("@Duration", dur);
                cmd.Parameters.AddWithValue("@Rating", rat);
                cmd.Parameters.AddWithValue("@MainCast", main);
                cmd.Parameters.AddWithValue("@ReleaseDate", releaseDate);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Movie data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting data: {ex.Message}");
                }
            }
        }

        private void title_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            int movieID = int.Parse(movieid.Text);
            string titleText = title.Text;
            string genre = comboBox1.SelectedItem.ToString();
            int durationn = int.Parse(duration.Text);
            string rating = comboBox2.SelectedItem.ToString();
            string mainCast = maincast.Text;
            int releaseDate = int.Parse(reldate.Text);

            // Create an updated movie object
            var updatedMovie = new Movie
            {
                MovieID = movieID,
                Title = titleText,
                Genre = genre,
                Duration = durationn,
                Rating = rating,
                MainCast = mainCast,
                ReleaseDate = releaseDate
            };

            // Call the UpdateMovie method to update the selected movie in the database
            _movieService.UpdateMovie(updatedMovie);
        }

        private void deletemovie_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int movieID = Convert.ToInt32(selectedRow.Cells[0].Value);

                // Call the MovieService delete method
                _movieService.DeleteMovie(movieID);

                // Refresh the grid to show updated data
                var movies = _movieService.GetMoviesFromDatabase();
                dataGridView1.DataSource = movies;

                MessageBox.Show("Movie deleted successfully!");
            }
            else
            {
                MessageBox.Show("Please select a movie to delete.");
            }
        }
    }

}
