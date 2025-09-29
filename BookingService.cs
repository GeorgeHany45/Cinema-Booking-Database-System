using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class BookingService
    {
        private readonly DatabaseHelper _dbHelper;

        public BookingService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Booking> GetBookingsFromDatabase()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Booking";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var booking = new Booking
                            {
                                BookingID = reader.GetInt32(reader.GetOrdinal("BookingID")),
                                PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                                CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                ShowtimeID = reader.GetInt32(reader.GetOrdinal("ShowtimeID")),
                                SeatID = reader.IsDBNull(reader.GetOrdinal("SeatID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("SeatID"))
                            };

                            bookings.Add(booking);
                        }
                    }
                }
            }

            return bookings;
        }

        public void UpdateBooking(Booking booking)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Build the UPDATE query
            StringBuilder query = new StringBuilder("UPDATE Booking SET ");
            query.Append("PaymentMethod = @PaymentMethod, ");
            query.Append("CustomerID = @CustomerID, ");
            query.Append("ShowtimeID = @ShowtimeID, ");
            query.Append("SeatID = @SeatID ");
            query.Append("WHERE BookingID = @BookingID");
            

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query.ToString(), conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@PaymentMethod", booking.PaymentMethod ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CustomerID", booking.CustomerID);
                        cmd.Parameters.AddWithValue("@ShowtimeID", booking.ShowtimeID);
                        cmd.Parameters.AddWithValue("@BookingID", booking.BookingID);
                        cmd.Parameters.AddWithValue("@SeatID", booking.SeatID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No booking found with the given ID.");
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

        public void DeleteBooking(int bookingId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "DELETE FROM Ticket WHERE BookingID = @BookingID; " +
                           "DELETE FROM Booking WHERE BookingID = @BookingID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Booking and related tickets deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting booking: {ex.Message}");
                }
            }
        }

    }
}
