
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class BookingForm : Form
    {
        private readonly BookingService _bookingService;
        public BookingForm()
        {
            InitializeComponent();
            _bookingService = new BookingService();
            LoadSeatIds();
        }
        private void LoadSeatIds()
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            List<int> seatIds = new List<int>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT SeatID FROM Seat", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    seatIds.Add(reader.GetInt32(0));
                }
            }

            seatidcombo.DataSource = seatIds;
        }


        private void bookingload_Click(object sender, EventArgs e)
        {
            var bookings = _bookingService.GetBookingsFromDatabase();

            dataGridView1.DataSource = bookings;

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            int bookingID = int.Parse(bookid.Text);
            string paymentMethod = comboBox1.SelectedItem.ToString();
            int customerID = int.Parse(custid.Text);
            int showtimeID = int.Parse(shid.Text);
            int seatID = (int)seatidcombo.SelectedItem;

            var updatedBooking = new Booking
            {
                BookingID = bookingID,
                PaymentMethod = paymentMethod,
                CustomerID = customerID,
                ShowtimeID = showtimeID,
                SeatID = seatID
            };

            _bookingService.UpdateBooking(updatedBooking);
        }

        private void insertbook_Click(object sender, EventArgs e)
        {
            int bookingID = int.Parse(bookid.Text);
            string paymentMethod = comboBox1.SelectedItem.ToString();
            int customerID = int.Parse(custid.Text);
            int showtimeID = int.Parse(shid.Text);
            int seatID = (int)seatidcombo.SelectedItem;

            // Insert data into the database
            InsertBookingData(bookingID, paymentMethod, customerID, showtimeID, seatID);
        }
        private void InsertBookingData(int bookingID, string paymentMethod, int customerID, int showtimeID, int seatID)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // use your DB connection string
            string query = "INSERT INTO Booking (BookingID, PaymentMethod, CustomerID, ShowtimeID, SeatID) VALUES (@BookingID, @PaymentMethod, @CustomerID, @ShowtimeID, @SeatID)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                cmd.Parameters.AddWithValue("@SeatID", seatID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting data: {ex.Message}");
                }
            }
        }
        private void bookdelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int booID = Convert.ToInt32(selectedRow.Cells[0].Value);

            _bookingService.DeleteBooking(booID);
        }

        private void bookid_TextChanged(object sender, EventArgs e)
        {

        }

        private void paymentmethod_TextChanged(object sender, EventArgs e)
        {

        }

        private void custid_TextChanged(object sender, EventArgs e)
        {

        }

        private void shid_TextChanged(object sender, EventArgs e)
        {

        }

        private void bookidup_TextChanged(object sender, EventArgs e)
        {

        }

        private void paymethup_TextChanged(object sender, EventArgs e)
        {

        }

        private void custidup_TextChanged(object sender, EventArgs e)
        {

        }

        private void showidup_TextChanged(object sender, EventArgs e)
        {

        }

        private void BookingForm_Load(object sender, EventArgs e)
        {

        }

        private void custidlabel_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
