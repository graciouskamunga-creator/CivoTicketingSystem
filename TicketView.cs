using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class TicketView : UserControl
    {
        private DatabaseHelper conn;

        public TicketView()
        {
            InitializeComponent();
            conn = new DatabaseHelper();

            // Load tickets data into DataGridView on form load
            LoadTickets();
        }

        // Method to load tickets into DataGridView
        private void LoadTickets()
        {
            try
            {
                // Open a connection to the database
                MySqlConnection connection = conn.OpenConnection();

                // SQL query to fetch ticket details
                string query = "SELECT TicketID, MatchID, SeatNumber, TicketType, Price FROM Tickets";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, connection))
                {
                    // Create a DataTable to hold the query results
                    DataTable dt = new DataTable();

                    // Fill the DataTable with the results of the query
                    da.Fill(dt);

                    // Bind the DataTable to the DataGridView
                    //dataGridView1.DataSource = dt;
                }

                // Close the database connection
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         }

        private void TicketView_Load(object sender, EventArgs e)
        {

        }

        private void BookBtn_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                // Extract the activity name and activity ID from the selected row
                int ticketID = Convert.ToInt32(selectedRow.Cells["ticketID"].Value);
                int matchID = Convert.ToInt32(selectedRow.Cells["matchID"].Value);
                int seatNumber = Convert.ToInt32(selectedRow.Cells["seatNumber"].Value);
                string ticketype = selectedRow.Cells["ticketype"].Value.ToString();
                decimal price = decimal.Parse((string)selectedRow.Cells["price"].Value);



                // Find the instance of RECORDING form
                BookingForm booking = Application.OpenForms["BookingForm"] as BookingForm;

                // Check if the form is open
                if (booking != null)
                {
                    // Set the activity name and activity ID to textBoxACTIVITY on the RECORDING form
                    booking.MatchID.Text = matchID.ToString();
                    booking.textTicketID.Text = ticketID.ToString();
                    booking.textseat.Text = seatNumber.ToString();
                    booking.textticket.Text = ticketype.ToString();
                    booking .textprice.Text = price.ToString();
                }
                else
                {
                    // If the RECORDING form is not open, create a new instance and set the activity name and activity ID
                    booking = new BookingForm();
                    booking.MatchID.Text = matchID.ToString();
                    booking.textseat.Text = seatNumber.ToString();
                    booking.textticket.Text = ticketype.ToString(); 
                    booking .textprice.Text = price.ToString();    
                    booking.Show();
                }
            }
            else
            {
                MessageBox.Show("Please select a a tIckety type.");
            }
        }
    }
}
