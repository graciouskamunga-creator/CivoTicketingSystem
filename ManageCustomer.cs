using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class ManageCustomer : UserControl
    {
        private DatabaseHelper conn;
        public ManageCustomer()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
            LoadUserData();

        }
        private void LoadUserData()
        {

            string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
            using (MySqlConnection conn = new MySqlConnection(connectionString))

                try
                {

                    conn.Open();
                    string query = "SELECT firstname, lastname, email FROM users WHERE status = 'active'";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connectionString);
                    DataTable dt = new DataTable();
                    dataGridView1.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Customer Data:" + ex.Message);

                }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            string userID = txtUserID.Text.Trim();

            if (string.IsNullOrEmpty(userID))
            {
                MessageBox.Show("Please select a user to delete!");
                return;
            }
            string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // sql query to update the status of the user
                    string query = "UPDATE users SET status= 'inactive' WHERE userID = @userID";


                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userID", userID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer  deleted succesfully!");

                            LoadUserData(); // refresh the datagridview
                        }
                        else
                        {
                            MessageBox.Show("No customer found with the given ID.");
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting customer:" + ex.Message);
                }


                txtSearch.Clear();
                txtUserID.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        //Logic to search for a specific customer
        private void btnSearch_Click(object sender, EventArgs e)
        {


        }

        private void ManageCustomer_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string userID = txtUserID.Text.Trim();
            string connectionString = "server=localhost;user=root;database=civo;port=3306;password=";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
                try
                {
                    conn.Open();
                    string query = "UPDATE users SET status='active'WHERE userID = @userID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userID", userID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer updated successfully!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating user:" + ex.Message);
                }


            {


            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term!");
                return;
            }

            string query = "SELECT userId, firstname, lastname, email, status FROM users WHERE firstname LIKE @SearchTerm OR email LIKE @SearchTerm";
            {
                try
                {
                    MySqlConnection connection = conn.OpenConnection();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    //cmd.Parameters.AddWithValue("@userID", userID);
                    //cmd.Parameters.AddWithValue("@");
                    //cmd.Parameters.AddWithValue("@");
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    Adapter.Fill(dt);

                    dataGridView1.DataSource = dt; // update dataGridview with search results  


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching customer data:" + ex.Message);
                }
            }
        }

        private void txtUserID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



