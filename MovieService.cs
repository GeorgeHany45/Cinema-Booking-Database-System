using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class MovieService
    {
        private readonly DatabaseHelper _dbHelper;

        public MovieService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Movie> GetMoviesFromDatabase()
        {
            List<Movie> movies = new List<Movie>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Movie";  // Adjust as needed
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var movie = new Movie
                            {
                                MovieID = reader.GetInt32(reader.GetOrdinal("MovieID")),
                                Title = reader.GetString(reader.GetOrdinal("Title")),
                                Genre = reader.GetString(reader.GetOrdinal("Genre")),
                                Duration = reader.GetInt32(reader.GetOrdinal("Duration")),
                                Rating = reader.GetString(reader.GetOrdinal("Rating")),
                                MainCast = reader.GetString(reader.GetOrdinal("MainCast")),
                                ReleaseDate = reader.GetInt32(reader.GetOrdinal("ReleaseDate"))
                            };

                            movies.Add(movie);
                        }
                    }
                }
            }

            return movies;
        }

        public void UpdateMovie(Movie movie)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Build the UPDATE query
            StringBuilder query = new StringBuilder("UPDATE Movie SET ");
            query.Append("Title = @Title, ");
            query.Append("Genre = @Genre, ");
            query.Append("Duration = @Duration, ");
            query.Append("Rating = @Rating, ");
            query.Append("MainCast = @MainCast, ");
            query.Append("ReleaseDate = @ReleaseDate ");
            query.Append("WHERE MovieID = @MovieID");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query.ToString(), conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@Title", movie.Title ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Genre", movie.Genre ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Duration", movie.Duration > 0 ? (object)movie.Duration : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Rating", movie.Rating ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MainCast", movie.MainCast ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReleaseDate", movie.ReleaseDate > 0 ? (object)movie.ReleaseDate : DBNull.Value);
                        cmd.Parameters.AddWithValue("@MovieID", movie.MovieID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Movie updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No movie found with the given ID.");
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

        public void DeleteMovie(int movieID)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Open the connection
                conn.Open();

                // Begin a transaction to ensure both deletes happen together
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Step 1: Delete associated showtimes first
                        string deleteShowtimeQuery = "DELETE FROM Showtime WHERE MovieID = @MovieID";
                        using (SqlCommand cmd = new SqlCommand(deleteShowtimeQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MovieID", movieID);
                            cmd.ExecuteNonQuery();
                        }

                        // Step 2: Now delete the movie
                        string deleteMovieQuery = "DELETE FROM Movie WHERE MovieID = @MovieID";
                        using (SqlCommand cmd = new SqlCommand(deleteMovieQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MovieID", movieID);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit the transaction
                        transaction.Commit();

                        MessageBox.Show("Movie and associated showtimes deleted successfully!");
                    }
                    catch (Exception ex)
                    {
                        // If something goes wrong, rollback the transaction
                        transaction.Rollback();
                        MessageBox.Show($"Error deleting movie: {ex.Message}");
                    }
                }
            }
        }


    }
}