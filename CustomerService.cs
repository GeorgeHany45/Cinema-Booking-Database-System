using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class CustomerService
    {
        private readonly DatabaseHelper _dbHelper;

        public CustomerService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<Customer> GetCustomersFromDatabase()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Customer";  // Adjust as needed
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var customer = new Customer
                            {
                                CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                Age = reader.GetInt32(reader.GetOrdinal("Age"))
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }

        public void UpdateCustomer(Customer customer)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

            // Build the UPDATE query
            StringBuilder query = new StringBuilder("UPDATE Customer SET ");
            query.Append("FirstName = @FirstName, ");
            query.Append("LastName = @LastName, ");
            query.Append("Email = @Email, ");
            query.Append("PhoneNumber = @PhoneNumber, ");
            query.Append("Age = @Age ");
            query.Append("WHERE CustomerID = @CustomerID");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query.ToString(), conn))
                    {
                        // Add parameters for all fields, even if they are unchanged
                        cmd.Parameters.AddWithValue("@FirstName", customer.FirstName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LastName", customer.LastName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", customer.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Age", customer.Age > 0 ? (object)customer.Age : DBNull.Value);
                        cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No customer found with the given ID.");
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
        public void DeleteCustomer(int customerId)
        {
            string connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;"; // Replace with your actual connection string
            string query = "DELETE FROM Booking WHERE CustomerID = @CustomerID; " +
                           "DELETE FROM Customer WHERE CustomerID = @CustomerID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer and related bookings deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customer: {ex.Message}");
                }
            }
        }



    }
}
