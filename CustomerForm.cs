using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService _customerService;
        int custID;
        public CustomerForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void customerload_Click(object sender, EventArgs e)
        {
            var customers = _customerService.GetCustomersFromDatabase();

            dataGridView1.DataSource = customers;
        }

        private void bookid_TextChanged(object sender, EventArgs e)
        {

        }

        private void bookidlabel_Click(object sender, EventArgs e)
        {

        }

        private void shidlabel_Click(object sender, EventArgs e)
        {

        }

        private void insertcust_Click(object sender, EventArgs e)
        {
            int customerID = int.Parse(customid.Text);
            string firstname = fname.Text;
            string lname = lastname.Text;
            string em = email.Text;
            string num = phone.Text;
            int agge = int.Parse(age.Text);
            // Insert data into the database
            InsertCustomerData(customerID, firstname, lname, em, num, agge);
        }

        private void InsertCustomerData(int customerID, string firstname, string lname, string em, string num, int agge)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // use your DB connection string
            string query = "INSERT INTO Customer (CustomerID, FirstName,LastName, Email, PhoneNumber, Age) " +
                "VALUES (@CustomerID, @FirstName, @LastName, @Email, @PhoneNumber, @Age )";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@FirstName", firstname);
                cmd.Parameters.AddWithValue("@LastName", lname);
                cmd.Parameters.AddWithValue("@Email", em);
                cmd.Parameters.AddWithValue("@PhoneNumber", num);
                cmd.Parameters.AddWithValue("@Age", agge);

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

        private void fname_TextChanged(object sender, EventArgs e)
        {

        }

        private void updatebutton_Click(object sender, EventArgs e)
        {


            // Get the values from the input fields
            int customerID = int.Parse(customid.Text);
            string first = fname.Text;
            string lname = lastname.Text;
            string em = email.Text;
            string phon = phone.Text;
            int agge = string.IsNullOrEmpty(age.Text) ? 0 : int.Parse(age.Text); // Handle empty age field

            // Create an updated customer object
            var updatedCustomer = new Customer
            {
                CustomerID = customerID,
                FirstName = first,
                LastName = lname,
                Email = em,
                PhoneNumber = phon,
                Age = agge
            };

            // Call the UpdateCustomer method to update the selected customer in the database
            _customerService.UpdateCustomer(updatedCustomer);
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected row (first row selected)
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int cusID = Convert.ToInt32(selectedRow.Cells[0].Value);

                _customerService.DeleteCustomer(cusID);
            }
            else
            {
                // Notify user if no row is selected
                MessageBox.Show("Please select a customer to delete.");
            }
        }
    }
}
