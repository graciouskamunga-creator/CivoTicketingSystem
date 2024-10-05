using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class Notifications : UserControl
    {
        private DatabaseHelper conn;
        public Notifications()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
        }

        private void BookBtn_Click(object sender, EventArgs e)
        {

        }

        private void ViewBtn_Click(object sender, EventArgs e)
        {
            // Check if a row is selected in the DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the email from the selected row
                string selectedEmail = dataGridView1.SelectedRows[0].Cells["email"].Value.ToString();

                // Fetch email details and open it
                OpenEmail(selectedEmail);
            }
            else
            {
                MessageBox.Show("Please select an email from the list.");
            }
        }
        // Method to open and display the selected email details
        private void OpenEmail(string email)
        {
            // SQL query to fetch details of the selected email
            string query = "SELECT * FROM notifications WHERE email = @Email";
            MySqlParameter[] parameters =
            {
        new MySqlParameter("@Email", email) }; // Use the email as the filter parameter


            try
            {
                // Create an instance of DatabaseHelper
                DatabaseHelper dbHelper = new DatabaseHelper();

                // Execute the query to get the selected email details
                DataTable emailDetailsTable = dbHelper.ExecuteQuery(query, parameters);

                if (emailDetailsTable != null && emailDetailsTable.Rows.Count > 0)
                {
                    // Assuming you have columns like "subject", "body", and "date_sent"
                    string subject = emailDetailsTable.Rows[0]["subject"].ToString();
                    string body = emailDetailsTable.Rows[0]["body"].ToString();
                    string dateSent = emailDetailsTable.Rows[0]["date_sent"].ToString();

                    // Display email details (you can use a message box or open a new form)
                    MessageBox.Show($"Subject: {subject}\n\nBody: {body}\n\nDate Sent: {dateSent}", "Email Details");
                }
                else
                {
                    MessageBox.Show("No details found for the selected email.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching the email details: " + ex.Message);
            }
        }
    }
}
