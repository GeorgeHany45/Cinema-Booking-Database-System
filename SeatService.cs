using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class SeatService
    {
        private readonly DatabaseHelper _dbHelper;

        public SeatService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Seat> GetSeatsFromDatabase()
        {
            List<Seat> seats = new List<Seat>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Seat";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var seat = new Seat
                            {
                                SeatID = reader.GetInt32(reader.GetOrdinal("SeatID")),
                                HallID = reader.GetInt32(reader.GetOrdinal("HallID")),
                                Category = reader.GetString(reader.GetOrdinal("Category"))
                            };

                            seats.Add(seat);
                        }
                    }
                }
            }

            return seats;
        }

        public void UpdateSeat(Seat seat)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Build the UPDATE query
            string query = "UPDATE Seat SET HallID = @HallID, Category = @Category WHERE SeatID = @SeatID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@HallID", seat.HallID);
                        cmd.Parameters.AddWithValue("@Category", seat.Category ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SeatID", seat.SeatID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Seat updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No seat found with the given ID.");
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
        public void DeleteSeat(int seatId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "DELETE FROM Ticket WHERE SeatID = @SeatID; " +
                           "DELETE FROM Seat WHERE SeatID = @SeatID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SeatID", seatId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Seat and related tickets deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting seat: {ex.Message}");
                }
            }
        }

    }
}
