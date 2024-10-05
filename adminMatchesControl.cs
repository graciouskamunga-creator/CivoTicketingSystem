using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class adminMatchesControl : UserControl
    {
        private DatabaseHelper conn;
        public adminMatchesControl()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
        }

        private void CreateBTN_Click(object sender, EventArgs e)
        {
            string matchID = textmatch.Text.Trim();
            string homeTeam = texthome.Text.Trim();
            string awayTeam = textway.Text.Trim();
            string venue = textvenue.Text.Trim();
            string ticketPrice = textprice.Text.Trim();

            // validate inputs
            if (string.IsNullOrEmpty(matchID) || string.IsNullOrEmpty(homeTeam) ||
                string.IsNullOrEmpty(awayTeam) || string.IsNullOrEmpty(venue) ||
                string.IsNullOrEmpty(ticketPrice))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save to database
            string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to insert match details into Matches table
                    string query = "INSERT INTO Matches (MatchID, Home_Team, Away_Team, Venue, Ticket_Price) " +
                                   "VALUES (@MatchID, @HomeTeam, @AwayTeam, @Venue, @TicketPrice)";


                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@MatchID", matchID);
                        cmd.Parameters.AddWithValue("@HomeTeam", homeTeam);
                        cmd.Parameters.AddWithValue("@AwayTeam", awayTeam);
                        cmd.Parameters.AddWithValue("@Venue", venue);
                        cmd.Parameters.AddWithValue("@TicketPrice", ticketPrice);

                        // Execute the query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Match created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Failed to create the match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void ClearForm()
        {
            textmatch.Clear();
            texthome.Clear();
            textway.Clear();
            textvenue.Clear();
            textprice.Clear();
        }
    }
}
