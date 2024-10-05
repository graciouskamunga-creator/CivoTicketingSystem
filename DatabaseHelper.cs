using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public class DatabaseHelper
    {
        private string connectionString;
        private MySqlConnection connection;

        public DatabaseHelper()
        {
            // Update the password if necessary
            connectionString = $"server=localhost; user=root; database=civodt; port=3306; password=;";
            connection = new MySqlConnection(connectionString);
        }

        // Method to open the connection 
        public MySqlConnection OpenConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                    Console.WriteLine("Connection opened successfully.");
                }
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening connection: " + ex.Message);
                Console.WriteLine("Error opening connection: " + ex.Message);
                return null;
            }
        }

        // Method to close the connection
        public void CloseConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                    Console.WriteLine("Connection closed successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error closing connection: " + ex.Message);
                Console.WriteLine("Error closing connection: " + ex.Message);
            }
        }

        // Method to execute a non-query command (INSERT, UPDATE, DELETE)
        public bool ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            using (MySqlConnection conn = OpenConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"Rows affected: {rowsAffected}");

                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error executing query: " + ex.Message);
                    Console.WriteLine("Error executing query: " + ex.Message);
                    return false;
                }
                finally
                {
                    CloseConnection();
                }
            }
        }

        // Method to execute a SELECT query and return a DataTable
        public DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            using (MySqlConnection conn = OpenConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            Console.WriteLine("Query executed successfully and DataTable filled.");
                            return dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error executing query: " + ex.Message);
                    Console.WriteLine("Error executing query: " + ex.Message);
                    return null;
                }
                finally
                {
                    CloseConnection();
                }
            }
        }

        // Method to retrieve a single value (e.g., COUNT, SUM)
        public object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            using (MySqlConnection conn = OpenConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        object result = cmd.ExecuteScalar();
                        Console.WriteLine("Scalar query executed. Result: " + result?.ToString());
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error executing scalar query: " + ex.Message);
                    Console.WriteLine("Error executing scalar query: " + ex.Message);
                    return null;
                }
                finally
                {
                    CloseConnection();
                }
            }
        }
    }
}
