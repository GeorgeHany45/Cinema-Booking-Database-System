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
    public partial class HallForm : Form
    {
        private readonly HallService _hallService;
        public HallForm()
        {
            InitializeComponent();
            _hallService = new HallService();
        }

        private void HallForm_Load(object sender, EventArgs e)
        {

        }

        private void paymethlabel_Click(object sender, EventArgs e)
        {

        }

        private void hallload_Click(object sender, EventArgs e)
        {
            var halls = _hallService.GetHallsFromDatabase();
            dataGridView1.DataSource = halls;
        }

        private void insertbook_Click(object sender, EventArgs e)
        {
            int hallID = int.Parse(hallid.Text);
            string name = hallname.Text;
            int capacity = int.Parse(cap.Text);

            // Insert data into the database
            InsertHallData(hallID, name, capacity);
        }

        private void InsertHallData(int hallID, string name, int capacity)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // use your DB connection string
            string query = "INSERT INTO Hall (HallID, Name, Capacity) " +
                "VALUES (@HallID, @Name, @Capacity)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HallID", hallID);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Capacity", capacity);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hall data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting data: {ex.Message}");
                }
            }
        }

        private void updatehall_Click(object sender, EventArgs e)
        {
            int hallID = int.Parse(hallid.Text);
            string name = hallname.Text;
            int capacity = int.Parse(cap.Text);

            var updatedHall = new Hall
            {
                HallID = hallID,
                Name = name,
                Capacity = capacity
            };
            _hallService.UpdateHall(updatedHall);
        }

        private void halldelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int hID = Convert.ToInt32(selectedRow.Cells[0].Value);

            _hallService.DeleteHall(hID);
        }
    }
}
