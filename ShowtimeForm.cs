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
    public partial class ShowtimeForm : Form
    {
        private readonly ShowtimeService _showtimeservice;
        public ShowtimeForm()
        {
            InitializeComponent();
            _showtimeservice = new ShowtimeService();
        }

        private void bookidlabel_Click(object sender, EventArgs e)
        {

        }

        private void showload_Click(object sender, EventArgs e)
        {
            var showtimes = _showtimeservice.GetShowtimesFromDatabase();
            dataGridView1.DataSource = showtimes;
        }

        private void insertshow_Click(object sender, EventArgs e)
        {
            int showtimeID = int.Parse(showid.Text);
            int movieID = int.Parse(movieid.Text);
            int hallID = int.Parse(hallid.Text);
            DateTime startTime = starttime.Value;
            DateTime endTime = endtime.Value;

            // Insert data into the database
            InsertShowtimeData(showtimeID, movieID, hallID, startTime, endTime);
        }

        private void InsertShowtimeData(int showtimeID, int movieID, int hallID, DateTime startTime, DateTime endTime)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // use your DB connection string
            string query = "INSERT INTO Showtime (ShowtimeID, MovieID, HallID, StartTime, EndTime) " +
                "VALUES (@ShowtimeID, @MovieID, @HallID, @StartTime, @EndTime)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                cmd.Parameters.AddWithValue("@MovieID", movieID);
                cmd.Parameters.AddWithValue("@HallID", hallID);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);


                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Showtime data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting data: {ex.Message}");
                }
            }
        }

        private void updateshow_Click(object sender, EventArgs e)
        {
            int showtimeID = int.Parse(showid.Text);
            int movieID = int.Parse(movieid.Text);
            int hallID = int.Parse(hallid.Text);
            DateTime startTime = starttime.Value;
            DateTime endTime = endtime.Value;

            var updatedShowtime = new Showtime
            {
                ShowtimeID = showtimeID,
                MovieID = movieID,
                HallID = hallID,
                StartTime = startTime,
                EndTime = endTime
            };

            _showtimeservice.UpdateShowtime(updatedShowtime);
        }

        private void showdelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int shoID = Convert.ToInt32(selectedRow.Cells[0].Value);

            _showtimeservice.DeleteShowtime(shoID);
        }
    }
}
