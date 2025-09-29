using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class ShowtimeService
    {
        private readonly DatabaseHelper _dbHelper;

        public ShowtimeService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Showtime> GetShowtimesFromDatabase()
        {
            List<Showtime> showtimes = new List<Showtime>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Showtime"; 
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var showtime = new Showtime
                            {
                                ShowtimeID = reader.GetInt32(reader.GetOrdinal("ShowtimeID")),
                                MovieID = reader.GetInt32(reader.GetOrdinal("MovieID")),
                                HallID = reader.GetInt32(reader.GetOrdinal("HallID")),
                                StartTime=reader.GetDateTime(reader.GetOrdinal("StartTime")),
                                EndTime=reader.GetDateTime(reader.GetOrdinal("EndTime"))

                            };

                            showtimes.Add(showtime);
                        }
                    }
                }
            }

            return showtimes;
        }

        public void UpdateShowtime(Showtime showtime)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Update query
            string query = "UPDATE Showtime SET MovieID = @MovieID, HallID = @HallID, StartTime = @StartTime, EndTime = @EndTime WHERE ShowtimeID = @ShowtimeID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@MovieID", showtime.MovieID);
                        cmd.Parameters.AddWithValue("@HallID", showtime.HallID);
                        cmd.Parameters.AddWithValue("@StartTime", showtime.StartTime);
                        cmd.Parameters.AddWithValue("@EndTime", showtime.EndTime);
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtime.ShowtimeID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Showtime updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No showtime found with the given ID.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL error occurred: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
        public void DeleteShowtime(int showtimeId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // Replace with your actual connection string
            string query = "DELETE FROM Ticket WHERE ShowtimeID = @ShowtimeID; " +
                           "DELETE FROM Booking WHERE ShowtimeID = @ShowtimeID; " +
                           "DELETE FROM Showtime WHERE ShowtimeID = @ShowtimeID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Showtime and related tickets/bookings deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting showtime: {ex.Message}");
                }
            }
        }

    }
}
