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
    public partial class SeatForm : Form
    {
        private readonly SeatService _seatservice;
        public SeatForm()
        {
            InitializeComponent();
            _seatservice = new SeatService();
        }

        private void seatload_Click(object sender, EventArgs e)
        {
            var seats = _seatservice.GetSeatsFromDatabase();
            dataGridView1.DataSource = seats;
        }

        private void insertseat_Click(object sender, EventArgs e)
        {
            int seatID = int.Parse(seatid.Text);
            int hallID = int.Parse(hallid.Text);
            string categor = comboBox1.SelectedItem.ToString();

            InsertSeatData(seatID, hallID, categor);
        }

        private void InsertSeatData(int seatID, int hallID, string categor)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "INSERT INTO Seat (SeatID, HallID, Category) VALUES (@SeatID, @HallID, @Category)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SeatID", seatID);
                cmd.Parameters.AddWithValue("@HallID", hallID);
                cmd.Parameters.AddWithValue("@Category", categor);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Seat inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting seat: {ex.Message}");
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void updateseat_Click(object sender, EventArgs e)
        {
            int seatID = int.Parse(seatid.Text);
            int hallID = int.Parse(hallid.Text);
            string category = comboBox1.SelectedItem.ToString();

            var updatedSeat = new Seat
            {
                SeatID = seatID,
                HallID = hallID,
                Category = category
            };

            _seatservice.UpdateSeat(updatedSeat);
        }

        private void seatdelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int stID = Convert.ToInt32(selectedRow.Cells[0].Value);

            _seatservice.DeleteSeat(stID);
        }

        private void SeatForm_Load(object sender, EventArgs e)
        {

        }
    }
}
