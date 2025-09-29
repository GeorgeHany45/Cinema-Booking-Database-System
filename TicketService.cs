using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class TicketService
    {
        private readonly DatabaseHelper _dbHelper;

        public TicketService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Ticket> GetTicketsFromDatabase()
        {
            List<Ticket> tickets = new List<Ticket>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Ticket";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var ticket = new Ticket
                            {
                                TicketID = reader.GetInt32(reader.GetOrdinal("TicketID")),
                                BookingID = reader.GetInt32(reader.GetOrdinal("BookingID")),
                                SeatID = reader.GetInt32(reader.GetOrdinal("SeatID")),
                                ShowtimeID = reader.GetInt32(reader.GetOrdinal("ShowtimeID")),
                                Price = reader.GetDecimal(reader.GetOrdinal("Price"))
                            };

                            tickets.Add(ticket);
                        }
                    }
                }
            }

            return tickets;
        }

        public void UpdateTicket(Ticket ticket)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Update query
            string query = "UPDATE Ticket SET BookingID = @BookingID, SeatID = @SeatID, ShowtimeID = @ShowtimeID, Price = @Price WHERE TicketID = @TicketID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters for all fields
                        cmd.Parameters.AddWithValue("@BookingID", ticket.BookingID);
                        cmd.Parameters.AddWithValue("@SeatID", ticket.SeatID);
                        cmd.Parameters.AddWithValue("@ShowtimeID", ticket.ShowtimeID);
                        cmd.Parameters.AddWithValue("@Price", ticket.Price);
                        cmd.Parameters.AddWithValue("@TicketID", ticket.TicketID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Ticket updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No ticket found with the given ID.");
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
        public void DeleteTicket(int ticketId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "DELETE FROM Ticket WHERE TicketID = @TicketID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketID", ticketId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Ticket deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting ticket: {ex.Message}");
                }
            }
        }

    }
}
