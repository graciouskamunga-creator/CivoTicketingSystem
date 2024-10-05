using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class Reports : UserControl
    {
        private DatabaseHelper conn;
        public Reports()
        {
            InitializeComponent();
            conn = new DatabaseHelper();

        }

        private void GenerateReport_Click(object sender, EventArgs e)
        {
            // Get the selected date range from DateTimePickers
            DateTime startDate = dateTimePickerStartDate.Value.Date;
            DateTime endDate = dateTimePickerEndDate.Value.Date;

            // Call the method to generate the report using the selected date range
            GenerateReport(startDate, endDate);
        }

        private void GenerateReport(DateTime startDate, DateTime endDate)
        {
            // Assuming GetQueryForReport is a method that constructs the SQL query for fetching the report data
            string query = GetQueryForReport(startDate, endDate);

            try
            {
                // Instantiate the DatabaseHelper object to open the connection
                DatabaseHelper conn = new DatabaseHelper();
                using (MySqlConnection connection = conn.OpenConnection())
                {
                    // Execute the query and fill the DataGridView
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Bind the data to the DataGridView
                    dataGridViewReport.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                // Show error message in case of exception
                MessageBox.Show("An error occurred while generating the report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetQueryForReport(DateTime startDate, DateTime endDate)
        {
            // Return the SQL query based on the selected report type and date range
            string query = $"SELECT ticketID, price, ticketType FROM bookings WHERE bookingDate BETWEEN '{startDate:yyyy-MM-dd}' AND '{endDate:yyyy-MM-dd}'";

            return query;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridViewReport.Rows.Count > 0)
            {
                // Create an instance of PrintReport
                PrintReport reportPrinter = new PrintReport();

                // Call the PrintService to print the receipt
                string[] headers = { "TicketID", "price", "ticketType", "bookingDate" };
                reportPrinter.PrintReceipt(dataGridViewReport, headers); // Pass the DataGridView and headers

            }
            else
            {
                MessageBox.Show("No receipt data to print.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }
    }
}
