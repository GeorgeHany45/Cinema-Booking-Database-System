using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class HallService
    {
        private readonly DatabaseHelper _dbHelper;

        public HallService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Hall> GetHallsFromDatabase()
        {
            List<Hall> halls = new List<Hall>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Hall";  // Adjust as needed
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var hall = new Hall
                            {
                                HallID = reader.GetInt32(reader.GetOrdinal("HallID")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Capacity = reader.GetInt32(reader.GetOrdinal("Capacity"))
                            };

                            halls.Add(hall);
                        }
                    }
                }
            }

            return halls;
        }
        public void UpdateHall(Hall hall)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Update query
            string query = "UPDATE Hall SET Name = @Name, Capacity = @Capacity WHERE HallID = @HallID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@Name", hall.Name);
                        cmd.Parameters.AddWithValue("@Capacity", hall.Capacity);
                        cmd.Parameters.AddWithValue("@HallID", hall.HallID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Hall updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No hall found with the given ID.");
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

        public void DeleteHall(int hallId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "DELETE FROM Seat WHERE HallID = @HallID; " +
                           "DELETE FROM Showtime WHERE HallID = @HallID; " +
                           "DELETE FROM Hall WHERE HallID = @HallID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HallID", hallId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hall and related seats/showtimes deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting hall: {ex.Message}");
                }
            }
        }


    }
}
