using Microsoft.Data.SqlClient;
using System;

namespace WinFormsApp1
{
    public class DatabaseHelper
    {
        private string _connectionString = "Server=DESKTOP-KJFVNTE;Database=cinemabooking;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
