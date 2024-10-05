using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class ManagePrices : UserControl
    {
        private DatabaseHelper conn;
        public ManagePrices()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
        }

        private void ManagePrices_Load(object sender, EventArgs e)
        {
            LoadTicketsData();
        }

        private void LoadTicketsData()
        {
            // SQL query to load ticket types and their prices
            string query = "SELECT DISTINCT ticketType, price FROM tickets";

            try
            {
                // Using the DatabaseHelper to fetch ticket data
                DatabaseHelper helper = new DatabaseHelper();
                DataTable ticketData = helper.ExecuteQuery(query);

                // Bind the data to the DataGridView
                dataGridView1.DataSource = ticketData;
                dataGridView1.Columns["ticketType"].HeaderText = "Ticket Type";
                dataGridView1.Columns["price"].HeaderText = "Price";


            }catch (Exception ex) 

            {
                MessageBox.Show("Error loading ticket data: " + ex.Message);

            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            // Clear all rows from the DataGridView
            dataGridView1.DataSource = null;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected ticket type and new price
                string ticketType = dataGridView1.SelectedRows[0].Cells["ticketType"].Value.ToString();
                string newPrice = dataGridView1.SelectedRows[0].Cells["price"].Value.ToString();

                // Validate price
                if (!decimal.TryParse(newPrice, out decimal validPrice))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                // Update query to change the price for the selected ticket type
                string query = "UPDATE tickets SET price = @price WHERE ticketType = @ticketType";
                MySqlParameter[] parameters = { new MySqlParameter("@price", validPrice), new MySqlParameter("@ticketType", ticketType) };

                try
                {
                    // Execute the update query
                    DatabaseHelper dbHelper = new DatabaseHelper();
                    bool isUpdated = dbHelper.ExecuteNonQuery(query, parameters);

                    if (isUpdated)
                    {
                        MessageBox.Show("Price updated successfully for " + ticketType + " tickets.");
                        LoadTicketsData();  // Refresh data after update
                    }
                    else
                    {
                        MessageBox.Show("Error updating ticket prices.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occurred while updating ticket prices: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a ticket type to update.");
            }
        }
    }
}
