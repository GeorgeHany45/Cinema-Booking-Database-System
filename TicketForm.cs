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

    public partial class TicketForm : Form
    {
        private readonly TicketService _ticketservice;
        public TicketForm()
        {
            InitializeComponent();
            _ticketservice = new TicketService();
        }

        private void TicketForm_Load(object sender, EventArgs e)
        {

        }

        private void ticketload_Click(object sender, EventArgs e)
        {
            var tickets = _ticketservice.GetTicketsFromDatabase();
            dataGridView1.DataSource = tickets;
        }

        private void insertticket_Click(object sender, EventArgs e)
        {
            int ticketID = int.Parse(ticketid.Text);
            int bookingID = int.Parse(bookingid.Text);
            int seatID = int.Parse(seatid.Text);
            int showtimeID = int.Parse(showid.Text);
            decimal price = decimal.Parse(pricet.Text);

            InsertTicketData(ticketID, bookingID, seatID, showtimeID, price);
        }

        private void InsertTicketData(int ticketID, int bookingID, int seatID, int showtimeID, decimal price)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "INSERT INTO Ticket (TicketID, BookingID, SeatID, ShowtimeID, Price) VALUES (@TicketID, @BookingID, @SeatID, @ShowtimeID, @Price)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketID", ticketID);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                cmd.Parameters.AddWithValue("@SeatID", seatID);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                cmd.Parameters.AddWithValue("@Price", price);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Ticket inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting ticket: {ex.Message}");
                }
            }
        }

        private void updateticket_Click(object sender, EventArgs e)
        {
            int ticketID = int.Parse(ticketid.Text);
            int bookingID = int.Parse(bookingid.Text);
            int seatID = int.Parse(seatid.Text);
            int showtimeID = int.Parse(showid.Text);
            decimal price = decimal.Parse(pricet.Text);

            var updatedTicket = new Ticket
            {
                TicketID = ticketID,
                BookingID = bookingID,
                SeatID = seatID,
                ShowtimeID = showtimeID,
                Price = price
            };

            _ticketservice.UpdateTicket(updatedTicket);
        }

        private void ticketdelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int delID = Convert.ToInt32(selectedRow.Cells[0].Value);

            _ticketservice.DeleteTicket(delID);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
