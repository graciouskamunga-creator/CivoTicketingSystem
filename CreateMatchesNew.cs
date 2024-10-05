using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class CreateMatchesNew : UserControl
    {
        private DatabaseHelper conn;
        public CreateMatchesNew()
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

            // validate inputs
            if (string.IsNullOrEmpty(matchID) || string.IsNullOrEmpty(homeTeam) ||
                string.IsNullOrEmpty(awayTeam) || string.IsNullOrEmpty(venue))

            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // SQL query to insert match details into Matches table
            string query = "INSERT INTO matches (MatchID, Home_Team, Away_Team, Venue) " +
                                     "VALUES (@MatchID, @HomeTeam, @AwayTeam, @Venue)";

            // Save to database
            try
            {
                MySqlConnection connection = conn.OpenConnection();
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@MatchID", matchID);
                        cmd.Parameters.AddWithValue("@HomeTeam", homeTeam);
                        cmd.Parameters.AddWithValue("@AwayTeam", awayTeam);
                        cmd.Parameters.AddWithValue("@Venue", venue);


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

        }

        private void CancelBTn_Click(object sender, EventArgs e)
        {

        }
    }
}
