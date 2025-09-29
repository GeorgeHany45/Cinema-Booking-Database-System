using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void customer_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.Show();
        }

        private void booking_Click(object sender, EventArgs e)
        {
            BookingForm bookingForm = new BookingForm();
            bookingForm.Show();
        }

        private void movie_Click(object sender, EventArgs e)
        {
            MovieForm movieForm = new MovieForm();
            movieForm.Show();
        }

        private void showtime_Click(object sender, EventArgs e)
        {
            ShowtimeForm showtimeForm = new ShowtimeForm();
            showtimeForm.Show();
        }

        private void ticket_Click(object sender, EventArgs e)
        {
            TicketForm ticketForm = new TicketForm();
            ticketForm.Show();
        }

        private void hall_Click(object sender, EventArgs e)
        {
            HallForm hallForm = new HallForm();
            hallForm.Show();
        }

        private void seat_Click(object sender, EventArgs e)
        {
            SeatForm seatForm = new SeatForm();
            seatForm.Show();
        }
    }
}
